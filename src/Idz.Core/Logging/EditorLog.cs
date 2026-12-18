using Idz.Core.Singletons;

namespace Idz.Core.Logging;

public sealed class EditorLog : LazySingleton<EditorLog>
{
    private readonly object _sync = new();
    private readonly List<LogEntry> _entries = new();

    private EditorLog()
    {
    }

    public IReadOnlyList<LogEntry> Entries
    {
        get
        {
            lock (_sync)
            {
                return _entries.ToArray();
            }
        }
    }

    public void Record(string before, string after)
    {
        var change = TextChange.Between(before, after);
        if (change is null)
        {
            return;
        }

        var time = DateTime.Now;
        lock (_sync)
        {
            if (change.Removed.Length > 0)
            {
                _entries.Add(LogEntry.At(time, before, change.Index, EditKind.Delete, change.Removed));
            }

            if (change.Inserted.Length > 0)
            {
                _entries.Add(LogEntry.At(time, after, change.Index, EditKind.Insert, change.Inserted));
            }
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _entries.Clear();
        }
    }

    public void SaveTo(string path) => File.WriteAllLines(path, Entries.Select(entry => entry.ToString()));
}
