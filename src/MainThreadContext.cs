using System.Collections.Concurrent;

public sealed class MainThreadContext : SynchronizationContext
{
	readonly ConcurrentQueue<(SendOrPostCallback callback, object? state)> queue = new();

	public override void Post(SendOrPostCallback d, object? state) => queue.Enqueue((d, state));

	public override void Send(SendOrPostCallback d, object? state) => throw new NotSupportedException("Send would deadlock the main loop; use Post.");

	public void RunPending()
	{
		// only what was queued before this call, so work that re-posts itself waits for the next frame
		for (int count = queue.Count; count > 0 && queue.TryDequeue(out var item); count--)
		{
			item.callback(item.state);
		}
	}
}
