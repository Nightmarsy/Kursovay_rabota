namespace Minesweeper;
public sealed class ScoreEntry
{
    public string Difficulty { get; set; } = "";
    public int Seconds { get; set; }
    public DateTime AchievedAt { get; set; }
    public string FormattedTime => $"{Seconds / 60:00}:{Seconds % 60:00}";
}
