using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Applications.Games
{
    public class SnakeGame : UserControl
    {
        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private const int CellSize = 16;
        private const int GridCols = 26;
        private const int GridRows = 16;

        private readonly DoubleBufferedPanel board;
        private readonly Label scoreLabel;
        private readonly Label statusLabel;
        private readonly System.Windows.Forms.Timer gameTimer;
        private readonly Random rng = new();

        private readonly List<Point> snake = new();
        private Point food;
        private Point direction = new(1, 0);
        private Point nextDirection = new(1, 0);

        private int score;
        private int highScore;
        private bool isGameOver;

        public SnakeGame()
        {
            BackColor = Theme.PastelPinkBg;
            Dock = DockStyle.Fill;

            // Top HUD bar
            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Theme.WindowGrey
            };
            topBar.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, topBar.ClientRectangle, raised: false);

            scoreLabel = new Label
            {
                Text = "Score: 0   |   Best: 0",
                Font = new Font("Consolas", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 45, 95),
                Location = new Point(12, 14),
                AutoSize = true
            };

            statusLabel = new Label
            {
                Text = "Use Arrow Keys / WASD",
                Font = Theme.SmallFont,
                ForeColor = Color.DimGray,
                Location = new Point(215, 16),
                AutoSize = true
            };

            RetroButton restartBtn = new RetroButton(pastel: true)
            {
                Text = "Restart",
                Size = new Size(76, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(topBar.Width - 88, 10),
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold),
                TabStop = false
            };
            restartBtn.Click += (s, e) => StartNewGame();

            topBar.Controls.AddRange(new Control[] { scoreLabel, statusLabel, restartBtn });

            // Centered game board
            Panel host = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.PastelPinkBg
            };

            board = new DoubleBufferedPanel
            {
                Size = new Size(GridCols * CellSize, GridRows * CellSize),
                BackColor = Color.FromArgb(24, 30, 48),
                BorderStyle = BorderStyle.Fixed3D
            };
            board.Paint += DrawBoard;
            board.MouseDown += (s, e) => Focus();

            host.Controls.Add(board);
            host.Resize += (s, e) =>
            {
                board.Location = new Point(
                    Math.Max(0, (host.Width - board.Width) / 2),
                    Math.Max(0, (host.Height - board.Height) / 2));
            };

            Controls.Add(host);
            Controls.Add(topBar);

            gameTimer = new System.Windows.Forms.Timer { Interval = 115 };
            gameTimer.Tick += OnGameTick;

            StartNewGame();
        }

        private void StartNewGame()
        {
            snake.Clear();
            snake.Add(new Point(8, 8));
            snake.Add(new Point(7, 8));
            snake.Add(new Point(6, 8));

            direction = new Point(1, 0);
            nextDirection = new Point(1, 0);
            score = 0;
            isGameOver = false;

            SpawnFood();
            UpdateHud("Use Arrow Keys / WASD");
            gameTimer.Start();
            board.Invalidate();
            Focus();
        }

        private void SpawnFood()
        {
            for (int tries = 0; tries < 200; tries++)
            {
                Point p = new Point(rng.Next(0, GridCols), rng.Next(0, GridRows));
                if (!snake.Contains(p))
                {
                    food = p;
                    return;
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:
                case Keys.W:
                    if (direction.Y != 1) nextDirection = new Point(0, -1);
                    return true;

                case Keys.Down:
                case Keys.S:
                    if (direction.Y != -1) nextDirection = new Point(0, 1);
                    return true;

                case Keys.Left:
                case Keys.A:
                    if (direction.X != 1) nextDirection = new Point(-1, 0);
                    return true;

                case Keys.Right:
                case Keys.D:
                    if (direction.X != -1) nextDirection = new Point(1, 0);
                    return true;

                case Keys.Space:
                case Keys.Enter:
                    if (isGameOver) StartNewGame();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnGameTick(object? sender, EventArgs e)
        {
            if (isGameOver) return;

            direction = nextDirection;
            Point head = snake[0];
            Point next = new Point(head.X + direction.X, head.Y + direction.Y);

            // Wall or self collision
            if (next.X < 0 || next.X >= GridCols || next.Y < 0 || next.Y >= GridRows || snake.Contains(next))
            {
                isGameOver = true;
                gameTimer.Stop();
                UpdateHud("Game Over! Press Space");
                board.Invalidate();
                return;
            }

            snake.Insert(0, next);

            if (next == food)
            {
                score += 10;
                if (score > highScore) highScore = score;
                UpdateHud("Yum! +10");
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            board.Invalidate();
        }

        private void UpdateHud(string status)
        {
            scoreLabel.Text = $"Score: {score}   |   Best: {highScore}";
            statusLabel.Text = status;
        }

        private void DrawBoard(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Subtle retro grid
            using (var gridPen = new Pen(Color.FromArgb(35, 44, 68)))
            {
                for (int x = 0; x <= GridCols; x++)
                    g.DrawLine(gridPen, x * CellSize, 0, x * CellSize, GridRows * CellSize);
                for (int y = 0; y <= GridRows; y++)
                    g.DrawLine(gridPen, 0, y * CellSize, GridCols * CellSize, y * CellSize);
            }

            // Food (pastel pink strawberry pixel)
            using (var foodBrush = new SolidBrush(Color.FromArgb(255, 115, 165)))
                g.FillEllipse(foodBrush, food.X * CellSize + 2, food.Y * CellSize + 2, CellSize - 4, CellSize - 4);

            // Snake
            for (int i = 0; i < snake.Count; i++)
            {
                Point p = snake[i];
                Color c = i == 0
                    ? Color.FromArgb(145, 245, 195)  // Bright mint head
                    : Color.FromArgb(95, 205, 160);  // Pastel mint body

                using var brush = new SolidBrush(c);
                g.FillRectangle(brush, p.X * CellSize + 1, p.Y * CellSize + 1, CellSize - 2, CellSize - 2);
            }

            if (isGameOver)
            {
                using var dim = new SolidBrush(Color.FromArgb(155, 0, 0, 0));
                g.FillRectangle(dim, board.ClientRectangle);

                using var font = new Font("Tahoma", 14, FontStyle.Bold);
                string msg = $"GAME OVER\nScore: {score}\nPress Space or Restart";
                TextRenderer.DrawText(
                    g, msg, font, board.ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                gameTimer?.Stop();
                gameTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}