using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Applications
{
    public class MiniTunes : UserControl
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder? buffer, int bufferSize, IntPtr hwndCallback);

        private const string Alias = "MiniTunesPlayer";

        private readonly List<string> playlistPaths = new();
        private readonly ListBox playlistBox;
        private readonly Label trackTitleLabel;
        private readonly Label timeLabel;
        private readonly ProgressBar progressBar;
        private readonly TrackBar volumeSlider;
        private readonly System.Windows.Forms.Timer progressTimer;

        private int currentIndex = -1;
        private bool isPlaying;
        private bool isPaused;
        private long trackLengthMs;

        public MiniTunes()
        {
            BackColor = Theme.WindowGrey;
            Dock = DockStyle.Fill;

            // 1. Retro Y2K LCD Display
            Panel lcdPanel = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(462, 74),
                BackColor = Color.FromArgb(24, 30, 52)
            };
            lcdPanel.Paint += (s, e) => RetroUI.DrawBevel(e.Graphics, lcdPanel.ClientRectangle, raised: false);

            trackTitleLabel = new Label
            {
                Text = "♪ MiniTunes Ready — Click '+ Add MP3'",
                ForeColor = Color.FromArgb(255, 198, 232),
                Font = new Font("Consolas", 9.5f, FontStyle.Bold),
                Location = new Point(10, 9),
                Size = new Size(442, 20),
                AutoEllipsis = true
            };

            timeLabel = new Label
            {
                Text = "00:00 / 00:00   •   STOPPED",
                ForeColor = Color.FromArgb(155, 238, 220),
                Font = new Font("Consolas", 8.5f),
                Location = new Point(10, 32),
                AutoSize = true
            };

            progressBar = new ProgressBar
            {
                Location = new Point(10, 53),
                Size = new Size(442, 12),
                Minimum = 0,
                Maximum = 1000,
                Style = ProgressBarStyle.Continuous
            };

            lcdPanel.Controls.AddRange(new Control[] { trackTitleLabel, timeLabel, progressBar });

            // 2. Transport Controls (cleanly aligned to 462px width)
            int btnY = 92;
            AddBtn("⏮ Prev", 12, btnY, 68, false, () => PlayOffset(-1));
            AddBtn("▶ Play", 84, btnY, 72, true, PlaySelectedOrResume);
            AddBtn("⏸ Pause", 160, btnY, 72, false, TogglePause);
            AddBtn("⏹ Stop", 236, btnY, 68, false, StopPlayback);
            AddBtn("⏭ Next", 308, btnY, 68, false, () => PlayOffset(1));
            AddBtn("+ Add MP3", 382, btnY, 92, true, AddFiles);

            // 3. Volume Row (AutoSize = false prevents overlap)
            Label volLbl = new Label
            {
                Text = "🔊 Vol:",
                Font = Theme.SmallFont,
                Location = new Point(14, 134),
                AutoSize = true
            };

            volumeSlider = new TrackBar
            {
                AutoSize = false,
                Location = new Point(66, 128),
                Size = new Size(200, 26),
                Minimum = 0,
                Maximum = 1000,
                Value = 800,
                TickStyle = TickStyle.None
            };
            volumeSlider.ValueChanged += (s, e) => ApplyVolume();

            RetroButton clearBtn = new RetroButton(pastel: false)
            {
                Text = "Clear List",
                Location = new Point(382, 128),
                Size = new Size(92, 26),
                Font = Theme.SmallFont
            };

            // 4. Playlist
            Label listLbl = new Label
            {
                Text = "Playlist (double-click any track to play):",
                Font = Theme.SmallFont,
                Location = new Point(14, 162),
                AutoSize = true
            };

            playlistBox = new ListBox
            {
                Location = new Point(12, 180),
                Size = new Size(462, 145),
                Font = new Font("Tahoma", 9),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
            playlistBox.DoubleClick += (s, e) =>
            {
                if (playlistBox.SelectedIndex >= 0)
                    PlayTrack(playlistBox.SelectedIndex);
            };

            clearBtn.Click += (s, e) =>
            {
                StopPlayback();
                playlistPaths.Clear();
                playlistBox.Items.Clear();
                currentIndex = -1;
                trackTitleLabel.Text = "♪ Playlist cleared";
            };

            Controls.AddRange(new Control[] { lcdPanel, volLbl, volumeSlider, clearBtn, listLbl, playlistBox });

            progressTimer = new System.Windows.Forms.Timer { Interval = 300 };
            progressTimer.Tick += UpdateProgress;
            progressTimer.Start();
        }

        private void AddBtn(string text, int x, int y, int w, bool pastel, Action onClick)
        {
            RetroButton btn = new RetroButton(pastel)
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 28),
                Font = new Font("Tahoma", 8.5f, FontStyle.Bold)
            };
            btn.Click += (s, e) => onClick();
            Controls.Add(btn);
        }

        private void AddFiles()
        {
            using OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "Select MP3 or WAV Audio Files",
                Filter = "Audio Files (*.mp3;*.wav)|*.mp3;*.wav|All Files (*.*)|*.*",
                Multiselect = true
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            foreach (string file in dlg.FileNames)
            {
                playlistPaths.Add(file);
                playlistBox.Items.Add($"♪  {Path.GetFileNameWithoutExtension(file)}");
            }

            if (currentIndex == -1 && playlistPaths.Count > 0)
            {
                playlistBox.SelectedIndex = 0;
                PlayTrack(0);
            }
        }

        private void PlaySelectedOrResume()
        {
            if (isPaused)
            {
                mciSendString($"resume {Alias}", null, 0, IntPtr.Zero);
                isPaused = false;
                isPlaying = true;
                return;
            }

            if (playlistPaths.Count == 0)
            {
                AddFiles();
                return;
            }

            int idx = playlistBox.SelectedIndex >= 0 ? playlistBox.SelectedIndex : Math.Max(0, currentIndex);
            PlayTrack(idx);
        }

        private void PlayTrack(int index)
        {
            if (index < 0 || index >= playlistPaths.Count) return;

            StopPlayback();

            string path = playlistPaths[index];
            currentIndex = index;
            playlistBox.SelectedIndex = index;

            string openCmd = $"open \"{path}\" type mpegvideo alias {Alias}";
            int err = mciSendString(openCmd, null, 0, IntPtr.Zero);
            if (err != 0)
            {
                mciSendString($"open \"{path}\" alias {Alias}", null, 0, IntPtr.Zero);
            }

            mciSendString($"set {Alias} time format milliseconds", null, 0, IntPtr.Zero);

            StringBuilder lenBuf = new StringBuilder(64);
            mciSendString($"status {Alias} length", lenBuf, lenBuf.Capacity, IntPtr.Zero);
            long.TryParse(lenBuf.ToString().Trim(), out trackLengthMs);

            ApplyVolume();
            mciSendString($"play {Alias}", null, 0, IntPtr.Zero);

            isPlaying = true;
            isPaused = false;
            trackTitleLabel.Text = $"♪  {Path.GetFileNameWithoutExtension(path)}";
        }

        private void TogglePause()
        {
            if (!isPlaying && !isPaused) return;

            if (!isPaused)
            {
                mciSendString($"pause {Alias}", null, 0, IntPtr.Zero);
                isPaused = true;
                isPlaying = false;
            }
            else
            {
                mciSendString($"resume {Alias}", null, 0, IntPtr.Zero);
                isPaused = false;
                isPlaying = true;
            }
        }

        private void StopPlayback()
        {
            mciSendString($"stop {Alias}", null, 0, IntPtr.Zero);
            mciSendString($"close {Alias}", null, 0, IntPtr.Zero);
            isPlaying = false;
            isPaused = false;
            progressBar.Value = 0;
            timeLabel.Text = "00:00 / 00:00   •   STOPPED";
        }

        private void PlayOffset(int delta)
        {
            if (playlistPaths.Count == 0) return;
            int next = (currentIndex + delta + playlistPaths.Count) % playlistPaths.Count;
            PlayTrack(next);
        }

        private void ApplyVolume()
        {
            mciSendString($"setaudio {Alias} volume to {volumeSlider.Value}", null, 0, IntPtr.Zero);
        }

        private void UpdateProgress(object? sender, EventArgs e)
        {
            if (!isPlaying && !isPaused) return;

            StringBuilder posBuf = new StringBuilder(64);
            mciSendString($"status {Alias} position", posBuf, posBuf.Capacity, IntPtr.Zero);
            long.TryParse(posBuf.ToString().Trim(), out long posMs);

            if (trackLengthMs > 0)
            {
                int val = (int)Math.Clamp((posMs * 1000L) / trackLengthMs, 0, 1000);
                progressBar.Value = val;
            }

            string state = isPaused ? "PAUSED" : "PLAYING";
            timeLabel.Text = $"{FormatMs(posMs)} / {FormatMs(trackLengthMs)}   •   {state}";

            if (isPlaying && trackLengthMs > 0 && posMs >= trackLengthMs - 250)
            {
                if (playlistPaths.Count > 1)
                    PlayOffset(1);
                else
                    StopPlayback();
            }
        }

        private static string FormatMs(long ms)
        {
            TimeSpan t = TimeSpan.FromMilliseconds(Math.Max(0, ms));
            return $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                progressTimer?.Stop();
                progressTimer?.Dispose();
                StopPlayback();
            }
            base.Dispose(disposing);
        }
    }
}