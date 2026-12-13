namespace Domain.Common.Sync;

// Tracks which items landed in which outcome bucket, both as a count and the actual items -
// so a bare count like "3 skipped" can still answer "skipped what, and why".
public sealed class SyncStats<TOutcome, TItem>
    where TOutcome : struct, Enum
{
    private readonly Dictionary<TOutcome, List<TItem>> _buckets = [];

    public void Record(TOutcome outcome, TItem item)
    {
        if (!_buckets.TryGetValue(outcome, out var items))
        {
            items = [];
            _buckets[outcome] = items;
        }

        items.Add(item);
    }

    public int Count(TOutcome outcome) =>
        _buckets.TryGetValue(outcome, out var items)
            ? items.Count
            : 0;

    public IReadOnlyList<TItem> Items(TOutcome outcome) =>
        _buckets.TryGetValue(outcome, out var items)
            ? items
            : [];
}
