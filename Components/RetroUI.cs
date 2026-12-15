using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public static class RetroUI
    {
        /// <summary>
        /// Draws a classic Windows 98 3D raised or sunken border.
        /// </summary>
        public static void DrawBevel(Graphics g, Rectangle rect, bool raised = true, bool pastel = false)
        {
            Color outerTopLeft = raised
                ? (pastel ? Color.White : Theme.BevelLight)
                : (pastel ? Color.FromArgb(185, 140, 160) : Theme.BevelShadow);

            Color innerTopLeft = raised
                ? (pastel ? Color.FromArgb(255, 240, 246) : Theme.BevelMidLight)
                : (pastel ? Color.FromArgb(130, 90, 110) : Theme.BevelDark);

            Color outerBottomRight = raised
                ? (pastel ? Color.FromArgb(145, 100, 120) : Theme.BevelDark)
                : (pastel ? Color.White : Theme.BevelLight);

            Color innerBottomRight = raised
                ? (pastel ? Color.FromArgb(205, 160, 180) : Theme.BevelShadow)
                : (pastel ? Color.FromArgb(255, 240, 246) : Theme.BevelMidLight);

            int l = rect.Left;
            int t = rect.Top;
            int r = rect.Right - 1;
            int b = rect.Bottom - 1;

            using var pOuterTL = new Pen(outerTopLeft);
            using var pInnerTL = new Pen(innerTopLeft);
            using var pOuterBR = new Pen(outerBottomRight);
            using var pInnerBR = new Pen(innerBottomRight);

            // Outer
            g.DrawLine(pOuterTL, l, t, r, t);
            g.DrawLine(pOuterTL, l, t, l, b);
            g.DrawLine(pOuterBR, l, b, r, b);
            g.DrawLine(pOuterBR, r, t, r, b);

            // Inner
            g.DrawLine(pInnerTL, l + 1, t + 1, r - 1, t + 1);
            g.DrawLine(pInnerTL, l + 1, t + 1, l + 1, b - 1);
            g.DrawLine(pInnerBR, l + 1, b - 1, r - 1, b - 1);
            g.DrawLine(pInnerBR, r - 1, t + 1, r - 1, b - 1);
        }

        /// <summary>
        /// Draws a cute pixel-art heart (like the pastel error dialog).
        /// </summary>
        public static void DrawPixelHeart(Graphics g, int x, int y, int pixelSize = 3, Color? fillColor = null)
        {
            string[] map =
            {
                "  XXX   XXX  ",
                " X...X X...X ",
                "X.....X.....X",
                "X...........X",
                "X...........X",
                " X.........X ",
                "  X.......X  ",
                "   X.....X   ",
                "    X...X    ",
                "     X.X     ",
                "      X      "
            };

            Color fill = fillColor ?? Color.FromArgb(255, 200, 222);
            using var borderBrush = new SolidBrush(Color.FromArgb(110, 65, 85));
            using var fillBrush = new SolidBrush(fill);

            for (int row = 0; row < map.Length; row++)
            {
                for (int col = 0; col < map[row].Length; col++)
                {
                    char ch = map[row][col];
                    if (ch == 'X')
                        g.FillRectangle(borderBrush, x + col * pixelSize, y + row * pixelSize, pixelSize, pixelSize);
                    else if (ch == '.')
                        g.FillRectangle(fillBrush, x + col * pixelSize, y + row * pixelSize, pixelSize, pixelSize);
                }
            }
        }
    }

    /// <summary>
    /// Classic Win98 3D beveled button with pressed state and optional pastel tint.
    /// </summary>
    public class RetroButton : Button
    {
        private bool isPressed;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PastelStyle { get; set; }

        public RetroButton(bool pastel = false)
        {
            PastelStyle = pastel;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = pastel ? Theme.PastelPink : Theme.WindowGrey;
            ForeColor = Color.FromArgb(45, 35, 45);
            Font = Theme.MainFont;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                isPressed = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            using var bg = new SolidBrush(BackColor);
            g.FillRectangle(bg, ClientRectangle);

            RetroUI.DrawBevel(g, ClientRectangle, raised: !isPressed, pastel: PastelStyle);

            Rectangle textRect = ClientRectangle;
            if (isPressed)
                textRect.Offset(1, 1);

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                Enabled ? ForeColor : Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            );
        }
    }
}