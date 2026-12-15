using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class VolumeWidget : Panel
    {
        private int volume = 75;
        private bool muted = false;
        private bool draggingSlider;
        private bool draggingWindow;
        private Point dragStartScreen;
        private Point dragStartPos;

        private readonly Panel sliderTrack;
        private readonly Label valueLabel;

        public VolumeWidget()
        {
            Size = new Size(255, 76);
            BackColor = Theme.WindowGrey;
            DoubleBuffered = true;

            Label title = new Label
            {
                Text = "Volume",
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 35, 50),
                AutoSize = true,
                Location = new Point(100, 8),
                BackColor = Color.Transparent
            };

            RetroButton closeBtn = new RetroButton(pastel: true)
            {
                Text = "×",
                Size = new Size(18, 18),
                Location = new Point(Width - 24, 6),
                Font = new Font("Tahoma", 7.5f, FontStyle.Bold)
            };
            closeBtn.Click += (s, e) => Visible = false;

            Label muteIcon = new Label
            {
                Text = "🔈",
                Font = new Font("Segoe UI Emoji", 11),
                Location = new Point(14, 34),
                AutoSize = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            muteIcon.Click += (s, e) =>
            {
                muted = !muted;
                muteIcon.Text = muted ? "🔇" : "🔈";
                UpdateValueLabel();
                sliderTrack.Invalidate();
            };

            sliderTrack = new Panel
            {
                Location = new Point(48, 36),
                Size = new Size(148, 20),
                BackColor = Theme.WindowGrey,
                Cursor = Cursors.Hand
            };
            sliderTrack.Paint += SliderTrack_Paint;
            sliderTrack.MouseDown += (s, e) =>
            {
                draggingSlider = true;
                UpdateVolumeFromX(e.X);
            };
            sliderTrack.MouseMove += (s, e) =>
            {
                if (draggingSlider) UpdateVolumeFromX(e.X);
            };
            sliderTrack.MouseUp += (s, e) =>
            {
                draggingSlider = false;
                if (!muted && volume > 0)
                    SystemSounds.Asterisk.Play();
            };

            Label loudIcon = new Label
            {
                Text = "🔊",
                Font = new Font("Segoe UI Emoji", 11),
                Location = new Point(202, 34),
                AutoSize = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            loudIcon.Click += (s, e) =>
            {
                muted = false;
                muteIcon.Text = "🔈";
                volume = 100;
                UpdateValueLabel();
                sliderTrack.Invalidate();
                SystemSounds.Exclamation.Play();
            };

            valueLabel = new Label
            {
                Text = "75%",
                Font = Theme.SmallFont,
                ForeColor = Color.DimGray,
                Location = new Point(112, 56),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Dragging the widget
            MouseDown += StartDrag;
            title.MouseDown += StartDrag;
            MouseMove += DoDrag;
            title.MouseMove += DoDrag;
            MouseUp += StopDrag;
            title.MouseUp += StopDrag;

            Controls.Add(title);
            Controls.Add(closeBtn);
            Controls.Add(muteIcon);
            Controls.Add(sliderTrack);
            Controls.Add(loudIcon);
            Controls.Add(valueLabel);
        }

        private void UpdateVolumeFromX(int x)
        {
            int clamped = Math.Clamp(x, 6, sliderTrack.Width - 6);
            volume = (int)Math.Round((clamped - 6) / (double)(sliderTrack.Width - 12) * 100);
            if (volume > 0) muted = false;
            UpdateValueLabel();
            sliderTrack.Invalidate();
        }

        private void UpdateValueLabel()
        {
            valueLabel.Text = muted ? "Muted" : $"{volume}%";
        }

        private void SliderTrack_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle groove = new Rectangle(4, 7, sliderTrack.Width - 8, 6);
            using var grooveBg = new SolidBrush(Color.White);
            g.FillRectangle(grooveBg, groove);
            RetroUI.DrawBevel(g, groove, raised: false);

            // Pastel pink fill bar
            int fillW = muted ? 0 : (int)((groove.Width - 2) * (volume / 100.0));
            if (fillW > 0)
            {
                using var pinkFill = new SolidBrush(Theme.PinkTitle);
                g.FillRectangle(pinkFill, groove.X + 1, groove.Y + 1, fillW, groove.Height - 2);
            }

            // Classic beveled slider thumb
            int thumbX = 4 + (int)((sliderTrack.Width - 18) * ((muted ? 0 : volume) / 100.0));
            Rectangle thumb = new Rectangle(thumbX, 2, 11, 16);
            using var thumbBg = new SolidBrush(Theme.WindowGrey);
            g.FillRectangle(thumbBg, thumb);
            RetroUI.DrawBevel(g, thumb, raised: true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RetroUI.DrawBevel(e.Graphics, ClientRectangle, raised: true);
        }

        private void StartDrag(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            draggingWindow = true;
            dragStartScreen = Cursor.Position;
            dragStartPos = Location;
            if (sender is Control c) c.Capture = true;
        }

        private void DoDrag(object? sender, MouseEventArgs e)
        {
            if (!draggingWindow) return;
            Point cur = Cursor.Position;
            Location = new Point(
                dragStartPos.X + (cur.X - dragStartScreen.X),
                Math.Max(0, dragStartPos.Y + (cur.Y - dragStartScreen.Y)));
        }

        private void StopDrag(object? sender, MouseEventArgs e)
        {
            draggingWindow = false;
            if (sender is Control c) c.Capture = false;
        }
    }
}