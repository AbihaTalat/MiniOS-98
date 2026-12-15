using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Mascot
{
    public class DesktopMascot : Control
    {
        private readonly System.Windows.Forms.Timer animTimer;
        private readonly System.Windows.Forms.Timer bubbleTimer;
        private readonly Random rng = new();

        private string currentMessage = "";
        private bool showBubble = false;
        private bool isBlinking = false;
        private bool isHappy = false;
        private bool isSleeping = false;
        private int bobTick = 0;
        private int blinkCounter = 0;
        private int skinIndex = 0;
        private int sizeIndex = 1;

        // Playable mini-game state
        private string activeGame = "";
        private int gameScore = 0;
        private int gameTicksLeft = 0;

        // Dragging state
        private bool isDragging = false;
        private Point dragStartMouse;
        private Point dragStartControl;
        private bool movedDuringDrag = false;

        private readonly string[] chatLines =
        {
            "Hi! I'm Mochi ♡",
            "MiniOS 98 is running smooth!",
            "Try MiniTunes for some music ♪",
            "Double-click Bubbles to relax~",
            "Don't forget to save your notes!",
            "You're going to crush this demo! ★",
            "Pat pat~ Thanks! ♡",
            "Psst... try the Arcade games!"
        };

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MascotName { get; set; } = "Mochi";

        public string CurrentMood { get; private set; } = "Happy ♡";
        public string CurrentStatusText { get; private set; } = "Hanging out on desktop";
        public bool AnimationsEnabled { get; private set; } = true;

        public DesktopMascot()
        {
            Size = new Size(210, 150);
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            BackColor = Color.Transparent;

            SetupContextMenu();

            animTimer = new System.Windows.Forms.Timer { Interval = 120 };
            animTimer.Tick += (s, e) =>
            {
                bobTick++;
                blinkCounter++;

                if (blinkCounter == 28) isBlinking = true;
                else if (blinkCounter >= 30)
                {
                    isBlinking = false;
                    blinkCounter = 0;
                }

                if (!string.IsNullOrEmpty(activeGame))
                {
                    gameTicksLeft--;

                    if (activeGame == "Follow the Cursor" && Parent != null)
                    {
                        Point target = Parent.PointToClient(Cursor.Position);
                        int tx = Math.Clamp(target.X - Width / 2, 0, Math.Max(0, Parent.ClientSize.Width - Width));
                        int ty = Math.Clamp(target.Y - Height / 2, 0, Math.Max(0, Parent.ClientSize.Height - Height - 40));
                        Left += (tx - Left) / 5;
                        Top += (ty - Top) / 5;
                    }

                    if (gameTicksLeft <= 0)
                    {
                        string finished = activeGame;
                        activeGame = "";
                        CurrentMood = "Happy ♡";
                        CurrentStatusText = "Hanging out on desktop";
                        Say(finished == "Follow the Cursor"
                            ? "That was fun! ♡"
                            : $"Time's up! Score: {gameScore} ★", happy: true);
                    }
                }

                Invalidate();
            };
            animTimer.Start();

            bubbleTimer = new System.Windows.Forms.Timer { Interval = 4500 };
            bubbleTimer.Tick += (s, e) =>
            {
                bubbleTimer.Stop();
                showBubble = false;
                isHappy = false;
                Invalidate();
            };
        }

        private void SetupContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Pet Mochi ♡", null, (s, e) => Pet());
            menu.Items.Add("Random Tip", null, (s, e) => Say(chatLines[rng.Next(chatLines.Length)]));
            menu.Items.Add("Companion Panel", null, (s, e) => OpenCompanionPanel());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Reset Position", null, (s, e) => ResetPosition());
            menu.Items.Add("Hide Mochi", null, (s, e) => SetMascotVisible(false));
            ContextMenuStrip = menu;
        }

        public void ResetPosition()
        {
            if (Parent == null) return;
            Left = Math.Max(20, Parent.ClientSize.Width - Width - 26);
            Top = Math.Max(20, Parent.ClientSize.Height - Height - 52);
            Invalidate();
        }

        public void LaunchStartupEntrance()
        {
            Say($"Welcome back, {Theme.CurrentUser}! ♡", happy: true);
        }

        public void SetMascotVisible(bool visible)
        {
            Visible = visible;
            if (visible)
            {
                BringToFront();
                Say("I'm back! ♡", happy: true);
            }
        }

        public void Say(string message, bool happy = false)
        {
            currentMessage = message;
            showBubble = !string.IsNullOrWhiteSpace(message);
            isHappy = happy;
            bubbleTimer.Stop();
            if (showBubble) bubbleTimer.Start();
            Invalidate();
        }

        public string GetTimeGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 12) return $"Good morning, {Theme.CurrentUser}! ☀";
            if (hour < 18) return $"Good afternoon, {Theme.CurrentUser}! ♡";
            return $"Good evening, {Theme.CurrentUser}! ★";
        }

        public void Pet()
        {
            isSleeping = false;
            CurrentMood = "Loved ♡";
            CurrentStatusText = "Purring happily";
            Say("Hehe, thank you for the pets! ♡", happy: true);
        }

        public void Feed()
        {
            isSleeping = false;
            CurrentMood = "Full & Happy";
            CurrentStatusText = "Snacking on strawberries";
            Say("Yum! Strawberry mochi! 🍓", happy: true);
        }

        public void Dance()
        {
            isSleeping = false;
            CurrentMood = "Vibing ♪";
            CurrentStatusText = "Dancing to Y2K beats";
            Say("♪ Dance party time! ♪", happy: true);
        }

        public void PutToSleep()
        {
            isSleeping = true;
            activeGame = "";
            CurrentMood = "Sleepy zZz";
            CurrentStatusText = "Taking a quick nap";
            Say("zZz... wake me if you need me~", happy: false);
        }

        public void WakeUp()
        {
            isSleeping = false;
            CurrentMood = "Awake!";
            CurrentStatusText = "Ready to help";
            Say("Good morning! I'm awake! ★", happy: true);
        }

        public void CycleSkin()
        {
            skinIndex = (skinIndex + 1) % 3;
            string[] names = { "Strawberry Pink", "Lavender Cream", "Mint Matcha" };
            CurrentStatusText = $"Wearing {names[skinIndex]}";
            Say($"Switched to {names[skinIndex]}! ♡", happy: true);
        }

        public void CycleSize()
        {
            sizeIndex = (sizeIndex + 1) % 3;
            Size = sizeIndex switch
            {
                0 => new Size(185, 135),
                2 => new Size(235, 170),
                _ => new Size(210, 150)
            };
            ResetPosition();
            Say("Adjusted my size! ★", happy: true);
        }

        public void ToggleAnimations()
        {
            AnimationsEnabled = !AnimationsEnabled;
            if (AnimationsEnabled) animTimer.Start();
            else animTimer.Stop();
            CurrentStatusText = AnimationsEnabled ? "Animations ON" : "Animations PAUSED";
            Invalidate();
        }

        public void StartMiniGame(string gameName = "Boop Challenge")
        {
            isSleeping = false;
            activeGame = gameName;
            gameScore = 0;
            gameTicksLeft = 100; // ~12 seconds
            CurrentMood = "Playful ★";
            CurrentStatusText = $"Playing {gameName}";

            if (!AnimationsEnabled)
            {
                AnimationsEnabled = true;
                animTimer.Start();
            }

            if (gameName == "Follow the Cursor")
            {
                Say("Move your mouse! I'll chase it! ★", happy: true);
            }
            else if (gameName == "Hide & Seek" && Parent != null)
            {
                JumpToRandomSpot();
                Say("Found me? Click me! ★", happy: true);
            }
            else
            {
                Say($"{gameName}! Click Mochi fast! ★", happy: true);
            }
        }

        private void JumpToRandomSpot()
        {
            if (Parent == null) return;
            Left = rng.Next(20, Math.Max(25, Parent.ClientSize.Width - Width - 20));
            Top = rng.Next(20, Math.Max(25, Parent.ClientSize.Height - Height - 60));
            BringToFront();
        }

        public void OpenCompanionPanel()
        {
            if (Parent == null) return;

            foreach (Control c in Parent.Controls)
            {
                if (c is CompanionPanel existing)
                {
                    existing.Visible = true;
                    existing.BringToFront();
                    existing.RefreshInfo();
                    return;
                }
            }

            CompanionPanel panel = new CompanionPanel(this);
            panel.Location = new Point(
                Math.Max(20, (Parent.ClientSize.Width - panel.Width) / 2),
                Math.Max(20, (Parent.ClientSize.Height - panel.Height - 40) / 2));
            Parent.Controls.Add(panel);
            panel.BringToFront();
        }

        // ==========================================
        // TRUE TRANSPARENCY OVER RETRO WALLPAPER
        // ==========================================

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Parent != null)
            {
                foreach (Control c in Parent.Controls)
                {
                    if (c is RetroWallpaper wp && wp.CurrentBitmap != null)
                    {
                        e.Graphics.DrawImageUnscaled(wp.CurrentBitmap, -Left, -Top);
                        return;
                    }
                }
            }
            base.OnPaintBackground(e);
        }

        // ==========================================
        // PAINT SPEECH BUBBLE + MOCHI
        // ==========================================

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int bobY = isSleeping ? 0 : (int)Math.Round(Math.Sin(bobTick * 0.45) * 3.0);

            int mochiW = 68;
            int mochiH = 58;
            int mx = (Width - mochiW) / 2;
            int my = Height - mochiH - 10 + bobY;

            // 1. Crisp Rounded Speech Bubble above Mochi
            if (showBubble && !string.IsNullOrWhiteSpace(currentMessage))
            {
                DrawSpeechBubble(g, currentMessage, mx + mochiW / 2, my - 12);
            }

            // 2. Soft ground shadow beneath Mochi
            using (var shadow = new SolidBrush(Color.FromArgb(65, 20, 20, 40)))
                g.FillEllipse(shadow, mx + 10, Height - 14, mochiW - 20, 9);

            // 3. Skin palette
            (Color topCol, Color botCol) = skinIndex switch
            {
                1 => (Color.FromArgb(248, 244, 255), Color.FromArgb(214, 198, 252)), // Lavender
                2 => (Color.FromArgb(242, 255, 248), Color.FromArgb(198, 242, 218)), // Mint
                _ => (Color.FromArgb(255, 250, 253), Color.FromArgb(255, 224, 238))  // Strawberry Pink
            };

            Rectangle bodyRect = new Rectangle(mx, my, mochiW, mochiH);
            Point[] leftEar = { new(mx + 10, my + 12), new(mx + 18, my - 6), new(mx + 28, my + 6) };
            Point[] rightEar = { new(mx + mochiW - 10, my + 12), new(mx + mochiW - 18, my - 6), new(mx + mochiW - 28, my + 6) };

            using var bodyBrush = new LinearGradientBrush(bodyRect, topCol, botCol, LinearGradientMode.Vertical);
            using var outlinePen = new Pen(Color.FromArgb(85, 58, 78), 2.2f);

            g.FillPolygon(bodyBrush, leftEar);
            g.DrawPolygon(outlinePen, leftEar);
            g.FillPolygon(bodyBrush, rightEar);
            g.DrawPolygon(outlinePen, rightEar);

            g.FillEllipse(bodyBrush, bodyRect);
            g.DrawEllipse(outlinePen, bodyRect);

            using (var shine = new SolidBrush(Color.FromArgb(165, Color.White)))
                g.FillEllipse(shine, mx + 14, my + 7, 18, 9);

            using (var blush = new SolidBrush(Color.FromArgb(150, 255, 145, 185)))
            {
                g.FillEllipse(blush, mx + 10, my + 31, 11, 7);
                g.FillEllipse(blush, mx + mochiW - 21, my + 31, 11, 7);
            }

            using var facePen = new Pen(Color.FromArgb(65, 42, 60), 2.2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            using var eyeBrush = new SolidBrush(Color.FromArgb(65, 42, 60));

            if (isSleeping || isBlinking)
            {
                g.DrawLine(facePen, mx + 19, my + 27, mx + 27, my + 27);
                g.DrawLine(facePen, mx + mochiW - 27, my + 27, mx + mochiW - 19, my + 27);
            }
            else if (isHappy)
            {
                g.DrawArc(facePen, mx + 18, my + 22, 10, 10, 200, 140);
                g.DrawArc(facePen, mx + mochiW - 28, my + 22, 10, 10, 200, 140);
            }
            else
            {
                g.FillEllipse(eyeBrush, mx + 20, my + 23, 7, 8);
                g.FillEllipse(eyeBrush, mx + mochiW - 27, my + 23, 7, 8);
                g.FillEllipse(Brushes.White, mx + 21, my + 24, 3, 3);
                g.FillEllipse(Brushes.White, mx + mochiW - 26, my + 24, 3, 3);
            }

            g.DrawArc(facePen, mx + 28, my + 31, 6, 5, 0, 180);
            g.DrawArc(facePen, mx + 34, my + 31, 6, 5, 0, 180);
        }

        private void DrawSpeechBubble(Graphics g, string text, int tailTipX, int tailTipY)
        {
            using var font = new Font("Tahoma", 8.5f, FontStyle.Bold);
            Size textSize = TextRenderer.MeasureText(
                text, font, new Size(Width - 28, 60),
                TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter);

            int padX = 12;
            int padY = 7;
            int bw = Math.Min(Width - 10, Math.Max(92, textSize.Width + padX * 2));
            int bh = Math.Min(64, Math.Max(28, textSize.Height + padY * 2));

            int bx = Math.Clamp(tailTipX - bw / 2, 4, Width - bw - 4);
            int by = Math.Max(4, tailTipY - bh - 9);

            Rectangle bubbleRect = new Rectangle(bx, by, bw, bh);
            Rectangle shadowRect = new Rectangle(bx + 2, by + 2, bw, bh);

            using (var shadowPath = CreateRoundedRect(shadowRect, 12))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(55, 25, 20, 45)))
                g.FillPath(shadowBrush, shadowPath);

            using (var path = CreateRoundedRect(bubbleRect, 12))
            using (var fill = new SolidBrush(Color.FromArgb(252, 255, 250, 253)))
            using (var border = new Pen(Color.FromArgb(195, 110, 155), 1.8f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);

                int tx = Math.Clamp(tailTipX, bx + 16, bx + bw - 16);
                Point[] tail =
                {
                    new(tx - 6, by + bh - 1),
                    new(tx + 6, by + bh - 1),
                    new(tx, by + bh + 9)
                };
                g.FillPolygon(fill, tail);
                g.DrawLine(border, tail[0], tail[2]);
                g.DrawLine(border, tail[1], tail[2]);
            }

            Rectangle textRect = new Rectangle(bx + 6, by + 4, bw - 12, bh - 8);
            TextRenderer.DrawText(
                g, text, font, textRect, Color.FromArgb(70, 40, 65),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private static GraphicsPath CreateRoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ==========================================
        // DRAG & CLICK INTERACTION
        // ==========================================

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                movedDuringDrag = false;
                dragStartMouse = Cursor.Position;
                dragStartControl = Location;
                BringToFront();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!isDragging || Parent == null) return;

            int dx = Cursor.Position.X - dragStartMouse.X;
            int dy = Cursor.Position.Y - dragStartMouse.Y;
            if (Math.Abs(dx) > 4 || Math.Abs(dy) > 4)
                movedDuringDrag = true;

            int newX = Math.Clamp(dragStartControl.X + dx, 0, Parent.ClientSize.Width - Width);
            int newY = Math.Clamp(dragStartControl.Y + dy, 0, Parent.ClientSize.Height - Height - 40);
            Location = new Point(newX, newY);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                if (!movedDuringDrag)
                {
                    if (!string.IsNullOrEmpty(activeGame) && activeGame != "Follow the Cursor")
                    {
                        gameScore++;
                        if (activeGame == "Hide & Seek" || activeGame == "Catch the Sparkle" || activeGame == "Reaction Game")
                            JumpToRandomSpot();

                        Say($"Boop! Score: {gameScore} ★", happy: true);
                    }
                    else
                    {
                        Say(chatLines[rng.Next(chatLines.Length)], happy: true);
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animTimer?.Stop();
                animTimer?.Dispose();
                bubbleTimer?.Stop();
                bubbleTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}