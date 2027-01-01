using System.Text.Json;
namespace GameStats;

// Repository pattern: a generic in-memory store kept in ID order.
public class Repository<T> where T : class, IIdentifiable
{
    private readonly SortedList<int, T> _items = new();

    // Read-only view in ID order. Not copied, so binary search is O(log n).
    public IList<T> All => _items.Values;

    // The highest ID ever used, so removed IDs are not given out again.
    public int LastId { get; private set; }

    public int NextId => LastId + 1;

    public void Add(T item)
    {
        if (!_items.TryAdd(item.Id, item))
            throw new InvalidOperationException($"ID {item.Id} already exists.");
        ReserveUpTo(item.Id);
    }

    public void ReserveUpTo(int id) => LastId = Math.Max(LastId, id);
}

public interface ILogger
{
    void Log(string message);
}

// Appends one timestamped line to a text file for each action.
public class FileLogger : ILogger
{
    private readonly string _path;

    public FileLogger(string path) => _path = path;

    public void Log(string message)
    {
        try
        {
            File.AppendAllText(_path,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Warning: could not write log ({ex.Message})");
        }
    }
}