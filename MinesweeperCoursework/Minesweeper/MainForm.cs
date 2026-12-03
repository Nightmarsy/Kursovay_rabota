using System.Drawing;
namespace Minesweeper;
public sealed class MainForm : Form
{
    private readonly GameEngine _game=new(); private readonly ScoreManager _scores=new();
    private readonly System.Windows.Forms.Timer _timer=new(){Interval=1000};
    private readonly ComboBox _difficulty=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=120};
    private readonly Label _time=new(){AutoSize=true,Text="Время: 00:00"};
    private readonly Label _mines=new(){AutoSize=true}; private readonly Label _status=new(){AutoSize=true,Text="Найдите все мины!"};
    private readonly TableLayoutPanel _board=new(){AutoSize=true,CellBorderStyle=TableLayoutPanelCellBorderStyle.Single};
    private Button[,] _buttons=new Button[0,0]; private int _seconds;
    public MainForm()
    {
        Text="Сапёр";StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(420,360);BackColor=Color.LightGreen;
        foreach(var d in DifficultyOption.All)_difficulty.Items.Add(d);_difficulty.SelectedIndex=0;
        var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(8)};
        bar.Controls.Add(new Label{Text="Сложность:",AutoSize=true,Padding=new Padding(0,7,0,0)});bar.Controls.Add(_difficulty);
        var fresh=new Button{Text="Новая игра",AutoSize=true};fresh.Click+=(_,_)=>StartGame();bar.Controls.Add(fresh);
        var records=new Button{Text="Рекорды",AutoSize=true};records.Click+=(_,_)=>ShowScores();bar.Controls.Add(records);bar.Controls.Add(_time);bar.Controls.Add(_mines);
        var host=new Panel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(12)};_board.Location=new Point(12,12);host.Controls.Add(_board);
        var footer=new Panel{Dock=DockStyle.Bottom,Height=34,Padding=new Padding(8)};footer.Controls.Add(_status);
        Controls.Add(host);Controls.Add(footer);Controls.Add(bar);
        _difficulty.SelectedIndexChanged+=(_,_)=>StartGame();_timer.Tick+=(_,_)=>{_seconds++;UpdateCounters();};StartGame();
    }
    private void StartGame()
    {
        _timer.Stop();_seconds=0;_game.StartNewGame((DifficultyOption)_difficulty.SelectedItem!);_status.Text="Найдите все мины!";BuildBoard();UpdateBoard();UpdateCounters();
    }
    private void BuildBoard()
    {
        _board.SuspendLayout();_board.Controls.Clear();int rows=_game.Difficulty.Rows,cols=_game.Difficulty.Columns;
        _board.RowStyles.Clear();_board.ColumnStyles.Clear();_board.RowCount=rows;_board.ColumnCount=cols;_board.Width=cols*31+2;_board.Height=rows*31+2;_buttons=new Button[rows,cols];
        for(int r=0;r<rows;r++){_board.RowStyles.Add(new RowStyle(SizeType.Absolute,31));for(int c=0;c<cols;c++){
            if(r==0)_board.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,31));
            var b=new Button{Dock=DockStyle.Fill,Margin=Padding.Empty,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",9,FontStyle.Bold),Tag=(r,c),BackColor=Color.LightSteelBlue,TabStop=false};
            b.FlatAppearance.BorderColor=Color.SlateGray;b.MouseUp+=CellMouseUp;_buttons[r,c]=b;_board.Controls.Add(b,c,r);
        }}_board.ResumeLayout();
    }

    private void CellMouseUp(object? sender, MouseEventArgs e)
    {
        if (sender is not Button b ||
            b.Tag is not ValueTuple<int, int> pos)
            return;

        int row = pos.Item1;
        int col = pos.Item2;

        if (e.Button == MouseButtons.Left)
        {
            if (_game.Cells[row, col].IsRevealed)
            {
                if ((ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    // Shift + левая кнопка — быстрые флажки
                    _game.AutoFlag(row, col);
                }
                else
                {
                    // Левая кнопка — быстрое открытие
                    _game.Chord(row, col);
                }
            }
            else
            {
                // Обычное открытие клетки
                _game.Reveal(row, col);

                if (!_timer.Enabled && !_game.IsGameOver)
                    _timer.Start();
            }
        }
        else if (e.Button == MouseButtons.Right)
        {
            if (!_game.Cells[row, col].IsRevealed)
                _game.ToggleFlag(row, col);
        }

        UpdateBoard();
        UpdateCounters();
        CheckEnd();
    }


    private void UpdateBoard()
    {
        for(int r=0;r<_game.Difficulty.Rows;r++)for(int c=0;c<_game.Difficulty.Columns;c++){
            var cell=_game.Cells[r,c];var b=_buttons[r,c];
            if(cell.IsFlagged){b.Text="⚑";b.BackColor=Color.Khaki;}
            else if(cell.IsRevealed){b.BackColor=Color.Gainsboro;b.Text=cell.IsMine?"✹":cell.AdjacentMines==0?"":cell.AdjacentMines.ToString();b.ForeColor=NumberColor(cell.AdjacentMines);}
            else if(_game.IsGameOver&&cell.IsMine){b.Text="✹";b.BackColor=Color.MistyRose;}
            else{b.Text="";b.BackColor=Color.LightSteelBlue;}
            b.Enabled=!_game.IsGameOver;
        }
    }
    private static Color NumberColor(int n)=>n switch{1=>Color.Blue,2=>Color.Green,3=>Color.Red,4=>Color.DarkBlue,5=>Color.Maroon,6=>Color.Teal,7=>Color.Black,8=>Color.DimGray,_=>Color.Black};
    private void UpdateCounters(){_time.Text=$"Время: {_seconds/60:00}:{_seconds%60:00}";_mines.Text=$"Мины: {_game.Difficulty.Mines-_game.FlagsCount}";}
    private void CheckEnd()
    {
        if(!_game.IsGameOver)return;_timer.Stop();
        if(_game.IsWon){bool record=_scores.TryRegisterScore(_game.Difficulty.Name,_seconds);_status.Text=record?"Победа! Новый рекорд!":"Победа!";MessageBox.Show($"Победа! Время: {_seconds/60:00}:{_seconds%60:00}"+(record?"\nНовый рекорд!":""),"Игра завершена",MessageBoxButtons.OK,MessageBoxIcon.Information);}
        else{_status.Text="Поражение. Вы открыли мину.";MessageBox.Show("Вы попали на мину. Попробуйте ещё раз!","Поражение",MessageBoxButtons.OK,MessageBoxIcon.Warning);}UpdateBoard();
    }
    private void ShowScores(){var all=_scores.GetScores();string text=all.Count==0?"Рекордов пока нет.":string.Join(Environment.NewLine,all.Select(s=>$"{s.Difficulty}: {s.FormattedTime} ({s.AchievedAt:g})"));MessageBox.Show(text,"Таблица рекордов",MessageBoxButtons.OK,MessageBoxIcon.Information);}
    protected override void OnFormClosed(FormClosedEventArgs e){_timer.Stop();_timer.Dispose();base.OnFormClosed(e);}
}
