using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

// Holds the rules. No console input or output, so it can be unit tested.
public class LibraryService
{
    private readonly Repository<Player> _players = new();
    private readonly List<Game> _games;
    private readonly ILogger _logger;

    public LibraryService(LibraryData data, ILogger logger)
    {
        _logger = logger;
        _games = data.Games;
        _players.ReserveUpTo(data.LastPlayerId);
        foreach (var p in data.Players)
        {
            try { _players.Add(p); }
            catch (InvalidOperationException ex)
            {
                _logger.Log($"ERROR skipped record: {ex.Message}");
            }
        }
    }

    public IReadOnlyList<Player> Players => _players.All.ToList();
    public IReadOnlyList<Game> Games => _games.AsReadOnly();

    public LibraryData Snapshot() => new()
    {
        LastPlayerId = _players.LastId,
        Games = _games.ToList(),
        Players = _players.All.ToList()
    };

    public void AddGame(string title, string genre)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty.");
        if (string.IsNullOrWhiteSpace(genre)) throw new ArgumentException("Genre cannot be empty.");
        if (FindGame(title) != null) throw new InvalidOperationException("Game already exists.");
        _games.Add(new Game { Title = title.Trim(), Genre = genre.Trim() });
        _logger.Log($"Added game '{title.Trim()}'.");
    }

    public Player AddPlayer(string type, string username)
    {
        EnsureNameFree(username);
        var player = PlayerFactory.Create(type, _players.NextId, username);
        _players.Add(player);
        _logger.Log($"Added player #{player.Id} '{player.Username}'.");
        return player;
    }

    public void Rename(int id, string username)
    {
        var player = Require(id);
        EnsureNameFree(username, player);
        player.Rename(username);
        _logger.Log($"Renamed player #{id} to '{player.Username}'.");
    }

    public void RecordStats(int id, string gameTitle, double hours, int score)
    {
        var player = Require(id);
        var game = FindGame(gameTitle) ?? throw new KeyNotFoundException("Game not in library.");
        player.Record(game.Title, hours, score);
        _logger.Log($"Stats for #{id}: {game.Title}, +{hours}h, score {score}.");
    }

    public Player? FindById(int id) => Search.ById(_players.All, id);
    public Player? FindByUsername(string name) => Search.ByUsername(_players.All, name);
    public List<Player> Report(IReportStrategy strategy) =>
        Sorter.MergeSort(_players.All, strategy.Compare);

    private Game? FindGame(string title) =>
        _games.Find(g => g.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase));

    private Player Require(int id) =>
        FindById(id) ?? throw new KeyNotFoundException($"No player with ID {id}.");

    private void EnsureNameFree(string name, Player? owner = null)
    {
        var existing = FindByUsername(name);
        if (existing != null && existing != owner)
            throw new InvalidOperationException("Username is already taken.");
    }
}
