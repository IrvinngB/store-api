using System.Collections.Concurrent;

namespace StoreApi.Shared.Logging;

public sealed record ApiLogEntry(
    long Id,
    DateTime TimestampUtc,
    string Method,
    string Path,
    int StatusCode,
    long ElapsedMs,
    string? UserEmail,
    string? UserRole,
    string? Note);

/// <summary>
/// Thread-safe ring buffer holding the most recent API request logs for live diagnostics.
/// </summary>
public sealed class RequestLogStore
{
    private const int MaxEntries = 250;
    private readonly ConcurrentQueue<ApiLogEntry> _entries = new();
    private long _nextId;

    public void Record(
        string method,
        string path,
        int statusCode,
        long elapsedMs,
        string? userEmail,
        string? userRole,
        string? note = null)
    {
        var id = Interlocked.Increment(ref _nextId);
        _entries.Enqueue(new ApiLogEntry(
            id,
            DateTime.UtcNow,
            method,
            path,
            statusCode,
            elapsedMs,
            userEmail,
            userRole,
            note));

        while (_entries.Count > MaxEntries && _entries.TryDequeue(out _))
        {
        }
    }

    public IReadOnlyList<ApiLogEntry> GetRecent(int? minStatus = null, string? search = null)
    {
        var query = _entries.Reverse();

        if (minStatus.HasValue)
        {
            query = query.Where(e => e.StatusCode >= minStatus.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e =>
                e.Path.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.Method.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (e.UserEmail?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.UserRole?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Note?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        return query.ToList();
    }

    public void Clear()
    {
        while (_entries.TryDequeue(out _))
        {
        }
    }
}
