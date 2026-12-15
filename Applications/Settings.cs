using System;
using System.Drawing;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Applications
{
    public class Settings : UserControl
    {
        private readonly ComboBox wallpaperPicker = null!;
        private readonly Button accentPreview = null!;
        private readonly Action applyAppearance;

        public Settings(Action onAppearanceChanged)
        {
            applyAppearance = onAppearanceChanged;

            BackColor = Color.FromArgb(238, 238, 238);
            Padding = new Padding(15);

            Label heading = new Label
            {
                Text = "DESKTOP APPEARANCE",
                Font = new Font("Tahoma", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 80),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Make your MiniOS desktop feel like yours.",
                Font = new Font("Tahoma", 9),
                ForeColor = Color.DimGray,
                Location = new Point(17, 48),
                AutoSize = true
            };

            // Wallpaper section
            Label wallpaperLabel = new Label
            {
                Text = "WALLPAPER",
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                Location = new Point(17, 95),
                AutoSize = true
            };

            wallpaperPicker = new ComboBox
            {
                Location = new Point(17, 122),
                Size = new Size(255, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Tahoma", 10)
            };

            wallpaperPicker.Items.AddRange(new object[]
            {
                "Retro Landscape",
                "Soft Pink",
                "Lavender Dream",
                "Mint Desktop",
                "Classic Teal"
            });

            wallpaperPicker.SelectedItem = Theme.WallpaperStyle;

            Button browseWallpaperBtn = new Button
            {
                Text = "Choose Image...",
                Location = new Point(282, 121),
                Size = new Size(112, 28),
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold),
                BackColor = Color.White
            };

            browseWallpaperBtn.Click += (s, e) =>
            {
                using OpenFileDialog dlg = new OpenFileDialog
                {
                    Title = "Choose Desktop Wallpaper",
                    Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
                };

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Theme.CustomWallpaperPath = dlg.FileName;
                    applyAppearance();
                }
            };

            // Accent section
            Label accentLabel = new Label
            {
                Text = "ACCENT COLOUR",
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                Location = new Point(17, 180),
                AutoSize = true
            };

            accentPreview = new Button
            {
                Text = "Choose custom colour",
                Location = new Point(17, 207),
                Size = new Size(190, 38),
                BackColor = Theme.AccentColor,
                Font = new Font("Tahoma", 9)
            };

            accentPreview.Click += (s, e) =>
            {
                using ColorDialog dialog = new ColorDialog
                {
                    Color = Theme.AccentColor,
                    FullOpen = true
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Theme.AccentColor = dialog.Color;
                    accentPreview.BackColor = dialog.Color;
                    applyAppearance();
                }
            };

            // Preset colours
            Label presetsLabel = new Label
            {
                Text = "Or choose a preset:",
                Font = new Font("Tahoma", 9),
                Location = new Point(17, 255),
                AutoSize = true
            };

            Color[] presets =
            {
                Theme.PastelPink,
                Theme.Lavender,
                Theme.Mint,
                Theme.WindowsBlue,
                Color.FromArgb(255, 190, 120),
                Color.FromArgb(180, 210, 255)
            };

            int x = 17;

            foreach (Color color in presets)
            {
                Button swatch = new Button
                {
                    Size = new Size(38, 32),
                    Location = new Point(x, 280),
                    BackColor = color,
                    FlatStyle = FlatStyle.Flat
                };

                swatch.FlatAppearance.BorderColor = Color.Gray;

                swatch.Click += (s, e) =>
                {
                    Theme.AccentColor = color;
                    accentPreview.BackColor = color;
                    applyAppearance();
                };

                Controls.Add(swatch);
                x += 45;
            }

            // Apply preset wallpaper button
            Button applyButton = new Button
            {
                Text = "Apply Preset",
                Location = new Point(17, 335),
                Size = new Size(145, 36),
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                BackColor = Color.White
            };

            applyButton.Click += (s, e) =>
            {
                if (wallpaperPicker.SelectedItem != null)
                {
                    Theme.CustomWallpaperPath = null;
                    Theme.WallpaperStyle = wallpaperPicker.SelectedItem.ToString()!;
                    applyAppearance();
                }
            };

            // Restore defaults
            Button restoreButton = new Button
            {
                Text = "Restore Defaults",
                Location = new Point(172, 335),
                Size = new Size(145, 36),
                Font = new Font("Tahoma", 9),
                BackColor = Color.White
            };

            restoreButton.Click += (s, e) =>
            {
                Theme.RestoreDefaults();

                wallpaperPicker.SelectedItem = Theme.WallpaperStyle;
                accentPreview.BackColor = Theme.AccentColor;

                applyAppearance();

                MessageBox.Show(
                    "MiniOS appearance has been restored!",
                    "Settings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            Controls.Add(heading);
            Controls.Add(subtitle);
            Controls.Add(wallpaperLabel);
            Controls.Add(wallpaperPicker);
            Controls.Add(browseWallpaperBtn);
            Controls.Add(accentLabel);
            Controls.Add(accentPreview);
            Controls.Add(presetsLabel);
            Controls.Add(applyButton);
            Controls.Add(restoreButton);
        }
    }
}