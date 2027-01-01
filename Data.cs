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

// Everything that is saved to the JSON file.
public class LibraryData
{
    public int LastPlayerId { get; set; }
    public List<Game> Games { get; set; } = new();
    public List<Player> Players { get; set; } = new();
}

// Loads and saves the library, protecting against damaged files.
public class JsonStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _path;
    private readonly ILogger _logger;

    public JsonStore(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }

    public LibraryData Load()
    {
        if (!File.Exists(_path))
        {
            _logger.Log("No data file found; starting empty.");
            return new LibraryData();
        }
        try
        {
            var data = JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(_path), Options);
            if (!IsValid(data)) throw new JsonException("Data is missing or invalid.");
            _logger.Log($"Loaded {data!.Players.Count} players and {data.Games.Count} games.");
            return data;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // Keep a copy of the bad file so nothing is lost on the next save.
            var backup = $"{_path}.{DateTime.Now:yyyyMMddHHmmssfff}.bak";
            File.Copy(_path, backup, true);
            _logger.Log($"ERROR malformed data, backed up to {backup}: {ex.Message}");
            Console.WriteLine($"Warning: data file was damaged. A copy was saved as {backup}");
            return new LibraryData();
        }
    }

    public void Save(LibraryData data)
    {
        // Write to a temporary file first so a crash cannot corrupt the data.
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, Options));
        File.Move(temp, _path, true);
        _logger.Log("Data saved.");
    }

    // A file can be valid JSON but still hold values the program would never create.
    private static bool IsValid(LibraryData? data)
    {
        if (data?.Games == null || data.Players == null) return false;
        if (data.Games.Any(g => g == null || string.IsNullOrWhiteSpace(g.Title) || g.Genre == null))
            return false;
        if (data.Players.Any(p => p == null || p.Id <= 0 || p.Id == int.MaxValue ||
                string.IsNullOrWhiteSpace(p.Username) || p.Stats == null))
            return false;
        if (data.Players.SelectMany(p => p.Stats).Any(s =>
                s == null || string.IsNullOrWhiteSpace(s.Game) || s.HighScore < 0 ||
                !double.IsFinite(s.HoursPlayed) || s.HoursPlayed < 0 || s.HoursPlayed > 1e12))
            return false;

        var names = data.Players.Select(p => p.Username.Trim());
        return data.Players.Select(p => p.Id).Distinct().Count() == data.Players.Count
            && names.Distinct(StringComparer.OrdinalIgnoreCase).Count() == data.Players.Count;
    }
}