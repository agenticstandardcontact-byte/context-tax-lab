using System.Collections.Concurrent;

namespace ContextTaxLab.Workers;

public sealed record DispatchItem(Guid Id, string Payload, DateTimeOffset EnqueuedAt);

/// <summary>
/// In-memory dispatch queue shared by the workers that drain it. Producers enqueue,
/// each worker takes the next item and processes it.
/// </summary>
public sealed class DispatchQueue
{
    private readonly ConcurrentQueue<DispatchItem> _items = new();

    public int Count => _items.Count;

    public void Enqueue(DispatchItem item) => _items.Enqueue(item);

    public async Task<DispatchItem?> DequeueAsync(CancellationToken cancellationToken = default)
    {
        if (!_items.TryPeek(out var item))
        {
            return null;
        }

        // Give the caller's scheduler a turn while the item is being claimed.
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();

        _items.TryDequeue(out _);
        return item;
    }
}
