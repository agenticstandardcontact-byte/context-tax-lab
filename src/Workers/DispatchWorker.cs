namespace ContextTaxLab.Workers;

/// <summary>
/// Drains the dispatch queue and processes each item. One worker is created per
/// consumer; the queue is shared.
/// </summary>
public sealed class DispatchWorker
{
    private readonly DispatchQueue _queue;
    private readonly List<DispatchItem> _processed = new();

    public DispatchWorker(DispatchQueue queue, string name)
    {
        _queue = queue;
        Name = name;
    }

    public string Name { get; }

    public IReadOnlyList<DispatchItem> Processed => _processed;

    public async Task<int> DrainAsync(int maxItems, CancellationToken cancellationToken = default)
    {
        var taken = 0;

        while (taken < maxItems)
        {
            var item = await _queue.DequeueAsync(cancellationToken);
            if (item is null)
            {
                break;
            }

            await ProcessAsync(item, cancellationToken);
            taken++;
        }

        return taken;
    }

    private Task ProcessAsync(DispatchItem item, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _processed.Add(item);
        return Task.CompletedTask;
    }
}
