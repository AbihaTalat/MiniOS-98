
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MiniOS.Applications.Games
{
    public class Minesweeper : UserControl
    {
        private const int Rows = 9;
        private const int Columns = 9;
        private const int MineCount = 10;
        private const int CellSize = 38;

        private readonly Button[,] cells = new Button[Rows, Columns];
        private readonly bool[,] mines = new bool[Rows, Columns];
        private readonly bool[,] revealed = new bool[Rows, Columns];
        private readonly bool[,] flagged = new bool[Rows, Columns];

        private readonly Label statusLabel;
        private readonly Label mineLabel;
        private readonly TableLayoutPanel board;

        private bool gameOver;
        private bool firstClick = true;
        private int flagsPlaced;

        public Minesweeper()
        {
            BackColor = Color.FromArgb(245, 239, 247);
            Dock = DockStyle.Fill;

            var layout = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                BackColor = BackColor
            };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65
            };

            var title = new Label
            {
                Text = "MINESWEEPER",
                Font = new Font("Tahoma", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 75, 110),
                AutoSize = true,
                Location = new Point(5, 4)
            };

            statusLabel = new Label
            {
                Text = "Find all 10 mines!",
                Font = new Font("Tahoma", 9),
                ForeColor = Color.FromArgb(100, 90, 110),
                AutoSize = true,
                Location = new Point(5, 32)
            };

            mineLabel = new Label
            {
                Text = "Mines: 10",
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(285, 8)
            };

            var resetButton = new Button
            {
                Text = "New Game",
                Size = new Size(90, 28),
                Location = new Point(275, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(225, 210, 240),
                Font = new Font("Tahoma", 8, FontStyle.Bold)
            };

            resetButton.Click += (s, e) => ResetGame();

            header.Controls.Add(title);
            header.Controls.Add(statusLabel);
            header.Controls.Add(mineLabel);
            header.Controls.Add(resetButton);

            board = new TableLayoutPanel
            {
                RowCount = Rows,
                ColumnCount = Columns,
                Size = new Size(Columns * CellSize, Rows * CellSize),
                BackColor = Color.FromArgb(180, 165, 195),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                Location = new Point(5, 75)
            };

            for (int i = 0; i < Rows; i++)
            {
                board.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, CellSize));

                board.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, CellSize));
            }

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    int row = r;
                    int col = c;

                    Button cell = new Button
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(220, 210, 230),
                        Font = new Font("Tahoma", 10, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        TabStop = false
                    };

                    cell.FlatAppearance.BorderColor =
                        Color.FromArgb(180, 165, 195);

                    cell.Click += (s, e) => RevealCell(row, col);

                    cell.MouseUp += (s, e) =>
                    {
                        if (e.Button == MouseButtons.Right)
                            ToggleFlag(row, col);
                    };

                    cells[r, c] = cell;
                    board.Controls.Add(cell, c, r);
                }
            }

            layout.Controls.Add(board);
            layout.Controls.Add(header);
            Controls.Add(layout);

            ResetGame();
        }

        private void ResetGame()
        {
            gameOver = false;
            firstClick = true;
            flagsPlaced = 0;

            Array.Clear(mines, 0, mines.Length);
            Array.Clear(revealed, 0, revealed.Length);
            Array.Clear(flagged, 0, flagged.Length);

            foreach (Button cell in cells)
            {
                cell.Text = "";
                cell.Enabled = true;
                cell.BackColor = Color.FromArgb(220, 210, 230);
                cell.ForeColor = Color.Black;
            }

            PlaceMines();

            statusLabel.Text = "Find all 10 mines!";
            mineLabel.Text = "Mines: 10";
        }

        private void PlaceMines()
        {
            Random random = new Random();
            int placed = 0;

            while (placed < MineCount)
            {
                int r = random.Next(Rows);
                int c = random.Next(Columns);

                if (!mines[r, c])
                {
                    mines[r, c] = true;
                    placed++;
                }
            }
        }

        private int CountNearbyMines(int row, int col)
        {
            int count = 0;

            for (int r = row - 1; r <= row + 1; r++)
            {
                for (int c = col - 1; c <= col + 1; c++)
                {
                    if (r >= 0 && r < Rows &&
                        c >= 0 && c < Columns &&
                        mines[r, c])
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private void RevealCell(int row, int col)
        {
            if (gameOver || revealed[row, col] || flagged[row, col])
                return;

            if (firstClick)
            {
                firstClick = false;

                if (mines[row, col])
                {
                    mines[row, col] = false;

                    int safeRow;
                    int safeCol;

                    do
                    {
                        safeRow = new Random().Next(Rows);
                        safeCol = new Random().Next(Columns);
                    }
                    while (mines[safeRow, safeCol]);

                    mines[safeRow, safeCol] = true;
                }
            }

            if (mines[row, col])
            {
                cells[row, col].Text = "*";
                cells[row, col].BackColor = Color.FromArgb(255, 150, 160);
                EndGame(false);
                return;
            }

            RevealSafeCell(row, col);
            CheckWin();
        }

        private void RevealSafeCell(int row, int col)
        {
            if (row < 0 || row >= Rows ||
                col < 0 || col >= Columns ||
                revealed[row, col] || mines[row, col] ||
                flagged[row, col])
                return;

            revealed[row, col] = true;

            Button cell = cells[row, col];
            cell.Enabled = false;
            cell.BackColor = Color.FromArgb(240, 235, 245);

            int nearby = CountNearbyMines(row, col);

            if (nearby > 0)
            {
                cell.Text = nearby.ToString();
                cell.ForeColor = nearby switch
                {
                    1 => Color.Blue,
                    2 => Color.Green,
                    3 => Color.Red,
                    4 => Color.DarkBlue,
                    5 => Color.DarkRed,
                    _ => Color.Purple
                };
            }
            else
            {
                cell.Text = "";

                for (int r = row - 1; r <= row + 1; r++)
                {
                    for (int c = col - 1; c <= col + 1; c++)
                    {
                        if (r != row || c != col)
                            RevealSafeCell(r, c);
                    }
                }
            }
        }

        private void ToggleFlag(int row, int col)
        {
            if (gameOver || revealed[row, col])
                return;

            flagged[row, col] = !flagged[row, col];

            cells[row, col].Text = flagged[row, col] ? "F" : "";
            cells[row, col].ForeColor = Color.FromArgb(220, 80, 130);

            flagsPlaced += flagged[row, col] ? 1 : -1;
            mineLabel.Text = $"Mines: {MineCount - flagsPlaced}";
        }

        private void CheckWin()
        {
            int safeCells = Rows * Columns - MineCount;
            int revealedCells = 0;

            foreach (bool value in revealed)
            {
                if (value)
                    revealedCells++;
            }

            if (revealedCells == safeCells)
                EndGame(true);
        }

        private void EndGame(bool won)
        {
            gameOver = true;

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (mines[r, c])
                    {
                        cells[r, c].Text = "*";
                        cells[r, c].BackColor =
                            Color.FromArgb(255, 190, 195);
                    }

                    cells[r, c].Enabled = false;
                }
            }

            statusLabel.Text = won
                ? "You won! All clear!"
                : "BOOM! Game over.";
        }
    }
}
