using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS
{
    public class LoginForm : Form
    {
        private readonly Panel bootPanel;
        private readonly Panel loginCard;
        private readonly ProgressBar bootBar;
        private readonly System.Windows.Forms.Timer bootTimer;

        private readonly TextBox usernameBox;
        private readonly TextBox passwordBox;
        private readonly Label errorLabel;

        public LoginForm(bool skipBoot = false)
        {
            Text = "MiniOS 98 — Welcome";
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(24, 52, 118);

            // ==========================================
            // 1. Y2K BOOT / STARTUP OVERLAY
            // ==========================================
            bootPanel = new Panel
            {
                Size = new Size(420, 200),
                BackColor = Color.Transparent
            };

            Label bootLogo = new Label
            {
                Text = "MiniOS 98",
                Font = new Font("Tahoma", 32, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(92, 24)
            };

            Label bootSub = new Label
            {
                Text = "Dial-up Dreams Edition  •  Starting up...",
                Font = new Font("Consolas", 10),
                ForeColor = Theme.PastelPink,
                AutoSize = true,
                Location = new Point(56, 86)
            };

            bootBar = new ProgressBar
            {
                Location = new Point(50, 126),
                Size = new Size(320, 20),
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            bootPanel.Controls.AddRange(new Control[] { bootLogo, bootSub, bootBar });

            // ==========================================
            // 2. RETRO LOGIN WINDOW CARD
            // ==========================================
            loginCard = new Panel
            {
                Size = new Size(390, 265),
                BackColor = Theme.WindowGrey,
                Visible = false
            };
            loginCard.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, loginCard.ClientRectangle, raised: true);

            Panel titleBar = new Panel
            {
                Location = new Point(4, 4),
                Size = new Size(loginCard.Width - 8, 28)
            };
            titleBar.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    titleBar.ClientRectangle, Theme.DarkBlue, Theme.PinkTitle, LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, titleBar.ClientRectangle);
            };

            Label titleLbl = new Label
            {
                Text = "♥ Welcome to MiniOS — User Login",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = Theme.TitleFont,
                AutoSize = true,
                Location = new Point(8, 6)
            };
            titleBar.Controls.Add(titleLbl);

            Label infoLbl = new Label
            {
                Text = "Enter your username and password to log on to MiniOS.",
                Font = Theme.SmallFont,
                Location = new Point(22, 46),
                AutoSize = true
            };

            Label userLbl = new Label
            {
                Text = "Username:",
                Font = Theme.MainFont,
                Location = new Point(22, 82),
                AutoSize = true
            };

            usernameBox = new TextBox
            {
                Text = "abiha",
                Font = new Font("Tahoma", 10),
                Location = new Point(112, 79),
                Width = 248
            };

            Label passLbl = new Label
            {
                Text = "Password:",
                Font = Theme.MainFont,
                Location = new Point(22, 120),
                AutoSize = true
            };

            passwordBox = new TextBox
            {
                Text = "1234",
                Font = new Font("Tahoma", 10),
                Location = new Point(112, 117),
                Width = 248,
                UseSystemPasswordChar = true
            };

            Label hintLbl = new Label
            {
                Text = "Demo accounts:  abiha / 1234   or   admin / 1234",
                Font = new Font("Consolas", 8),
                ForeColor = Color.DimGray,
                Location = new Point(22, 152),
                AutoSize = true
            };

            errorLabel = new Label
            {
                Text = "",
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(195, 35, 70),
                Location = new Point(22, 174),
                AutoSize = true
            };

            RetroButton loginBtn = new RetroButton(pastel: true)
            {
                Text = "Log In",
                Size = new Size(92, 32),
                Location = new Point(22, 208),
                Font = new Font("Tahoma", 9, FontStyle.Bold)
            };
            loginBtn.Click += (s, e) => TryLogin();

            RetroButton guestBtn = new RetroButton(pastel: false)
            {
                Text = "Guest",
                Size = new Size(86, 32),
                Location = new Point(122, 208)
            };
            guestBtn.Click += (s, e) =>
            {
                Theme.CurrentUser = "Guest";
                DialogResult = DialogResult.OK;
                Close();
            };

            RetroButton exitBtn = new RetroButton(pastel: false)
            {
                Text = "Shut Down",
                Size = new Size(92, 32),
                Location = new Point(268, 208)
            };
            exitBtn.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            loginCard.Controls.AddRange(new Control[]
            {
                titleBar, infoLbl, userLbl, usernameBox, passLbl, passwordBox,
                hintLbl, errorLabel, loginBtn, guestBtn, exitBtn
            });

            AcceptButton = loginBtn;

            Controls.Add(bootPanel);
            Controls.Add(loginCard);

            Resize += (s, e) => CenterCards();
            CenterCards();

            // Boot timer
            bootTimer = new System.Windows.Forms.Timer { Interval = 25 };
            bootTimer.Tick += (s, e) =>
            {
                if (bootBar.Value < 100)
                {
                    bootBar.Value = Math.Min(100, bootBar.Value + 4);
                }
                else
                {
                    bootTimer.Stop();
                    ShowLoginCard();
                }
            };

            if (skipBoot)
                ShowLoginCard();
            else
                bootTimer.Start();
        }

        private void ShowLoginCard()
        {
            bootPanel.Visible = false;
            loginCard.Visible = true;
            CenterCards();
            passwordBox.Focus();
        }

        private void CenterCards()
        {
            bootPanel.Location = new Point(
                (ClientSize.Width - bootPanel.Width) / 2,
                (ClientSize.Height - bootPanel.Height) / 2);

            loginCard.Location = new Point(
                (ClientSize.Width - loginCard.Width) / 2,
                (ClientSize.Height - loginCard.Height) / 2);
        }

        private void TryLogin()
        {
            string user = usernameBox.Text.Trim();
            string pass = passwordBox.Text;

            bool valid =
                (user.Equals("abiha", StringComparison.OrdinalIgnoreCase) && (pass == "1234" || pass == "minios")) ||
                (user.Equals("admin", StringComparison.OrdinalIgnoreCase) && (pass == "1234" || pass == "admin"));

            if (valid)
            {
                Theme.CurrentUser = char.ToUpper(user[0]) + user[1..].ToLower();
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                errorLabel.Text = "Invalid username or password. Try abiha / 1234.";
                passwordBox.SelectAll();
                passwordBox.Focus();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var bg = new LinearGradientBrush(
                rect,
                Color.FromArgb(20, 42, 104),
                Color.FromArgb(148, 114, 188),
                LinearGradientMode.ForwardDiagonal);
            e.Graphics.FillRectangle(bg, rect);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                bootTimer?.Stop();
                bootTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}