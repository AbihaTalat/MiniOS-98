using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class DesktopBuddy : Control
    {
        private enum BuddyState { Idle, Walking, Hopping }

        private readonly System.Windows.Forms.Timer animTimer;
        private readonly Random rng = new();

        // Dragging
        private bool dragging;
        private Point dragStartScreen;
        private Point dragStartPos;
        private bool movedDuringDrag;

        // Movement & animation state
        private BuddyState state = BuddyState.Walking;
        private int stateTicks = 60;
        private bool facingRight = false;
        private int walkSpeed = 2;
        private int frame = 0;

        // Jump physics
        private int hopOffset = 0;
        private int hopVelocity = 0;

        // Facial expressions
        private int blinkTimer = 40;
        private bool isBlinking = false;
        private int happyTicks = 0;

        // Speech bubble
        private string speechText = "hi cutie! ♡";
        private int speechTicks = 50;

        private readonly string[] quotes =
        {
            "hi cutie! ♡",
            "try MiniPaint!",
            "stay hydrated~",
            "u r doing great!",
            "meow.exe running",
            "click cutie.exe!",
            "luv this desktop ♡",
            "purr~ ♡"
        };

        public DesktopBuddy()
        {
            Size = new Size(136, 122);
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);

            animTimer = new System.Windows.Forms.Timer { Interval = 55 };
            animTimer.Tick += OnTick;
            animTimer.Start();

            UpdateSilhouetteRegion();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            frame++;

            // Blinking
            if (isBlinking)
            {
                if (frame % 3 == 0)
                {
                    isBlinking = false;
                    blinkTimer = rng.Next(45, 110);
                }
            }
            else if (--blinkTimer <= 0)
            {
                isBlinking = true;
            }

            if (happyTicks > 0) happyTicks--;

            // Speech bubble countdown
            if (speechTicks > 0)
            {
                speechTicks--;
                if (speechTicks == 0)
                    speechText = "";
            }

            // Autonomous roaming when not dragged
            if (!dragging && Parent != null)
            {
                int taskbarHeight = Parent.Controls["MiniOSTaskbar"]?.Height ?? 40;
                int floorY = Parent.ClientSize.Height - taskbarHeight - Height + 8;

                // Gently settle down to the taskbar if dropped up high
                if (Top < floorY - 4)
                {
                    Top = Math.Min(floorY, Top + 6);
                }
                else
                {
                    stateTicks--;
                    if (stateTicks <= 0)
                    {
                        int roll = rng.Next(100);
                        if (roll < 55)
                        {
                            state = BuddyState.Walking;
                            stateTicks = rng.Next(45, 120);
                            if (rng.Next(2) == 0) facingRight = !facingRight;
                        }
                        else if (roll < 80)
                        {
                            state = BuddyState.Idle;
                            stateTicks = rng.Next(35, 80);
                        }
                        else
                        {
                            state = BuddyState.Hopping;
                            hopVelocity = -9;
                            hopOffset = 0;
                            stateTicks = 25;
                        }
                    }

                    if (state == BuddyState.Walking)
                    {
                        int nextX = Left + (facingRight ? walkSpeed : -walkSpeed);
                        if (nextX < 10)
                        {
                            nextX = 10;
                            facingRight = true;
                        }
                        else if (nextX > Parent.ClientSize.Width - Width - 10)
                        {
                            nextX = Parent.ClientSize.Width - Width - 10;
                            facingRight = false;
                        }
                        Left = nextX;
                    }
                    else if (state == BuddyState.Hopping)
                    {
                        hopOffset += hopVelocity;
                        hopVelocity += 2;
                        if (hopOffset >= 0)
                        {
                            hopOffset = 0;
                            state = BuddyState.Idle;
                            stateTicks = 20;
                        }
                    }
                }
            }

            UpdateSilhouetteRegion();
            Invalidate();
        }

        private int GetBodyY()
        {
            int walkBob = (state == BuddyState.Walking) ? (int)(Math.Sin(frame * 0.65) * 3) : 0;
            int idleBob = (state == BuddyState.Idle) ? (int)(Math.Sin(frame * 0.25) * 1.5) : 0;
            return 48 + walkBob + idleBob + hopOffset;
        }

        /// <summary>
        /// Clips the control to the exact shape of the cat (+ speech bubble) so there is NO background box.
        /// </summary>
        private void UpdateSilhouetteRegion()
        {
            using GraphicsPath path = new GraphicsPath();
            int cx = 34;
            int cy = GetBodyY();

            // Speech bubble region (only when talking)
            if (!string.IsNullOrEmpty(speechText))
            {
                path.AddRectangle(new Rectangle(4, 2, Width - 8, 28));
            }

            // Ears
            path.AddPolygon(new[] { new Point(cx + 6, cy + 16), new Point(cx + 12, cy - 6), new Point(cx + 26, cy + 10) });
            path.AddPolygon(new[] { new Point(cx + 42, cy + 10), new Point(cx + 56, cy - 6), new Point(cx + 62, cy + 16) });

            // Head & body
            path.AddEllipse(cx + 4, cy + 4, 60, 54);

            // Tail area (generous pill on whichever side the tail is)
            int tailX = facingRight ? cx - 14 : cx + 56;
            path.AddEllipse(tailX, cy + 18, 26, 30);

            // Paws
            path.AddEllipse(cx + 14, cy + 46, 18, 15);
            path.AddEllipse(cx + 36, cy + 46, 18, 15);

            Region? oldRegion = Region;
            Region = new Region(path);
            oldRegion?.Dispose();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;
                movedDuringDrag = false;
                dragStartScreen = Cursor.Position;
                dragStartPos = Location;
                hopOffset = 0;
                Capture = true;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging)
            {
                Point cur = Cursor.Position;
                int dx = cur.X - dragStartScreen.X;
                int dy = cur.Y - dragStartScreen.Y;
                if (Math.Abs(dx) > 3 || Math.Abs(dy) > 3)
                    movedDuringDrag = true;

                Location = new Point(dragStartPos.X + dx, Math.Max(0, dragStartPos.Y + dy));
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (dragging)
            {
                dragging = false;
                Capture = false;

                if (!movedDuringDrag)
                {
                    speechText = quotes[rng.Next(quotes.Length)];
                    speechTicks = 50;
                    happyTicks = 22;
                    state = BuddyState.Hopping;
                    hopVelocity = -8;
                    hopOffset = 0;
                    UpdateSilhouetteRegion();
                    Invalidate();
                }
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Speech bubble
            if (!string.IsNullOrEmpty(speechText))
            {
                Rectangle bubble = new Rectangle(5, 3, Width - 10, 26);
                using var bubbleBg = new SolidBrush(Theme.PastelPinkBg);
                using var bubblePen = new Pen(Color.FromArgb(145, 95, 120), 1.5f);
                g.FillRectangle(bubbleBg, bubble);
                g.DrawRectangle(bubblePen, bubble);

                TextRenderer.DrawText(
                    g,
                    speechText,
                    Theme.SmallFont,
                    bubble,
                    Color.FromArgb(85, 45, 70),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            int cx = 34;
            int cy = GetBodyY();

            using var outline = new Pen(Color.FromArgb(85, 60, 75), 2);
            using var tailPen = new Pen(Color.FromArgb(85, 60, 75), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var tailFill = new Pen(Color.White, 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var bodyBrush = new SolidBrush(Color.White);
            using var earPink = new SolidBrush(Theme.PastelPink);
            using var blush = new SolidBrush(Color.FromArgb(255, 175, 200));
            using var eyeBrush = new SolidBrush(Color.FromArgb(65, 45, 60));

            // Wagging tail
            float wag = (float)Math.Sin(frame * 0.45) * 6f;
            if (facingRight)
            {
                g.DrawBezier(tailPen, cx + 10, cy + 40, cx - 6, cy + 36 + wag, cx - 10, cy + 24 + wag, cx - 2, cy + 22 + wag);
                g.DrawBezier(tailFill, cx + 10, cy + 40, cx - 6, cy + 36 + wag, cx - 10, cy + 24 + wag, cx - 2, cy + 22 + wag);
            }
            else
            {
                g.DrawBezier(tailPen, cx + 58, cy + 40, cx + 74, cy + 36 + wag, cx + 78, cy + 24 + wag, cx + 70, cy + 22 + wag);
                g.DrawBezier(tailFill, cx + 58, cy + 40, cx + 74, cy + 36 + wag, cx + 78, cy + 24 + wag, cx + 70, cy + 22 + wag);
            }

            // Ears
            Point[] leftEar = { new(cx + 8, cy + 14), new(cx + 12, cy - 4), new(cx + 25, cy + 9) };
            Point[] rightEar = { new(cx + 43, cy + 9), new(cx + 56, cy - 4), new(cx + 60, cy + 14) };
            g.FillPolygon(bodyBrush, leftEar);
            g.DrawPolygon(outline, leftEar);
            g.FillPolygon(bodyBrush, rightEar);
            g.DrawPolygon(outline, rightEar);

            // Inner pink ears
            Point[] leftInner = { new(cx + 12, cy + 12), new(cx + 14, cy + 2), new(cx + 22, cy + 9) };
            Point[] rightInner = { new(cx + 46, cy + 9), new(cx + 54, cy + 2), new(cx + 56, cy + 12) };
            g.FillPolygon(earPink, leftInner);
            g.FillPolygon(earPink, rightInner);

            // Chubby head/body
            g.FillEllipse(bodyBrush, cx + 6, cy + 6, 56, 48);
            g.DrawEllipse(outline, cx + 6, cy + 6, 56, 48);

            // Slight face shift toward walking direction
            int faceShift = facingRight ? 3 : -3;

            // Eyes (happy ^ ^, blinking - -, or cute normal)
            if (happyTicks > 0)
            {
                g.DrawArc(outline, cx + 17 + faceShift, cy + 24, 9, 8, 190, 160);
                g.DrawArc(outline, cx + 41 + faceShift, cy + 24, 9, 8, 190, 160);
            }
            else if (isBlinking)
            {
                g.DrawLine(outline, cx + 18 + faceShift, cy + 28, cx + 25 + faceShift, cy + 28);
                g.DrawLine(outline, cx + 42 + faceShift, cy + 28, cx + 49 + faceShift, cy + 28);
            }
            else
            {
                g.FillEllipse(eyeBrush, cx + 19 + faceShift, cy + 24, 6, 7);
                g.FillEllipse(eyeBrush, cx + 43 + faceShift, cy + 24, 6, 7);
                g.FillEllipse(Brushes.White, cx + 21 + faceShift, cy + 25, 2, 2);
                g.FillEllipse(Brushes.White, cx + 45 + faceShift, cy + 25, 2, 2);
            }

            // Rosy cheeks
            g.FillEllipse(blush, cx + 12 + faceShift, cy + 32, 9, 5);
            g.FillEllipse(blush, cx + 47 + faceShift, cy + 32, 9, 5);

            // Tiny "w" mouth
            g.DrawArc(outline, cx + 29 + faceShift, cy + 30, 5, 5, 0, 180);
            g.DrawArc(outline, cx + 34 + faceShift, cy + 30, 5, 5, 0, 180);

            // Waddling paws
            int leftPawY = (state == BuddyState.Walking) ? (int)(Math.Sin(frame * 0.8) * 3) : 0;
            int rightPawY = (state == BuddyState.Walking) ? (int)(Math.Sin(frame * 0.8 + Math.PI) * 3) : 0;

            g.FillEllipse(earPink, cx + 17, cy + 48 + leftPawY, 13, 9);
            g.DrawEllipse(outline, cx + 17, cy + 48 + leftPawY, 13, 9);
            g.FillEllipse(earPink, cx + 38, cy + 48 + rightPawY, 13, 9);
            g.DrawEllipse(outline, cx + 38, cy + 48 + rightPawY, 13, 9);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animTimer?.Dispose();
                Region?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}