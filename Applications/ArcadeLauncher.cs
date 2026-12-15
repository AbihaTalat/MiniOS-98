using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniOS.Applications
{
    public class ArcadeLauncher : UserControl
    {
        private readonly Action<string> launchGame;

        public ArcadeLauncher(Action<string> launchGame)
        {
            this.launchGame = launchGame;

            BackColor = Color.FromArgb(255, 245, 250);
            Dock = DockStyle.Fill;

            BuildInterface();
        }

        private void BuildInterface()
        {
            Label title = new Label
            {
                Text = "MINIOS ARCADE",
                Font = new Font("Tahoma", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 75, 110),
                AutoSize = true,
                Location = new Point(25, 20)
            };

            Label subtitle = new Label
            {
                Text = "Pick a game and have some fun!",
                Font = new Font("Tahoma", 9),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(28, 58)
            };

            Controls.Add(title);
            Controls.Add(subtitle);

            AddGameButton(
                "TIC-TAC-TOE",
                "A classic two-player game",
                95,
                110
            );

            AddGameButton(
                "SNAKE",
                "Eat, grow and avoid yourself!",
                95,
                180
            );

            AddGameButton(
                "MINESWEEPER",
                "Find the safe tiles",
                95,
                250
            );

            Label footer = new Label
            {
                Text = "MINIOS GAME COLLECTION  •  HAVE FUN!",
                Font = new Font("Consolas", 8),
                ForeColor = Color.FromArgb(170, 110, 140),
                AutoSize = true,
                Location = new Point(75, 325)
            };

            Controls.Add(footer);
        }

        private void AddGameButton(
            string gameName,
            string description,
            int x,
            int y)
        {
            Button gameButton = new Button
            {
                Text = gameName + Environment.NewLine +
                       description,
                Location = new Point(x, y),
                Size = new Size(290, 58),
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(105, 65, 90),
                BackColor = Color.FromArgb(255, 220, 235),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            gameButton.FlatAppearance.BorderColor =
                Color.FromArgb(220, 160, 190);

            gameButton.FlatAppearance.BorderSize = 1;

            gameButton.Click += (sender, e) =>
            {
                launchGame(gameName == "TIC-TAC-TOE"
                    ? "Tic-Tac-Toe"
                    : gameName == "SNAKE"
                        ? "Snake"
                        : "Minesweeper");
            };

            Controls.Add(gameButton);
        }
    }
}