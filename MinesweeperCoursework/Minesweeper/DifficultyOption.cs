namespace Minesweeper;
public sealed record DifficultyOption(string Name, int Rows, int Columns, int Mines)
{
    public override string ToString() => Name;
    public static IReadOnlyList<DifficultyOption> All { get; } = new[] {
        new DifficultyOption("Лёгкий", 9, 9, 10),
        new DifficultyOption("Средний", 16, 16, 40),
        new DifficultyOption("Сложный", 16, 30, 99)
    };
}
