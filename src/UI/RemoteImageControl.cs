using System.Drawing;
using System.Collections.Concurrent;
using KGUI.Controls;

namespace Steam09.UI
{
	public class RemoteImageControl : UIControl
    {
        bool readyToDraw = false;
        bool pendingFirstDrawFetch;
        int fetchGeneration;
        string? pendingTexturePath;
        readonly object pendingTextureLock = new();
        static readonly HttpClient imageHttpClient = new();
        static readonly ConcurrentDictionary<string, Task<bool>> inProgressDownloads = new();

        public Color backgroundColor = Color.Transparent;

        public int imageWidth = 0;
        public int imageHeight = 0;

        public bool Ready { get { return readyToDraw; } }

        string imageUrl = "";
        private string? imageTexturePath;

		const string cacheFolder = "webcache";

        public RemoteImageControl()
		{
			if (!Directory.Exists(Utils.GetAbsolutePath(cacheFolder)))
			{
				Directory.CreateDirectory(Utils.GetAbsolutePath(cacheFolder));
			}
		}

        public void SetImageUrl(string imageUrl)
        {
            string newUrl = imageUrl ?? "";
            if (this.imageUrl == newUrl)
                return;

            this.imageUrl = newUrl;
            fetchGeneration++;

            readyToDraw = false;
            lock (pendingTextureLock)
                pendingTexturePath = null;

            pendingFirstDrawFetch = !string.IsNullOrWhiteSpace(newUrl);
        }

        void AttemptFetchImage()
        {
            //clear and url args
            string testUrl = imageUrl.Split('?')[0];
            //only download actual png
            if (!testUrl.EndsWith(".png")
            && !testUrl.EndsWith(".jpg")
            && !testUrl.EndsWith(".jpeg")
            && !testUrl.EndsWith(".gif")
            && !testUrl.EndsWith(".webp"))
            {
                Console.WriteLine("RemoteImageControl: Skipping download of image: " + imageUrl);
                return;
            }


            string cachePath = Path.Combine(Utils.GetAbsolutePath(cacheFolder), cleanURL(imageUrl) + ".png");
            imageTexturePath = cachePath;

            // load the cached image immediately if available and not still downloading
            if (File.Exists(cachePath) && !inProgressDownloads.ContainsKey(cachePath))
            {
                if (string.IsNullOrWhiteSpace(imageTexturePath) || !File.Exists(imageTexturePath))
                {
                    Console.WriteLine("ImageControl: Error loading image: " + cachePath);
                    return;
                }
                readyToDraw = true;
            }
            else
            {
                readyToDraw = false;
                int gen = fetchGeneration;
                _ = QueueImageWhenReadyAsync(imageUrl, cachePath, gen);
            }
        }

        private async Task QueueImageWhenReadyAsync(string imageUrl, string cachePath, int generation)
        {
            try
            {
                if (await EnsureCacheFileAsync(imageUrl, cachePath))
                {
                    lock (pendingTextureLock)
                    {
                        if (generation == fetchGeneration)
                            pendingTexturePath = cachePath;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("ImageControl: Error downloading image: " + imageUrl);
                Console.WriteLine("Error: " + e.Message);
            }
        }

        private static Task<bool> EnsureCacheFileAsync(string imageUrl, string cachePath)
        {
            if (File.Exists(cachePath))
            {
                return Task.FromResult(true);
            }

            return inProgressDownloads.GetOrAdd(cachePath, _ => DownloadAndCacheImageAsync(imageUrl, cachePath));
        }

        private static async Task<bool> DownloadAndCacheImageAsync(string imageUrl, string cachePath)
        {
            try
            {
                var response = await imageHttpClient.GetAsync(imageUrl);
                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                Directory.CreateDirectory(Utils.GetAbsolutePath(cacheFolder));
                string tempPath = cachePath + ".tmp";
                await File.WriteAllBytesAsync(tempPath, imageBytes);
                File.Move(tempPath, cachePath, overwrite: true);
                return true;
            }
            finally
            {
                inProgressDownloads.TryRemove(cachePath, out _);
            }
        }

        public override void Draw()
        {
            base.Draw();

            if (pendingFirstDrawFetch)
            {
                pendingFirstDrawFetch = false;
                if (!string.IsNullOrWhiteSpace(imageUrl))
                    AttemptFetchImage();
            }

            lock (pendingTextureLock)
            {
                pendingTexturePath = null;
            }

            if (!string.IsNullOrWhiteSpace(imageTexturePath) && File.Exists(imageTexturePath))
            {
                if (backgroundColor != Color.Transparent)
                {
                    DrawBox(0, 0, Width, Height, backgroundColor);
                }
                DrawTextureRect(imageTexturePath, 0, 0, Width, Height);
            }
        }

        private string cleanURL(string url)
        {
            return url.Replace("https://", "").Replace("http://", "").Replace("//", "/").Replace("?", "_").Replace("&", "_").Replace("=", "_").Replace(".", "_").Replace(":", "_").Replace(";", "_").Replace(",", "_").Replace(" ", "_").Replace("|", "_").Replace("\\", "_").Replace("/", "_").Replace("*", "_").Replace("?", "_").Replace("&", "_").Replace("=", "_").Replace(".", "_").Replace(":", "_").Replace(";", "_").Replace(",", "_").Replace(" ", "_").Replace("|", "_").Replace("\\", "_").Replace("/", "_").Replace("*", "_");
        }
    }
}