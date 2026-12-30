using System.Text.Json.Serialization;
namespace GameStats;

public interface IIdentifiable
{
    int Id { get; }
}

public class Game
{
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
}

public class GameStat
{
    public string Game { get; set; } = "";
    public double HoursPlayed { get; set; }
    public int HighScore { get; set; }
}

public abstract class Player : IIdentifiable
{
    public const double MaxHoursPerEntry = 100_000;

    public int Id { get; init; }

    // Private setters: these change only through the methods below.
    [JsonInclude] public string Username { get; private set; } = "";
    [JsonInclude] public List<GameStat> Stats { get; private set; } = new();

    [JsonIgnore] public double TotalHours => Stats.Sum(s => s.HoursPlayed);
    [JsonIgnore] public int TopScore => Stats.Count == 0 ? 0 : Stats.Max(s => s.HighScore);
    [JsonIgnore] public abstract string Rank { get; }

    public void Rename(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");
        Username = username.Trim();
    }

    public void Record(string game, double hours, int score)
    {
        // The upper limit stops huge values turning into infinity, which JSON cannot save.
        if (!double.IsFinite(hours) || hours < 0 || hours > MaxHoursPerEntry)
            throw new ArgumentException($"Hours must be between 0 and {MaxHoursPerEntry}.");
        if (score < 0)
            throw new ArgumentException("Score must be zero or more.");

        var stat = Stats.Find(s => s.Game.Equals(game, StringComparison.OrdinalIgnoreCase));
        if (stat == null) Stats.Add(stat = new GameStat { Game = game });
        stat.HoursPlayed += hours;
        stat.HighScore = Math.Max(stat.HighScore, score);
    }

    public override string ToString() =>
        $"#{Id} {Username} [{Rank}] hours: {TotalHours:0.#}, top score: {TopScore}";
}