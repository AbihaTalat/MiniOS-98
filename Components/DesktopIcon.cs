using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class DesktopIcon : Control
    {
        private bool isSelected;
        private bool isHovered;
        private readonly string iconType;
        private readonly Action onOpen;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected != value)
                {
                    isSelected = value;
                    Invalidate();
                }
            }
        }

        public event EventHandler? IconSelected;

        public DesktopIcon(string title, string iconType, Action onOpen)
        {
            Text = title;
            this.iconType = iconType;
            this.onOpen = onOpen;

            Size = new Size(84, 78);
            Font = new Font("Tahoma", 8.5f);
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            BackColor = Color.Transparent;
        }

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

        protected override void OnMouseEnter(EventArgs e)
        {
            isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isHovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                IsSelected = true;
                IconSelected?.Invoke(this, EventArgs.Empty);
            }
            base.OnMouseDown(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            onOpen();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;

            // Hover / Selection tint
            if (isSelected)
            {
                using var selBrush = new SolidBrush(Color.FromArgb(120, 40, 100, 210));
                using var selPen = new Pen(Color.FromArgb(200, 255, 255, 255)) { DashStyle = DashStyle.Dot };
                g.FillRectangle(selBrush, 2, 2, Width - 4, Height - 4);
                g.DrawRectangle(selPen, 2, 2, Width - 5, Height - 5);
            }
            else if (isHovered)
            {
                using var hoverBrush = new SolidBrush(Color.FromArgb(65, 255, 255, 255));
                g.FillRectangle(hoverBrush, 2, 2, Width - 4, Height - 4);
            }

            // Draw 36x36 retro pixel icon centered at top
            int ix = (Width - 36) / 2;
            int iy = 6;
            DrawRetroIcon(g, iconType, ix, iy);

            // Label with classic desktop drop shadow
            Rectangle textRect = new Rectangle(2, 46, Width - 4, 30);
            Rectangle shadowRect = new Rectangle(3, 47, Width - 4, 30);

            TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
                                    TextFormatFlags.Top |
                                    TextFormatFlags.WordBreak;

            TextRenderer.DrawText(g, Text, Font, shadowRect, Color.FromArgb(180, 0, 0, 0), flags);
            TextRenderer.DrawText(g, Text, Font, textRect, Color.White, flags);
        }

        private void DrawRetroIcon(Graphics g, string type, int x, int y)
        {
            using var dark = new Pen(Color.FromArgb(45, 40, 55), 1);
            using var white = new SolidBrush(Color.White);

            switch (type)
            {
                case "PC":
                    g.FillRectangle(new SolidBrush(Color.FromArgb(220, 220, 228)), x + 3, y + 2, 30, 22);
                    g.DrawRectangle(dark, x + 3, y + 2, 30, 22);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(80, 175, 235)), x + 6, y + 5, 24, 15);
                    g.DrawRectangle(dark, x + 6, y + 5, 24, 15);
                    g.FillRectangle(white, x + 12, y + 9, 2, 2);
                    g.FillRectangle(white, x + 22, y + 9, 2, 2);
                    g.DrawLine(Pens.White, x + 14, y + 15, x + 22, y + 15);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(185, 185, 195)), x + 13, y + 24, 10, 4);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(215, 215, 222)), x + 6, y + 28, 24, 5);
                    g.DrawRectangle(dark, x + 6, y + 28, 24, 5);
                    break;

                case "TXT":
                    g.FillRectangle(white, x + 6, y + 3, 24, 30);
                    g.DrawRectangle(dark, x + 6, y + 3, 24, 30);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(130, 185, 245)), x + 6, y + 3, 24, 6);
                    g.DrawRectangle(dark, x + 6, y + 3, 24, 6);
                    for (int i = 0; i < 4; i++)
                        g.DrawLine(Pens.Gray, x + 10, y + 13 + i * 4, x + 26, y + 13 + i * 4);
                    break;

                case "BIN":
                    g.FillRectangle(new SolidBrush(Color.FromArgb(210, 220, 230)), x + 7, y + 5, 22, 4);
                    g.DrawRectangle(dark, x + 7, y + 5, 22, 4);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(230, 238, 245)), x + 9, y + 9, 18, 23);
                    g.DrawRectangle(dark, x + 9, y + 9, 18, 23);
                    g.DrawLine(Pens.Gray, x + 14, y + 12, x + 14, y + 29);
                    g.DrawLine(Pens.Gray, x + 18, y + 12, x + 18, y + 29);
                    g.DrawLine(Pens.Gray, x + 22, y + 12, x + 22, y + 29);
                    break;

                case "CALC":
                    g.FillRectangle(new SolidBrush(Color.FromArgb(215, 210, 230)), x + 6, y + 2, 24, 32);
                    g.DrawRectangle(dark, x + 6, y + 2, 24, 32);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(190, 235, 210)), x + 9, y + 5, 18, 7);
                    g.DrawRectangle(dark, x + 9, y + 5, 18, 7);
                    for (int r = 0; r < 3; r++)
                        for (int c = 0; c < 3; c++)
                        {
                            g.FillRectangle(white, x + 9 + c * 6, y + 15 + r * 6, 4, 4);
                            g.DrawRectangle(Pens.DimGray, x + 9 + c * 6, y + 15 + r * 6, 4, 4);
                        }
                    break;

                case "PAINT":
                    g.FillEllipse(new SolidBrush(Color.FromArgb(255, 235, 200)), x + 3, y + 5, 30, 26);
                    g.DrawEllipse(dark, x + 3, y + 5, 30, 26);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(255, 115, 155)), x + 8, y + 11, 6, 6);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(120, 195, 255)), x + 16, y + 9, 6, 6);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(145, 225, 155)), x + 23, y + 14, 6, 6);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(215, 170, 255)), x + 10, y + 20, 6, 6);
                    break;

                case "MUSIC":
                    // Retro Y2K CD + Music Note
                    g.FillEllipse(new SolidBrush(Color.FromArgb(220, 210, 255)), x + 4, y + 4, 28, 28);
                    g.DrawEllipse(dark, x + 4, y + 4, 28, 28);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(255, 195, 225)), x + 9, y + 9, 10, 10);
                    g.FillEllipse(white, x + 14, y + 14, 8, 8);
                    g.DrawEllipse(dark, x + 14, y + 14, 8, 8);
                    break;

                case "STAR":
                    // Soap Bubble icon for Screensaver
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillEllipse(new SolidBrush(Color.FromArgb(170, 185, 235, 255)), x + 4, y + 4, 26, 26);
                    g.DrawEllipse(new Pen(Color.White, 1.5f), x + 4, y + 4, 26, 26);
                    g.FillEllipse(white, x + 9, y + 8, 6, 4);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(180, 255, 195, 230)), x + 20, y + 20, 12, 12);
                    g.DrawEllipse(Pens.White, x + 20, y + 20, 12, 12);
                    g.SmoothingMode = SmoothingMode.None;
                    break;

                case "ARCADE":
                case "GAME":
                case "SNAKE":
                case "MINE":
                    g.FillRectangle(new SolidBrush(Color.FromArgb(255, 205, 228)), x + 3, y + 10, 30, 18);
                    g.DrawRectangle(dark, x + 3, y + 10, 30, 18);
                    g.FillRectangle(Brushes.DimGray, x + 8, y + 17, 8, 3);
                    g.FillRectangle(Brushes.DimGray, x + 10, y + 15, 4, 7);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(235, 85, 140)), x + 24, y + 14, 5, 5);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(135, 110, 220)), x + 20, y + 19, 5, 5);
                    break;

                case "INFO":
                    g.FillEllipse(new SolidBrush(Color.FromArgb(145, 195, 255)), x + 4, y + 4, 28, 28);
                    g.DrawEllipse(dark, x + 4, y + 4, 28, 28);
                    g.FillRectangle(white, x + 16, y + 10, 4, 4);
                    g.FillRectangle(white, x + 16, y + 16, 4, 11);
                    break;

                case "SETTINGS":
                    g.FillEllipse(new SolidBrush(Color.FromArgb(215, 205, 240)), x + 5, y + 5, 26, 26);
                    g.DrawEllipse(dark, x + 5, y + 5, 26, 26);
                    g.FillEllipse(white, x + 12, y + 12, 12, 12);
                    g.DrawEllipse(dark, x + 12, y + 12, 12, 12);
                    break;

                default:
                    RetroUI.DrawPixelHeart(g, x + 5, y + 6, pixelSize: 2);
                    break;
            }
        }
    }
}