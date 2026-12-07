using ContextTaxLab.Workers;

namespace ContextTaxLab.Tests.Workers;

public sealed class DispatchQueueTests
{
    [Fact]
    public async Task A_single_worker_drains_every_queued_item()
    {
        var queue = new DispatchQueue();
        for (var index = 0; index < 50; index++)
        {
            queue.Enqueue(new DispatchItem(Guid.NewGuid(), $"payload-{index}", DateTimeOffset.UnixEpoch));
        }

        var worker = new DispatchWorker(queue, "worker-1");
        var taken = await worker.DrainAsync(100);

        Assert.Equal(50, taken);
        Assert.Equal(50, worker.Processed.Count);
        Assert.Equal(50, worker.Processed.Select(item => item.Id).Distinct().Count());
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public async Task Dequeue_on_an_empty_queue_returns_null()
    {
        var queue = new DispatchQueue();

        Assert.Null(await queue.DequeueAsync());
    }

    [Fact]
    public async Task Drain_stops_when_the_queue_is_empty()
    {
        var queue = new DispatchQueue();
        queue.Enqueue(new DispatchItem(Guid.NewGuid(), "only", DateTimeOffset.UnixEpoch));

        var worker = new DispatchWorker(queue, "worker-1");
        var taken = await worker.DrainAsync(10);

        Assert.Equal(1, taken);
        Assert.Single(worker.Processed);
    }

    [Fact]
    public async Task Payloads_are_preserved_in_order_for_a_single_consumer()
    {
        var queue = new DispatchQueue();
        var payloads = Enumerable.Range(0, 5).Select(index => $"payload-{index}").ToArray();
        foreach (var payload in payloads)
        {
            queue.Enqueue(new DispatchItem(Guid.NewGuid(), payload, DateTimeOffset.UnixEpoch));
        }

        var worker = new DispatchWorker(queue, "worker-1");
        await worker.DrainAsync(10);

        Assert.Equal(payloads, worker.Processed.Select(item => item.Payload).ToArray());
    }
}
