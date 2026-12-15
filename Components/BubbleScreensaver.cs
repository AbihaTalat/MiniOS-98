using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniOS.Components
{
    public class BubbleScreensaver : Form
    {
        private class Bubble
        {
            public float X, Y, Vx, Vy, Radius;
            public Color RimColor;
            public Color GlowColor;
        }

        private readonly List<Bubble> bubbles = new();
        private readonly System.Windows.Forms.Timer animTimer;
        private readonly Random rng = new();
        private Point initialMousePos;
        private bool mouseInitialized;

        public BubbleScreensaver(Rectangle bounds)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = bounds;
            TopMost = true;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.FromArgb(14, 18, 40);

            SpawnBubbles(bounds.Width, bounds.Height);

            animTimer = new System.Windows.Forms.Timer { Interval = 25 };
            animTimer.Tick += OnTick;
            animTimer.Start();
        }

        private void SpawnBubbles(int w, int h)
        {
            (Color rim, Color glow)[] palette =
            {
                (Color.FromArgb(210, 255, 165, 225), Color.FromArgb(65, 255, 140, 210)), // Pink
                (Color.FromArgb(210, 140, 225, 255), Color.FromArgb(65, 110, 210, 255)), // Cyan
                (Color.FromArgb(210, 195, 165, 255), Color.FromArgb(65, 175, 145, 255)), // Lavender
                (Color.FromArgb(210, 155, 255, 220), Color.FromArgb(65, 120, 245, 200)), // Mint
                (Color.FromArgb(210, 255, 230, 155), Color.FromArgb(65, 255, 215, 120))  // Gold
            };

            for (int i = 0; i < 20; i++)
            {
                float r = rng.Next(26, 62);
                float speed = 1.5f + (float)rng.NextDouble() * 2.5f;
                double angle = rng.NextDouble() * Math.PI * 2;
                var pair = palette[i % palette.Length];

                bubbles.Add(new Bubble
                {
                    X = rng.Next((int)r, Math.Max((int)r + 1, w - (int)r)),
                    Y = rng.Next((int)r, Math.Max((int)r + 1, h - (int)r)),
                    Vx = (float)Math.Cos(angle) * speed,
                    Vy = (float)Math.Sin(angle) * speed,
                    Radius = r,
                    RimColor = pair.rim,
                    GlowColor = pair.glow
                });
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            foreach (var b in bubbles)
            {
                b.X += b.Vx;
                b.Y += b.Vy;

                if (b.X - b.Radius < 0) { b.X = b.Radius; b.Vx = Math.Abs(b.Vx); }
                else if (b.X + b.Radius > w) { b.X = w - b.Radius; b.Vx = -Math.Abs(b.Vx); }

                if (b.Y - b.Radius < 0) { b.Y = b.Radius; b.Vy = Math.Abs(b.Vy); }
                else if (b.Y + b.Radius > h) { b.Y = h - b.Radius; b.Vy = -Math.Abs(b.Vy); }
            }

            // Elastic bubble collisions
            for (int i = 0; i < bubbles.Count; i++)
            {
                for (int j = i + 1; j < bubbles.Count; j++)
                {
                    var a = bubbles[i];
                    var b = bubbles[j];
                    float dx = b.X - a.X;
                    float dy = b.Y - a.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    float minDist = a.Radius + b.Radius;

                    if (dist > 0.1f && dist < minDist)
                    {
                        float nx = dx / dist;
                        float ny = dy / dist;
                        float overlap = (minDist - dist) * 0.5f;

                        a.X -= nx * overlap;
                        a.Y -= ny * overlap;
                        b.X += nx * overlap;
                        b.Y += ny * overlap;

                        (a.Vx, b.Vx) = (b.Vx, a.Vx);
                        (a.Vy, b.Vy) = (b.Vy, a.Vy);
                    }
                }
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Clean dark Y2K twilight gradient so every soap bubble pops
            using (var bg = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(12, 16, 42),
                Color.FromArgb(34, 24, 68),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

            foreach (var b in bubbles)
                DrawSoapBubble(g, b);

            using var hintFont = new Font("Tahoma", 9f);
            using var hintBrush = new SolidBrush(Color.FromArgb(155, Color.White));
            string hint = "MiniOS Bubble Screensaver  •  Move mouse or press any key to wake";
            SizeF sz = g.MeasureString(hint, hintFont);
            g.DrawString(hint, hintFont, hintBrush, (Width - sz.Width) / 2f, Height - 32);
        }

        private static void DrawSoapBubble(Graphics g, Bubble b)
        {
            float d = b.Radius * 2;
            RectangleF rect = new RectangleF(b.X - b.Radius, b.Y - b.Radius, d, d);

            // Translucent hollow glass body (clear center, glowing edge)
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using var pgb = new PathGradientBrush(path)
                {
                    CenterColor = Color.FromArgb(8, Color.White),
                    SurroundColors = new[] { b.GlowColor }
                };
                g.FillPath(pgb, path);
            }

            // Crisp iridescent outer rim
            using (var rim = new Pen(b.RimColor, 2.0f))
                g.DrawEllipse(rim, rect);

            // Secondary inner rainbow sheen arc (bottom-right)
            using (var innerArc = new Pen(Color.FromArgb(145, 255, 210, 245), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawArc(innerArc, rect.X + 6, rect.Y + 6, rect.Width - 12, rect.Height - 12, 20, 70);

            // Sharp top-left curved soap-bubble specular highlight
            using (var shine = new SolidBrush(Color.FromArgb(225, Color.White)))
            {
                g.FillEllipse(shine, b.X - b.Radius * 0.54f, b.Y - b.Radius * 0.60f, b.Radius * 0.44f, b.Radius * 0.24f);
                g.FillEllipse(shine, b.X - b.Radius * 0.16f, b.Y - b.Radius * 0.30f, b.Radius * 0.14f, b.Radius * 0.14f);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!mouseInitialized)
            {
                initialMousePos = Cursor.Position;
                mouseInitialized = true;
                return;
            }

            if (Math.Abs(Cursor.Position.X - initialMousePos.X) > 10 ||
                Math.Abs(Cursor.Position.Y - initialMousePos.Y) > 10)
            {
                Close();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e) => Close();
        protected override void OnKeyDown(KeyEventArgs e) => Close();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animTimer?.Stop();
                animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}