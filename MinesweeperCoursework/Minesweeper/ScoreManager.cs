using System.Text.Json;
namespace Minesweeper;
public sealed class ScoreManager
{
    private readonly string _path;
    private readonly List<ScoreEntry> _scores;
    public ScoreManager()
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MinesweeperCoursework");
        Directory.CreateDirectory(dir); _path = Path.Combine(dir, "minesweeper_scores.json");
        _scores = Load();
    }
    public IReadOnlyList<ScoreEntry> GetScores() => _scores.OrderBy(x => x.Difficulty).ToList();
    public ScoreEntry? GetBest(string difficulty) => _scores.FirstOrDefault(x => x.Difficulty == difficulty);
    public bool TryRegisterScore(string difficulty, int seconds)
    {
        var old = GetBest(difficulty);
        if (old != null && old.Seconds <= seconds) return false;
        if (old != null) _scores.Remove(old);
        _scores.Add(new ScoreEntry { Difficulty = difficulty, Seconds = seconds, AchievedAt = DateTime.Now });
        Save(); return true;
    }
    private List<ScoreEntry> Load()
    {
        try { return File.Exists(_path) ? JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(_path)) ?? new() : new(); }
        catch { return new(); }
    }
    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_scores, new JsonSerializerOptions { WriteIndented = true }));
}
