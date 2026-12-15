using System;
using System.Drawing;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class CuteDialog : Panel
    {
        private readonly Panel titleBar;
        private readonly Random rng = new Random();
        private Point dragStartScreen;
        private Point dragStartPos;
        private bool dragging;

        public CuteDialog(
            string title = "error",
            string message = "you are a cutie",
            string btn1 = "ok",
            string btn2 = "sure",
            string btn3 = "i'm not cute",
            bool runawayThirdButton = true)
        {
            Size = new Size(340, 155);
            BackColor = Theme.PastelPinkBg;
            DoubleBuffered = true;

            titleBar = new Panel
            {
                Location = new Point(4, 4),
                Size = new Size(Width - 8, 24),
                BackColor = Theme.PinkTitle
            };

            Label titleLabel = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(7, 4),
                BackColor = Color.Transparent
            };

            RetroButton closeBtn = new RetroButton(pastel: true)
            {
                Text = "×",
                Size = new Size(19, 18),
                Location = new Point(titleBar.Width - 22, 3),
                Font = new Font("Tahoma", 8, FontStyle.Bold)
            };
            closeBtn.Click += (s, e) => Dispose();

            titleBar.Controls.Add(titleLabel);
            titleBar.Controls.Add(closeBtn);

            // Dragging
            titleBar.MouseDown += StartDrag;
            titleLabel.MouseDown += StartDrag;
            titleBar.MouseMove += DoDrag;
            titleLabel.MouseMove += DoDrag;
            titleBar.MouseUp += StopDrag;
            titleLabel.MouseUp += StopDrag;

            Label msgLabel = new Label
            {
                Text = message,
                Font = new Font("Tahoma", 9.5f),
                ForeColor = Color.FromArgb(75, 45, 60),
                Location = new Point(82, 54),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            RetroButton b1 = new RetroButton(pastel: true)
            {
                Text = btn1,
                Size = new Size(76, 26),
                Location = new Point(30, 108)
            };
            b1.Click += (s, e) => Dispose();

            RetroButton b2 = new RetroButton(pastel: true)
            {
                Text = btn2,
                Size = new Size(76, 26),
                Location = new Point(116, 108)
            };
            b2.Click += (s, e) => Dispose();

            RetroButton b3 = new RetroButton(pastel: true)
            {
                Text = btn3,
                Size = new Size(108, 26),
                Location = new Point(202, 108)
            };

            if (runawayThirdButton)
            {
                b3.MouseEnter += (s, e) =>
                {
                    int newX = rng.Next(12, Width - b3.Width - 12);
                    int newY = rng.Next(36, Height - b3.Height - 10);
                    b3.Location = new Point(newX, newY);
                };
            }
            b3.Click += (s, e) =>
            {
                msgLabel.Text = "too bad, you still are ♡";
            };

            Controls.Add(titleBar);
            Controls.Add(msgLabel);
            Controls.Add(b1);
            Controls.Add(b2);
            Controls.Add(b3);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RetroUI.DrawBevel(e.Graphics, ClientRectangle, raised: true, pastel: true);
            RetroUI.DrawPixelHeart(e.Graphics, 22, 46, pixelSize: 3);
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
    }
}