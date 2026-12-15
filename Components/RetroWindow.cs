using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class RetroWindow : UserControl
    {
        private const int BorderThickness = 4;
        private const int ResizeGrip = 7;

        private readonly Panel titleBar;
        private readonly Label titleLabel;
        private readonly RetroButton minimizeButton;
        private readonly RetroButton maximizeButton;
        private readonly RetroButton closeButton;

        private Point dragStartScreen;
        private Point dragStartWindow;
        private Rectangle previousBounds;

        private bool dragging;
        private bool isMaximized;
        private bool isActive = true;
        private readonly bool isPastel;

        // Resizing state
        private bool resizing;
        private int resizeDir; // 1=Right, 2=Bottom, 3=BottomRight
        private Size resizeStartSize;

        public Panel ContentPanel { get; private set; }
        public bool IsMinimized { get; private set; }
        public bool IsMaximized => isMaximized;

        public event EventHandler? WindowActivated;
        public event EventHandler? WindowStateChanged;
        public event EventHandler? WindowClosed;

        public RetroWindow(string title, bool pastel = false)
        {
            isPastel = pastel;
            Size = new Size(500, 350);
            MinimumSize = new Size(260, 180);
            BackColor = pastel ? Theme.PastelPinkBg : Theme.WindowGrey;
            Padding = new Padding(BorderThickness);
            DoubleBuffered = true;

            // Title bar
            titleBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28
            };
            titleBar.Paint += TitleBar_Paint;

            titleLabel = new Label
            {
                Text = title,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = Theme.TitleFont,
                AutoSize = true,
                Location = new Point(8, 6)
            };

            minimizeButton = CreateTitleButton("_");
            maximizeButton = CreateTitleButton("□");
            closeButton = CreateTitleButton("×");

            minimizeButton.Click += (s, e) => MinimizeWindow();
            maximizeButton.Click += (s, e) => ToggleMaximize();
            closeButton.Click += (s, e) => CloseWindow();

            titleBar.Controls.Add(titleLabel);
            titleBar.Controls.Add(minimizeButton);
            titleBar.Controls.Add(maximizeButton);
            titleBar.Controls.Add(closeButton);

            titleBar.Resize += (s, e) => PositionTitleButtons();
            PositionTitleButtons();

            // Content panel with sunken retro frame
            Panel contentFrame = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(2),
                BackColor = BackColor
            };
            contentFrame.Paint += (s, e) =>
            {
                RetroUI.DrawBevel(e.Graphics, contentFrame.ClientRectangle, raised: false, pastel: isPastel);
            };

            ContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            contentFrame.Controls.Add(ContentPanel);

            Controls.Add(contentFrame);
            Controls.Add(titleBar);

            // Dragging & double-click maximize
            titleBar.MouseDown += StartDragging;
            titleLabel.MouseDown += StartDragging;
            titleBar.MouseMove += DragWindow;
            titleLabel.MouseMove += DragWindow;
            titleBar.MouseUp += StopDragging;
            titleLabel.MouseUp += StopDragging;
            titleBar.DoubleClick += (s, e) => ToggleMaximize();
            titleLabel.DoubleClick += (s, e) => ToggleMaximize();

            RegisterActivationHandlers(this);
        }

        private RetroButton CreateTitleButton(string text)
        {
            return new RetroButton(isPastel)
            {
                Text = text,
                Size = new Size(21, 19),
                Font = new Font("Tahoma", 8, FontStyle.Bold),
                TabStop = false
            };
        }

        private void PositionTitleButtons()
        {
            int y = (titleBar.Height - 19) / 2;
            closeButton.Location = new Point(titleBar.Width - 25, y);
            maximizeButton.Location = new Point(titleBar.Width - 48, y);
            minimizeButton.Location = new Point(titleBar.Width - 71, y);
        }

        private void TitleBar_Paint(object? sender, PaintEventArgs e)
        {
            Rectangle rect = titleBar.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Color startColor;
            Color endColor;

            if (!isActive)
            {
                startColor = Theme.InactiveTitleStart;
                endColor = Theme.InactiveTitleEnd;
            }
            else if (isPastel)
            {
                startColor = Theme.PinkTitle;
                endColor = Theme.PinkTitleEnd;
            }
            else
            {
                startColor = Theme.DarkBlue;
                endColor = Theme.WindowsBlue;
            }

            using var brush = new LinearGradientBrush(rect, startColor, endColor, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(brush, rect);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RetroUI.DrawBevel(e.Graphics, ClientRectangle, raised: true, pastel: isPastel);
        }

        public void SetActiveState(bool active)
        {
            isActive = active;
            titleBar.Invalidate();
        }

        public void RefreshTheme()
        {
            titleBar.Invalidate();
            Invalidate();
        }

        // Edge & corner resizing
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (isMaximized)
            {
                Cursor = Cursors.Default;
                return;
            }

            if (resizing)
            {
                Point cur = Cursor.Position;
                int dx = cur.X - dragStartScreen.X;
                int dy = cur.Y - dragStartScreen.Y;

                int newW = resizeStartSize.Width;
                int newH = resizeStartSize.Height;

                if (resizeDir == 1 || resizeDir == 3)
                    newW = Math.Max(MinimumSize.Width, resizeStartSize.Width + dx);
                if (resizeDir == 2 || resizeDir == 3)
                    newH = Math.Max(MinimumSize.Height, resizeStartSize.Height + dy);

                Size = new Size(newW, newH);
                return;
            }

            bool onRight = e.X >= Width - ResizeGrip;
            bool onBottom = e.Y >= Height - ResizeGrip;

            if (onRight && onBottom) Cursor = Cursors.SizeNWSE;
            else if (onRight) Cursor = Cursors.SizeWE;
            else if (onBottom) Cursor = Cursors.SizeNS;
            else Cursor = Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left && !isMaximized)
            {
                bool onRight = e.X >= Width - ResizeGrip;
                bool onBottom = e.Y >= Height - ResizeGrip;

                if (onRight || onBottom)
                {
                    resizing = true;
                    resizeDir = (onRight && onBottom) ? 3 : (onRight ? 1 : 2);
                    dragStartScreen = Cursor.Position;
                    resizeStartSize = Size;
                    Capture = true;
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (resizing)
            {
                resizing = false;
                Capture = false;
            }
        }

        private void RegisterActivationHandlers(Control control)
        {
            control.MouseDown += (s, e) => ActivateWindow();

            foreach (Control child in control.Controls)
                RegisterActivationHandlers(child);

            control.ControlAdded += (s, e) =>
            {
                if (e.Control != null)
                    RegisterActivationHandlers(e.Control);
            };
        }

        public void ActivateWindow()
        {
            if (IsMinimized) return;
            BringToFront();
            SetActiveState(true);
            WindowActivated?.Invoke(this, EventArgs.Empty);
        }

        public void MinimizeWindow()
        {
            if (IsMinimized) return;
            IsMinimized = true;
            Visible = false;
            WindowStateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RestoreWindow()
        {
            IsMinimized = false;
            Visible = true;
            BringToFront();
            WindowStateChanged?.Invoke(this, EventArgs.Empty);
            ActivateWindow();
        }

        public void ToggleMaximize()
        {
            if (Parent == null) return;

            if (!isMaximized)
            {
                previousBounds = Bounds;
                int availableHeight = Parent.ClientSize.Height;

                Control? taskbar = Parent.Controls["MiniOSTaskbar"];
                if (taskbar != null)
                    availableHeight -= taskbar.Height;

                Bounds = new Rectangle(0, 0, Parent.ClientSize.Width, availableHeight);
                isMaximized = true;
                maximizeButton.Text = "❐";
            }
            else
            {
                Bounds = previousBounds;
                isMaximized = false;
                maximizeButton.Text = "□";
            }

            ActivateWindow();
        }

        private void CloseWindow()
        {
            WindowClosed?.Invoke(this, EventArgs.Empty);
            Dispose();
        }

        private void StartDragging(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || isMaximized) return;

            dragging = true;
            dragStartScreen = Cursor.Position;
            dragStartWindow = Location;

            if (sender is Control source)
                source.Capture = true;
        }

        private void DragWindow(object? sender, MouseEventArgs e)
        {
            if (!dragging || Parent == null) return;

            Point currentScreen = Cursor.Position;
            int dx = currentScreen.X - dragStartScreen.X;
            int dy = currentScreen.Y - dragStartScreen.Y;

            Location = new Point(dragStartWindow.X + dx, Math.Max(0, dragStartWindow.Y + dy));
        }

        private void StopDragging(object? sender, MouseEventArgs e)
        {
            dragging = false;
            if (sender is Control source)
                source.Capture = false;
        }
    }
}