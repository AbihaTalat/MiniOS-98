using System;
using System.Drawing;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Applications.Games
{
    public class TicTacToe : UserControl
    {
        private readonly Button[] cells = new Button[9];
        private readonly Label statusLabel;
        private readonly Label scoreLabel;
        private bool xTurn = true;
        private bool gameOver = false;
        private int xWins = 0;
        private int oWins = 0;
        private int draws = 0;

        public TicTacToe()
        {
            BackColor = Theme.PastelPinkBg;
            Dock = DockStyle.Fill;

            // Header bar
            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Theme.WindowGrey
            };
            topPanel.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, topPanel.ClientRectangle, raised: false);

            statusLabel = new Label
            {
                Text = "Player X's Turn",
                Font = new Font("Tahoma", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(195, 55, 115),
                Location = new Point(14, 8),
                AutoSize = true
            };

            scoreLabel = new Label
            {
                Text = "X: 0   |   O: 0   |   Draws: 0",
                Font = new Font("Consolas", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 60, 95),
                Location = new Point(14, 32),
                AutoSize = true
            };

            RetroButton resetBtn = new RetroButton(pastel: true)
            {
                Text = "New Game",
                Size = new Size(92, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(topPanel.Width - 106, 13),
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold)
            };
            resetBtn.Click += (s, e) => ResetBoard();

            topPanel.Controls.AddRange(new Control[] { statusLabel, scoreLabel, resetBtn });

            // Centered 3x3 Board
            Panel boardHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.PastelPinkBg
            };

            TableLayoutPanel grid = new TableLayoutPanel
            {
                Size = new Size(228, 228),
                ColumnCount = 3,
                RowCount = 3,
                BackColor = Theme.WindowGrey,
                Padding = new Padding(4)
            };

            for (int i = 0; i < 3; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            }

            for (int i = 0; i < 9; i++)
            {
                int idx = i;
                Button cell = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                    Font = new Font("Tahoma", 22, FontStyle.Bold),
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                cell.FlatAppearance.BorderColor = Color.FromArgb(190, 165, 185);
                cell.FlatAppearance.BorderSize = 2;
                cell.Click += (s, e) => HandleMove(idx);

                cells[i] = cell;
                grid.Controls.Add(cell, i % 3, i / 3);
            }

            boardHost.Controls.Add(grid);
            boardHost.Resize += (s, e) =>
            {
                grid.Location = new Point(
                    Math.Max(0, (boardHost.Width - grid.Width) / 2),
                    Math.Max(0, (boardHost.Height - grid.Height) / 2));
            };

            Controls.Add(boardHost);
            Controls.Add(topPanel);
        }

        private void HandleMove(int idx)
        {
            if (gameOver || !string.IsNullOrEmpty(cells[idx].Text)) return;

            cells[idx].Text = xTurn ? "X" : "O";
            cells[idx].ForeColor = xTurn
                ? Color.FromArgb(220, 65, 130)   // Pastel Rose X
                : Color.FromArgb(65, 125, 220);  // Retro Blue O

            int[]? winLine = CheckWinner();
            if (winLine != null)
            {
                gameOver = true;
                foreach (int w in winLine)
                    cells[w].BackColor = Theme.Mint;

                if (xTurn) xWins++; else oWins++;
                statusLabel.Text = $"Player {(xTurn ? "X" : "O")} Wins! ♡";
                UpdateScore();
                return;
            }

            bool full = true;
            foreach (var c in cells)
                if (string.IsNullOrEmpty(c.Text)) { full = false; break; }

            if (full)
            {
                gameOver = true;
                draws++;
                statusLabel.Text = "It's a Draw!";
                UpdateScore();
                return;
            }

            xTurn = !xTurn;
            statusLabel.Text = $"Player {(xTurn ? "X" : "O")}'s Turn";
        }

        private int[]? CheckWinner()
        {
            int[,] lines =
            {
                {0,1,2}, {3,4,5}, {6,7,8},
                {0,3,6}, {1,4,7}, {2,5,8},
                {0,4,8}, {2,4,6}
            };

            for (int r = 0; r < 8; r++)
            {
                int a = lines[r, 0], b = lines[r, 1], c = lines[r, 2];
                if (!string.IsNullOrEmpty(cells[a].Text) &&
                    cells[a].Text == cells[b].Text &&
                    cells[b].Text == cells[c].Text)
                {
                    return new[] { a, b, c };
                }
            }
            return null;
        }

        private void ResetBoard()
        {
            foreach (var c in cells)
            {
                c.Text = "";
                c.BackColor = Color.White;
            }
            xTurn = true;
            gameOver = false;
            statusLabel.Text = "Player X's Turn";
        }

        private void UpdateScore()
        {
            scoreLabel.Text = $"X: {xWins}   |   O: {oWins}   |   Draws: {draws}";
        }
    }
}