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