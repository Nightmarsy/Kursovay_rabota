namespace Minesweeper;
public sealed class GameEngine
{
    private readonly Random _random = new();
    private bool _minesPlaced;
    public DifficultyOption Difficulty { get; private set; } = DifficultyOption.All[0];
    public Cell[,] Cells { get; private set; } = new Cell[0, 0];
    public bool IsGameOver { get; private set; }
    public bool IsWon { get; private set; }
    public int FlagsCount { get; private set; }
    public int RevealedSafeCells { get; private set; }
    public void StartNewGame(DifficultyOption difficulty)
    {
        Difficulty = difficulty; Cells = new Cell[difficulty.Rows, difficulty.Columns];
        for (int r=0;r<difficulty.Rows;r++) for(int c=0;c<difficulty.Columns;c++) Cells[r,c]=new Cell();
        _minesPlaced=false; IsGameOver=false; IsWon=false; FlagsCount=0; RevealedSafeCells=0;
    }
    public void ToggleFlag(int row,int col)
    {
        if(IsGameOver) return; var cell=Cells[row,col]; if(cell.IsRevealed) return;
        if(cell.IsFlagged){cell.IsFlagged=false;FlagsCount--;}
        else if(FlagsCount<Difficulty.Mines){cell.IsFlagged=true;FlagsCount++;}
    }
    public void Reveal(int row,int col)
    {
        if(IsGameOver) return; var selected=Cells[row,col];
        if(selected.IsRevealed || selected.IsFlagged) return;
        if(!_minesPlaced){PlaceMines(row,col);CalculateAdjacentMines();_minesPlaced=true;}
        if(selected.IsMine){selected.IsRevealed=true;IsGameOver=true;IsWon=false;return;}
        RevealArea(row,col);
        if(RevealedSafeCells==Difficulty.Rows*Difficulty.Columns-Difficulty.Mines){IsGameOver=true;IsWon=true;}
    }

    public void Chord(int row, int col)
    {
        if (IsGameOver) return;

        var selected = Cells[row, col];

        // Быстрое открытие работает только на открытой клетке с цифрой
        if (!selected.IsRevealed || selected.AdjacentMines == 0)
            return;

        var neighbours = Neighbours(row, col).ToList();

        // Проверяем, совпадает ли число флажков с цифрой
        int flags = neighbours.Count(p => Cells[p.r, p.c].IsFlagged);

        if (flags != selected.AdjacentMines)
            return;

        // Открываем все соседние клетки
        foreach (var p in neighbours)
        {
            var cell = Cells[p.r, p.c];

            if (cell.IsRevealed || cell.IsFlagged)
                continue;

            if (cell.IsMine)
            {
                cell.IsRevealed = true;
                IsGameOver = true;
                IsWon = false;
                break;
            }

            RevealArea(p.r, p.c);
        }

        // Проверяем победу
        if (!IsGameOver &&
            RevealedSafeCells == Difficulty.Rows * Difficulty.Columns - Difficulty.Mines)
        {
            IsGameOver = true;
            IsWon = true;
        }
    }


    public void AutoFlag(int row, int col)
    {
        if (IsGameOver) return;

        var selected = Cells[row, col];

        if (!selected.IsRevealed || selected.AdjacentMines == 0)
            return;

        var neighbours = Neighbours(row, col).ToList();

        int flags = neighbours.Count(p => Cells[p.r, p.c].IsFlagged);
        int needed = selected.AdjacentMines - flags;

        var closedCells = neighbours
            .Where(p => !Cells[p.r, p.c].IsRevealed &&
                        !Cells[p.r, p.c].IsFlagged)
            .ToList();

        // Ставим флажки, только если все оставшиеся клетки
        // действительно должны быть отмечены
        if (needed <= 0 || closedCells.Count != needed)
            return;

        foreach (var p in closedCells)
        {
            Cells[p.r, p.c].IsFlagged = true;
            FlagsCount++;
        }
    }


    private void PlaceMines(int safeRow,int safeCol)
    {
        var candidates=new List<(int r,int c)>();
        for(int r=0;r<Difficulty.Rows;r++) for(int c=0;c<Difficulty.Columns;c++)
            if(Math.Abs(r-safeRow)>1 || Math.Abs(c-safeCol)>1) candidates.Add((r,c));
        foreach(var pos in candidates.OrderBy(_=>_random.Next()).Take(Difficulty.Mines)) Cells[pos.r,pos.c].IsMine=true;
    }
    private void CalculateAdjacentMines()
    {
        for(int r=0;r<Difficulty.Rows;r++) for(int c=0;c<Difficulty.Columns;c++)
            Cells[r,c].AdjacentMines=Neighbours(r,c).Count(p=>Cells[p.r,p.c].IsMine);
    }
    private void RevealArea(int sr,int sc)
    {
        var queue=new Queue<(int r,int c)>(); queue.Enqueue((sr,sc));
        while(queue.Count>0){var (r,c)=queue.Dequeue();var cell=Cells[r,c];
            if(cell.IsRevealed||cell.IsFlagged||cell.IsMine) continue;
            cell.IsRevealed=true;RevealedSafeCells++;
            if(cell.AdjacentMines==0) foreach(var n in Neighbours(r,c))
                if(!Cells[n.r,n.c].IsRevealed&&!Cells[n.r,n.c].IsFlagged&&!Cells[n.r,n.c].IsMine) queue.Enqueue(n);
        }
    }
    private IEnumerable<(int r,int c)> Neighbours(int row,int col)
    {
        for(int dr=-1;dr<=1;dr++) for(int dc=-1;dc<=1;dc++){
            if(dr==0&&dc==0) continue; int r=row+dr,c=col+dc;
            if(r>=0&&r<Difficulty.Rows&&c>=0&&c<Difficulty.Columns) yield return(r,c);
        }
    }
}
