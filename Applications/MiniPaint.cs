using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Applications
{
    public class MiniPaint : UserControl
    {
        private enum PaintTool
        {
            Pencil,
            Brush,
            Eraser,
            Fill,
            Line,
            Rectangle,
            Ellipse,
            HeartStamp
        }

        private PaintTool currentTool = PaintTool.Brush;
        private Color primaryColor = Color.Black;
        private Color secondaryColor = Color.White;
        private int brushSize = 4;

        private bool isDrawing;
        private Point startPoint;
        private Point lastPoint;
        private Point currentMouse;

        private Bitmap canvasBitmap;
        private readonly Stack<Bitmap> undoStack = new();

        private readonly PictureBox canvas;
        private readonly Panel primarySwatch;
        private readonly Panel secondarySwatch;
        private readonly Label statusLabel;
        private readonly Label coordsLabel;
        private readonly Dictionary<PaintTool, RetroButton> toolButtons = new();

        public MiniPaint()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.WindowGrey;

            canvasBitmap = new Bitmap(760, 500);
            using (Graphics g = Graphics.FromImage(canvasBitmap))
                g.Clear(Color.White);

            // 1. TOP MENU BAR
            MenuStrip menuStrip = new MenuStrip
            {
                BackColor = Theme.WindowGrey,
                Font = Theme.SmallFont,
                Renderer = new ToolStripSystemRenderer()
            };

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("New Canvas", null, (s, e) => ClearCanvas(askConfirm: true));
            fileMenu.DropDownItems.Add("Open Image...", null, (s, e) => OpenImage());
            fileMenu.DropDownItems.Add("Save as PNG...", null, (s, e) => SaveImage());

            ToolStripMenuItem editMenu = new ToolStripMenuItem("Edit");
            editMenu.DropDownItems.Add("Undo", null, (s, e) => Undo());
            editMenu.DropDownItems.Add("Clear Canvas", null, (s, e) => ClearCanvas(askConfirm: true));

            ToolStripMenuItem imageMenu = new ToolStripMenuItem("Image");
            imageMenu.DropDownItems.Add("Fill with Pastel Pink", null, (s, e) => FillBackground(Theme.PastelPinkBg));
            imageMenu.DropDownItems.Add("Fill with White", null, (s, e) => FillBackground(Color.White));

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About MiniPaint", null, (s, e) =>
                MessageBox.Show("MiniPaint 98 ♡\nLeft-click to draw, right-click a swatch for secondary color!", "About MiniPaint"));

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, imageMenu, helpMenu });

            // 2. STATUS BAR (BOTTOM)
            Panel statusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                BackColor = Theme.WindowGrey
            };
            statusBar.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, statusBar.ClientRectangle, raised: false);

            statusLabel = new Label
            {
                Text = "For Help, click Help Topics on the Help Menu.",
                Font = Theme.SmallFont,
                Location = new Point(6, 4),
                AutoSize = true
            };

            coordsLabel = new Label
            {
                Text = "0, 0 px",
                Font = Theme.SmallFont,
                Dock = DockStyle.Right,
                Width = 90,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0)
            };

            statusBar.Controls.Add(statusLabel);
            statusBar.Controls.Add(coordsLabel);

            // 3. COLOR PALETTE (ABOVE STATUS BAR)
            Panel paletteBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Theme.WindowGrey,
                Padding = new Padding(6, 6, 6, 6)
            };
            paletteBar.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Theme.BevelShadow), 0, 0, paletteBar.Width, 0);

            // Active color preview box
            Panel activeColorBox = new Panel
            {
                Location = new Point(8, 7),
                Size = new Size(32, 32),
                BackColor = Theme.BevelMidLight
            };
            activeColorBox.Paint += (s, e) =>
                RetroUI.DrawBevel(e.Graphics, activeColorBox.ClientRectangle, raised: false);

            secondarySwatch = new Panel
            {
                Location = new Point(12, 12),
                Size = new Size(15, 15),
                BackColor = secondaryColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            primarySwatch = new Panel
            {
                Location = new Point(5, 5),
                Size = new Size(15, 15),
                BackColor = primaryColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            activeColorBox.Controls.Add(primarySwatch);
            activeColorBox.Controls.Add(secondarySwatch);
            primarySwatch.BringToFront();
            paletteBar.Controls.Add(activeColorBox);

            Color[] colors =
            {
                // Row 1: Classic Win98
                Color.Black, Color.Gray, Color.Maroon, Color.Olive, Color.Green, Color.Teal, Color.Navy, Color.Purple,
                Color.FromArgb(255, 105, 180), Color.FromArgb(147, 112, 219), Color.FromArgb(100, 180, 255), Color.FromArgb(255, 165, 0),
                // Row 2: Bright & Cute Pastels
                Color.White, Color.LightGray, Color.Red, Color.Yellow, Color.Lime, Color.Cyan, Color.Blue, Color.Magenta,
                Theme.PastelPink, Theme.Lavender, Theme.Mint, Color.FromArgb(255, 240, 190)
            };

            for (int i = 0; i < colors.Length; i++)
            {
                Color c = colors[i];
                int row = i / 12;
                int col = i % 12;

                Panel swatch = new Panel
                {
                    Location = new Point(48 + col * 19, 7 + row * 17),
                    Size = new Size(16, 15),
                    BackColor = c,
                    Cursor = Cursors.Hand
                };
                swatch.Paint += (s, e) =>
                    RetroUI.DrawBevel(e.Graphics, swatch.ClientRectangle, raised: false);

                swatch.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        secondaryColor = c;
                        secondarySwatch.BackColor = c;
                    }
                    else
                    {
                        primaryColor = c;
                        primarySwatch.BackColor = c;
                    }
                };
                paletteBar.Controls.Add(swatch);
            }

            // 4. LEFT TOOLBOX (2-COLUMN CLASSIC PAINT)
            Panel toolbox = new Panel
            {
                Dock = DockStyle.Left,
                Width = 66,
                BackColor = Theme.WindowGrey,
                Padding = new Padding(4)
            };
            toolbox.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Theme.BevelShadow), toolbox.Width - 1, 0, toolbox.Width - 1, toolbox.Height);

            (PaintTool tool, string symbol, string tip)[] tools =
            {
                (PaintTool.Pencil, "✏", "Pencil"),
                (PaintTool.Brush, "🖌", "Brush"),
                (PaintTool.Eraser, "⌫", "Eraser"),
                (PaintTool.Fill, "🪣", "Fill Bucket"),
                (PaintTool.Line, "╱", "Line"),
                (PaintTool.Rectangle, "▭", "Rectangle"),
                (PaintTool.Ellipse, "◯", "Ellipse"),
                (PaintTool.HeartStamp, "♡", "Cute Heart Stamp")
            };

            ToolTip toolTip = new ToolTip();
            for (int i = 0; i < tools.Length; i++)
            {
                var (tool, symbol, tip) = tools[i];
                int row = i / 2;
                int col = i % 2;

                RetroButton btn = new RetroButton(pastel: tool == PaintTool.HeartStamp)
                {
                    Text = symbol,
                    Location = new Point(5 + col * 28, 6 + row * 28),
                    Size = new Size(26, 26),
                    Font = new Font("Segoe UI Symbol", 9.5f)
                };
                toolTip.SetToolTip(btn, tip);
                btn.Click += (s, e) => SelectTool(tool, tip);
                toolButtons[tool] = btn;
                toolbox.Controls.Add(btn);
            }

            Label sizeLbl = new Label
            {
                Text = "Size:",
                Font = Theme.SmallFont,
                Location = new Point(6, 128),
                AutoSize = true
            };

            NumericUpDown sizePicker = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 32,
                Value = 4,
                Location = new Point(6, 146),
                Size = new Size(52, 22),
                Font = Theme.SmallFont
            };
            sizePicker.ValueChanged += (s, e) => brushSize = (int)sizePicker.Value;

            RetroButton undoBtn = new RetroButton
            {
                Text = "Undo",
                Location = new Point(6, 178),
                Size = new Size(52, 24),
                Font = Theme.SmallFont
            };
            undoBtn.Click += (s, e) => Undo();

            toolbox.Controls.Add(sizeLbl);
            toolbox.Controls.Add(sizePicker);
            toolbox.Controls.Add(undoBtn);

            // 5. SCROLLABLE CANVAS WORKSPACE
            Panel workspace = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(145, 145, 150),
                Padding = new Padding(8)
            };

            canvas = new PictureBox
            {
                Location = new Point(8, 8),
                Size = canvasBitmap.Size,
                Image = canvasBitmap,
                BackColor = Color.White,
                Cursor = Cursors.Cross
            };

            canvas.MouseDown += Canvas_MouseDown;
            canvas.MouseMove += Canvas_MouseMove;
            canvas.MouseUp += Canvas_MouseUp;
            canvas.Paint += Canvas_PaintPreview;

            workspace.Controls.Add(canvas);

            // Assemble dock order
            Controls.Add(workspace);
            Controls.Add(toolbox);
            Controls.Add(paletteBar);
            Controls.Add(statusBar);
            Controls.Add(menuStrip);

            SelectTool(PaintTool.Brush, "Brush");
        }

        private void SelectTool(PaintTool tool, string name)
        {
            currentTool = tool;
            statusLabel.Text = $"Tool: {name}";

            foreach (var kv in toolButtons)
            {
                kv.Value.BackColor = kv.Key == tool
                    ? Theme.PastelPink
                    : (kv.Key == PaintTool.HeartStamp ? Theme.PastelPinkBg : Theme.WindowGrey);
                kv.Value.Invalidate();
            }
        }

        private void PushUndo()
        {
            if (undoStack.Count >= 12)
            {
                var items = undoStack.ToArray();
                undoStack.Clear();
                for (int i = items.Length - 2; i >= 0; i--)
                    undoStack.Push(items[i]);
                items[^1].Dispose();
            }
            undoStack.Push((Bitmap)canvasBitmap.Clone());
        }

        private void Undo()
        {
            if (undoStack.Count == 0) return;
            canvasBitmap.Dispose();
            canvasBitmap = undoStack.Pop();
            canvas.Image = canvasBitmap;
            canvas.Invalidate();
        }

        private void Canvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;

            Color activeColor = e.Button == MouseButtons.Right ? secondaryColor : primaryColor;
            PushUndo();

            if (currentTool == PaintTool.Fill)
            {
                FloodFill(e.Location, activeColor);
                canvas.Invalidate();
                return;
            }

            if (currentTool == PaintTool.HeartStamp)
            {
                using Graphics g = Graphics.FromImage(canvasBitmap);
                RetroUI.DrawPixelHeart(g, e.X - 18, e.Y - 15, pixelSize: 3, fillColor: activeColor == Color.Black ? Theme.PastelPink : activeColor);
                canvas.Invalidate();
                return;
            }

            isDrawing = true;
            startPoint = e.Location;
            lastPoint = e.Location;
            currentMouse = e.Location;

            if (currentTool is PaintTool.Pencil or PaintTool.Brush or PaintTool.Eraser)
            {
                Color drawColor = currentTool == PaintTool.Eraser ? Color.White : activeColor;
                int size = currentTool == PaintTool.Pencil ? 1 : (currentTool == PaintTool.Eraser ? brushSize + 4 : brushSize);

                using Graphics g = Graphics.FromImage(canvasBitmap);
                using SolidBrush b = new SolidBrush(drawColor);
                g.FillEllipse(b, e.X - size / 2f, e.Y - size / 2f, size, size);
                canvas.Invalidate();
            }
        }

        private void Canvas_MouseMove(object? sender, MouseEventArgs e)
        {
            coordsLabel.Text = $"{e.X}, {e.Y} px";
            if (!isDrawing) return;

            currentMouse = e.Location;

            if (currentTool is PaintTool.Pencil or PaintTool.Brush or PaintTool.Eraser)
            {
                Color activeColor = e.Button == MouseButtons.Right ? secondaryColor : primaryColor;
                Color drawColor = currentTool == PaintTool.Eraser ? Color.White : activeColor;
                int size = currentTool == PaintTool.Pencil ? 1 : (currentTool == PaintTool.Eraser ? brushSize + 4 : brushSize);

                using Graphics g = Graphics.FromImage(canvasBitmap);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using Pen p = new Pen(drawColor, size) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(p, lastPoint, e.Location);
                lastPoint = e.Location;
            }

            canvas.Invalidate();
        }

        private void Canvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;

            if (currentTool is PaintTool.Line or PaintTool.Rectangle or PaintTool.Ellipse)
            {
                Color activeColor = e.Button == MouseButtons.Right ? secondaryColor : primaryColor;
                using Graphics g = Graphics.FromImage(canvasBitmap);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(g, activeColor, startPoint, e.Location);
                canvas.Invalidate();
            }
        }

        private void Canvas_PaintPreview(object? sender, PaintEventArgs e)
        {
            if (!isDrawing) return;
            if (currentTool is PaintTool.Line or PaintTool.Rectangle or PaintTool.Ellipse)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(e.Graphics, primaryColor, startPoint, currentMouse);
            }
        }

        private void DrawShape(Graphics g, Color color, Point p1, Point p2)
        {
            using Pen pen = new Pen(color, brushSize);
            Rectangle rect = new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p2.X - p1.X),
                Math.Abs(p2.Y - p1.Y));

            switch (currentTool)
            {
                case PaintTool.Line:
                    g.DrawLine(pen, p1, p2);
                    break;
                case PaintTool.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case PaintTool.Ellipse:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }

        private void FloodFill(Point pt, Color replacementColor)
        {
            if (pt.X < 0 || pt.X >= canvasBitmap.Width || pt.Y < 0 || pt.Y >= canvasBitmap.Height)
                return;

            Color targetColor = canvasBitmap.GetPixel(pt.X, pt.Y);
            if (targetColor.ToArgb() == replacementColor.ToArgb())
                return;

            Queue<Point> pixels = new Queue<Point>();
            pixels.Enqueue(pt);

            while (pixels.Count > 0)
            {
                Point p = pixels.Dequeue();
                if (p.X < 0 || p.X >= canvasBitmap.Width || p.Y < 0 || p.Y >= canvasBitmap.Height)
                    continue;

                if (canvasBitmap.GetPixel(p.X, p.Y).ToArgb() != targetColor.ToArgb())
                    continue;

                canvasBitmap.SetPixel(p.X, p.Y, replacementColor);
                pixels.Enqueue(new Point(p.X + 1, p.Y));
                pixels.Enqueue(new Point(p.X - 1, p.Y));
                pixels.Enqueue(new Point(p.X, p.Y + 1));
                pixels.Enqueue(new Point(p.X, p.Y - 1));
            }
        }

        private void ClearCanvas(bool askConfirm)
        {
            if (askConfirm && MessageBox.Show("Clear the entire canvas?", "MiniPaint",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            FillBackground(Color.White);
        }

        private void FillBackground(Color color)
        {
            PushUndo();
            using Graphics g = Graphics.FromImage(canvasBitmap);
            g.Clear(color);
            canvas.Invalidate();
        }

        private void OpenImage()
        {
            using OpenFileDialog d = new OpenFileDialog
            {
                Title = "Open Image in MiniPaint",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*"
            };

            if (d.ShowDialog() != DialogResult.OK) return;

            try
            {
                PushUndo();
                byte[] bytes = File.ReadAllBytes(d.FileName);
                using var ms = new MemoryStream(bytes);
                using var loaded = Image.FromStream(ms);

                using Graphics g = Graphics.FromImage(canvasBitmap);
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                float scale = Math.Min((float)canvasBitmap.Width / loaded.Width, (float)canvasBitmap.Height / loaded.Height);
                int drawW = (int)(loaded.Width * Math.Min(1f, scale));
                int drawH = (int)(loaded.Height * Math.Min(1f, scale));
                g.DrawImage(loaded, 0, 0, drawW, drawH);

                canvas.Invalidate();
                statusLabel.Text = $"Opened: {Path.GetFileName(d.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open image: " + ex.Message, "MiniPaint");
            }
        }

        private void SaveImage()
        {
            using SaveFileDialog d = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                DefaultExt = "png",
                AddExtension = true,
                FileName = "MyDrawing.png"
            };

            if (d.ShowDialog() == DialogResult.OK)
            {
                canvasBitmap.Save(d.FileName, ImageFormat.Png);
                MessageBox.Show("Your drawing was saved!", "MiniPaint");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                canvas.Image = null;
                canvasBitmap?.Dispose();
                while (undoStack.Count > 0)
                    undoStack.Pop().Dispose();
            }
            base.Dispose(disposing);
        }
    }
}