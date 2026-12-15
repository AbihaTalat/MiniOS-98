using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Mascot
{
    public class CompanionPanel : Panel
    {
        private readonly DesktopMascot mascot;
        private readonly Label moodLabel;
        private readonly Label statusLabel;
        private readonly Label timeLabel;
        private readonly Label greetingLabel;
        private readonly RetroButton animToggleBtn;
        private readonly RetroButton hideBtn;
        private readonly ComboBox gamePicker;
        private readonly System.Windows.Forms.Timer refreshTimer;

        private bool dragging;
        private Point dragStartScreen;
        private Point dragStartPos;

        public CompanionPanel(DesktopMascot mascot)
        {
            this.mascot = mascot;

            Size = new Size(340, 415);
            BackColor = Theme.PastelPinkBg;
            DoubleBuffered = true;

            // Title bar
            Panel titleBar = new Panel
            {
                Location = new Point(4, 4),
                Size = new Size(Width - 8, 26)
            };
            titleBar.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    titleBar.ClientRectangle, Theme.PinkTitle, Theme.Lavender, LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, titleBar.ClientRectangle);
            };

            Label titleLbl = new Label
            {
                Text = $"♡ {mascot.MascotName} — Companion Utility",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = Theme.TitleFont,
                AutoSize = true,
                Location = new Point(8, 5)
            };

            RetroButton closeBtn = new RetroButton(pastel: true)
            {
                Text = "×",
                Size = new Size(20, 18),
                Location = new Point(titleBar.Width - 24, 4),
                Font = new Font("Tahoma", 8, FontStyle.Bold)
            };
            closeBtn.Click += (s, e) => Visible = false;

            titleBar.Controls.Add(titleLbl);
            titleBar.Controls.Add(closeBtn);

            titleBar.MouseDown += StartDrag;
            titleLbl.MouseDown += StartDrag;
            titleBar.MouseMove += DoDrag;
            titleLbl.MouseMove += DoDrag;
            titleBar.MouseUp += StopDrag;
            titleLbl.MouseUp += StopDrag;

            // Info card
            Panel infoCard = new Panel
            {
                Location = new Point(12, 38),
                Size = new Size(Width - 24, 96),
                BackColor = Color.White
            };
            infoCard.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, infoCard.ClientRectangle, raised: false, pastel: true);

            Label nameLbl = new Label
            {
                Text = $"{mascot.MascotName} (Squishy Jelly Pet)",
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(95, 65, 115),
                Location = new Point(10, 8),
                AutoSize = true
            };

            greetingLabel = new Label
            {
                Font = Theme.SmallFont,
                ForeColor = Color.FromArgb(120, 85, 110),
                Location = new Point(10, 29),
                AutoSize = true
            };

            moodLabel = new Label
            {
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(195, 85, 140),
                Location = new Point(10, 49),
                AutoSize = true
            };

            statusLabel = new Label
            {
                Font = Theme.SmallFont,
                ForeColor = Color.DimGray,
                Location = new Point(145, 49),
                Size = new Size(162, 18),
                AutoEllipsis = true
            };

            timeLabel = new Label
            {
                Font = new Font("Consolas", 8.5f),
                ForeColor = Color.FromArgb(100, 95, 125),
                Location = new Point(10, 72),
                AutoSize = true
            };

            infoCard.Controls.AddRange(new Control[] { nameLbl, greetingLabel, moodLabel, statusLabel, timeLabel });

            // Action buttons (2 columns)
            int y = 144;
            AddActionButton("♡ Pet Mochi", 12, y, 152, true, () => mascot.Pet());
            AddActionButton("🍓 Feed Snack", 174, y, 154, true, () => mascot.Feed());

            y += 36;
            AddActionButton("♪ Dance!", 12, y, 152, true, () => mascot.Dance());
            AddActionButton("✨ Play Game", 174, y, 154, true, StartSelectedGame);

            y += 36;
            Label gameLbl = new Label
            {
                Text = "Mini-Game:",
                Font = Theme.SmallFont,
                Location = new Point(14, y + 5),
                AutoSize = true
            };
            gamePicker = new ComboBox
            {
                Location = new Point(84, y + 1),
                Size = new Size(244, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.SmallFont
            };
            gamePicker.Items.AddRange(new object[]
            {
                "Catch the Sparkle",
                "Boop Challenge",
                "Follow the Cursor",
                "Hide & Seek",
                "Reaction Game"
            });
            gamePicker.SelectedIndex = 0;

            y += 36;
            AddActionButton("🌙 Put to Sleep", 12, y, 152, false, () => mascot.PutToSleep());
            AddActionButton("☀ Wake Up", 174, y, 154, false, () => mascot.WakeUp());

            y += 36;
            AddActionButton("🎨 Appearance", 12, y, 152, false, () => mascot.CycleSkin());
            AddActionButton("↕ Change Size", 174, y, 154, false, () => mascot.CycleSize());

            y += 36;
            animToggleBtn = AddActionButton("⏸ Pause Anims", 12, y, 152, false, () =>
            {
                mascot.ToggleAnimations();
                RefreshInfo();
            });
            hideBtn = AddActionButton("👁 Hide Mascot", 174, y, 154, false, () =>
            {
                mascot.SetMascotVisible(!mascot.Visible);
                RefreshInfo();
            });

            y += 36;
            AddActionButton("↺ Reset Position to Corner", 12, y, 316, false, () => mascot.ResetPosition());

            Controls.Add(titleBar);
            Controls.Add(infoCard);
            Controls.Add(gameLbl);
            Controls.Add(gamePicker);

            refreshTimer = new System.Windows.Forms.Timer { Interval = 500 };
            refreshTimer.Tick += (s, e) => RefreshInfo();
            refreshTimer.Start();
            RefreshInfo();
        }

        private RetroButton AddActionButton(string text, int x, int y, int width, bool pastel, Action onClick)
        {
            RetroButton btn = new RetroButton(pastel)
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 29),
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold)
            };
            btn.Click += (s, e) =>
            {
                onClick();
                RefreshInfo();
            };
            Controls.Add(btn);
            return btn;
        }

        private void StartSelectedGame()
        {
            string selected = gamePicker.SelectedItem?.ToString() ?? "Boop Challenge";
            mascot.StartMiniGame(selected);
        }

        public void RefreshInfo()
        {
            greetingLabel.Text = mascot.GetTimeGreeting();
            moodLabel.Text = $"Mood: {mascot.CurrentMood}";
            statusLabel.Text = $"● {mascot.CurrentStatusText}";
            timeLabel.Text = DateTime.Now.ToString("ddd, MMM dd  •  h:mm:ss tt");
            animToggleBtn.Text = mascot.AnimationsEnabled ? "⏸ Pause Anims" : "▶ Resume Anims";
            hideBtn.Text = mascot.Visible ? "👁 Hide Mascot" : "👁 Show Mascot";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RetroUI.DrawBevel(e.Graphics, ClientRectangle, raised: true, pastel: true);
        }

        private void StartDrag(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dragging = true;
            dragStartScreen = Cursor.Position;
            dragStartPos = Location;
            if (sender is Control c) c.Capture = true;
        }

        private void DoDrag(object? sender, MouseEventArgs e)
        {
            if (!dragging) return;
            Point cur = Cursor.Position;
            Location = new Point(
                dragStartPos.X + (cur.X - dragStartScreen.X),
                Math.Max(0, dragStartPos.Y + (cur.Y - dragStartScreen.Y)));
        }

        private void StopDrag(object? sender, MouseEventArgs e)
        {
            dragging = false;
            if (sender is Control c) c.Capture = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                refreshTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}