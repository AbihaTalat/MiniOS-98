using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;
using MiniOS.Applications;
using MiniOS.Applications.Games;
using MiniOS.Mascot;

namespace MiniOS
{
    public partial class Form1 : Form
    {
        public PowerAction ExitAction { get; private set; } = PowerAction.ShutDown;

        private Panel taskbar = null!;
        private Panel startMenu = null!;
        private RetroButton startButton = null!;
        private Panel trayPanel = null!;

        private RetroWallpaper wallpaper = null!;
        private Label clockLabel = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        // Idle-mode Bubble Screensaver tracking (30s for easy live demo)
        private System.Windows.Forms.Timer idleTimer = null!;
        private Point lastMousePos;
        private int idleSeconds;
        private bool screensaverActive;
        private const int ScreensaverIdleTimeoutSeconds = 30;

        private FlowLayoutPanel runningAppsPanel = null!;
        private readonly List<DesktopIcon> desktopIcons = new();

        private readonly Dictionary<RetroWindow, RetroButton> windowButtons = new();
        private RetroWindow? activeWindow;

        private VolumeWidget volumeWidget = null!;
        private DesktopMascot desktopMascot = null!;

        public Form1()
        {
            InitializeComponent();
            SetupDesktop();
        }

        // ==========================================
        // DESKTOP
        // ==========================================

        private void SetupDesktop()
        {
            Text = $"MiniOS — {Theme.CurrentUser}";
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Theme.DesktopBlue;
            KeyPreview = true;
            DoubleBuffered = true;

            KeyDown += (s, e) => idleSeconds = 0;

            wallpaper = new RetroWallpaper();
            wallpaper.MouseDown += (s, e) =>
            {
                DeselectAllIcons();
                startMenu.Visible = false;
            };
            Controls.Add(wallpaper);
            wallpaper.SendToBack();

            SetupDesktopContextMenu();

            // Column 1 — Core OS
            AddDesktopIcon("My Computer", "PC", 22, 22, () => OpenFileManager());
            AddDesktopIcon("Notepad", "TXT", 22, 110, () => OpenNotepad());
            AddDesktopIcon("Recycle Bin", "BIN", 22, 198, () => OpenApplication("Recycle Bin", false));
            AddDesktopIcon("Calculator", "CALC", 22, 286, () => OpenApplication("Calculator", false));
            AddDesktopIcon("Settings", "SETTINGS", 22, 374, () => OpenApplication("Settings", true));

            // Column 2 — Creative & Games
            AddDesktopIcon("MiniPaint", "PAINT", 118, 22, () => OpenApplication("MiniPaint", true));
            AddDesktopIcon("MiniOS Arcade", "ARCADE", 118, 110, () => OpenApplication("MiniOS Arcade", true));
            AddDesktopIcon("Tic-Tac-Toe", "GAME", 118, 198, () => OpenApplication("Tic-Tac-Toe", true));
            AddDesktopIcon("Snake", "SNAKE", 118, 286, () => OpenApplication("Snake", true));
            AddDesktopIcon("Minesweeper", "MINE", 118, 374, () => OpenApplication("Minesweeper", true));

            // Column 3 — Media, Extras & Screensaver
            AddDesktopIcon("MiniTunes", "MUSIC", 214, 22, () => OpenApplication("MiniTunes", true));
            AddDesktopIcon("Bubbles", "STAR", 214, 110, () => ShowBubbleScreensaver());
            AddDesktopIcon("System Info", "INFO", 214, 198, () => OpenApplication("System Information", true));
            AddDesktopIcon("cutie.exe", "HEART", 214, 286, () => ShowCutePopup());

            SetupTaskbar();
            SetupStartMenu();
            SetupClock();
            SetupIdleScreensaver();

            // Floating retro Volume widget
            volumeWidget = new VolumeWidget
            {
                Visible = false,
                Location = new Point(120, Math.Max(40, ClientSize.Height - 130))
            };
            Controls.Add(volumeWidget);

            // Interactive Desktop Mascot (Mochi)
            desktopMascot = new DesktopMascot();
            Controls.Add(desktopMascot);
            desktopMascot.ResetPosition();
            desktopMascot.BringToFront();
            desktopMascot.LaunchStartupEntrance();
            taskbar.BringToFront();

            Resize += (s, e) => LayoutDesktopChrome();
            LayoutDesktopChrome();

            // Force wallpaper bitmap to render first so icons & Mochi have zero teal boxes on login
            Shown += (s, e) =>
            {
                wallpaper.Refresh();
                foreach (var icon in desktopIcons)
                    icon.Invalidate();
                desktopMascot?.Invalidate();
            };
        }

        private void SetupDesktopContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Refresh Desktop", null, (s, e) =>
            {
                wallpaper.Refresh();
                foreach (var icon in desktopIcons)
                    icon.Invalidate();
                desktopMascot?.Invalidate();
            });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Open MiniTunes (MP3)", null, (s, e) => OpenApplication("MiniTunes", true));
            menu.Items.Add("Preview Bubble Screensaver", null, (s, e) => ShowBubbleScreensaver());
            menu.Items.Add("Summon Cute Popup ♡", null, (s, e) => ShowCutePopup());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Show / Hide Mochi ♡", null, (s, e) =>
                desktopMascot.SetMascotVisible(!desktopMascot.Visible));
            menu.Items.Add("Mochi Companion Panel", null, (s, e) =>
                desktopMascot.OpenCompanionPanel());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Personalize / Settings", null, (s, e) => OpenApplication("Settings", true));
            menu.Items.Add("System Information", null, (s, e) => OpenApplication("System Information", true));

            wallpaper.ContextMenuStrip = menu;
        }

        private void LayoutDesktopChrome()
        {
            if (taskbar != null)
            {
                taskbar.Width = ClientSize.Width;
                taskbar.Top = ClientSize.Height - taskbar.Height;
            }

            if (startMenu != null && taskbar != null)
            {
                startMenu.Left = 4;
                startMenu.Top = taskbar.Top - startMenu.Height;
            }

            if (runningAppsPanel != null && trayPanel != null)
            {
                trayPanel.Left = ClientSize.Width - trayPanel.Width - 6;
                runningAppsPanel.Width = Math.Max(100, trayPanel.Left - runningAppsPanel.Left - 8);
            }
        }

        private void ApplyAppearance()
        {
            wallpaper?.Invalidate();
            wallpaper?.Refresh();

            foreach (var icon in desktopIcons)
                icon.Invalidate();
            desktopMascot?.Invalidate();

            foreach (var entry in windowButtons)
            {
                entry.Key.RefreshTheme();
                entry.Value.BackColor = (entry.Key == activeWindow)
                    ? Theme.AccentColor
                    : Theme.WindowGrey;
            }
        }

        private void AddDesktopIcon(string name, string iconType, int x, int y, Action action)
        {
            DesktopIcon icon = new DesktopIcon(name, iconType, action)
            {
                Location = new Point(x, y)
            };

            icon.IconSelected += (s, e) =>
            {
                foreach (var other in desktopIcons)
                {
                    if (other != icon)
                        other.IsSelected = false;
                }
                startMenu.Visible = false;
            };

            desktopIcons.Add(icon);
            Controls.Add(icon);
            icon.BringToFront();
        }

        private void DeselectAllIcons()
        {
            foreach (var icon in desktopIcons)
                icon.IsSelected = false;
        }

        private void ShowCutePopup()
        {
            CuteDialog dialog = new CuteDialog();
            dialog.Location = new Point(
                (ClientSize.Width - dialog.Width) / 2,
                (ClientSize.Height - dialog.Height) / 2);

            Controls.Add(dialog);
            dialog.BringToFront();
            taskbar.BringToFront();
        }

        // ==========================================
        // IDLE-MODE BUBBLE SCREENSAVER & SHUTDOWN
        // ==========================================

        private void SetupIdleScreensaver()
        {
            lastMousePos = Cursor.Position;
            idleTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            idleTimer.Tick += (s, e) =>
            {
                if (screensaverActive || !Visible) return;

                Point currentMouse = Cursor.Position;
                if (currentMouse != lastMousePos)
                {
                    lastMousePos = currentMouse;
                    idleSeconds = 0;
                    return;
                }

                idleSeconds++;
                if (idleSeconds >= ScreensaverIdleTimeoutSeconds)
                {
                    ShowBubbleScreensaver();
                }
            };
            idleTimer.Start();
        }

        private void ShowBubbleScreensaver()
        {
            if (screensaverActive) return;

            screensaverActive = true;
            startMenu.Visible = false;

            using BubbleScreensaver ss = new BubbleScreensaver(Bounds);
            ss.ShowDialog(this);

            idleSeconds = 0;
            lastMousePos = Cursor.Position;
            screensaverActive = false;
        }

        private void ShowShutdownDialog()
        {
            using ShutdownDialog dlg = new ShutdownDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedAction != PowerAction.Cancel)
            {
                ExitAction = dlg.SelectedAction;
                Close();
            }
        }

        // ==========================================
        // TASKBAR (CLASSIC WIN98 3D BEVEL + TRAY)
        // ==========================================

        private void SetupTaskbar()
        {
            taskbar = new Panel
            {
                Name = "MiniOSTaskbar",
                Height = 40,
                Dock = DockStyle.Bottom,
                BackColor = Theme.WindowGrey
            };

            taskbar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(Pens.White, 0, 0, taskbar.Width, 0);
                e.Graphics.DrawLine(new Pen(Theme.BevelMidLight), 0, 1, taskbar.Width, 1);

                e.Graphics.DrawLine(new Pen(Theme.BevelShadow), 96, 6, 96, 33);
                e.Graphics.DrawLine(Pens.White, 97, 6, 97, 33);

                e.Graphics.DrawLine(new Pen(Theme.BevelShadow), 174, 6, 174, 33);
                e.Graphics.DrawLine(Pens.White, 175, 6, 175, 33);
            };

            startButton = new RetroButton(pastel: true)
            {
                Text = "♥ Start",
                Font = new Font("Tahoma", 9.5f, FontStyle.Bold),
                Size = new Size(84, 30),
                Location = new Point(6, 5)
            };

            startButton.Click += (s, e) =>
            {
                startMenu.Visible = !startMenu.Visible;
                if (startMenu.Visible)
                    startMenu.BringToFront();
            };

            // Quick Launch buttons
            RetroButton qlMusic = new RetroButton(pastel: false)
            {
                Text = "♪",
                Size = new Size(30, 28),
                Location = new Point(104, 6),
                Font = new Font("Tahoma", 10, FontStyle.Bold)
            };
            qlMusic.Click += (s, e) => OpenApplication("MiniTunes", true);

            RetroButton qlHeart = new RetroButton(pastel: true)
            {
                Text = "♡",
                Size = new Size(30, 28),
                Location = new Point(138, 6),
                Font = new Font("Tahoma", 10, FontStyle.Bold)
            };
            qlHeart.Click += (s, e) => ShowCutePopup();

            runningAppsPanel = new FlowLayoutPanel
            {
                Location = new Point(182, 5),
                Size = new Size(Math.Max(100, ClientSize.Width - 330), 30),
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            // Sunken System Tray
            trayPanel = new Panel
            {
                Size = new Size(124, 28),
                Location = new Point(ClientSize.Width - 130, 6),
                BackColor = Theme.WindowGrey
            };
            trayPanel.Paint += (s, e) =>
            {
                RetroUI.DrawBevel(e.Graphics, trayPanel.ClientRectangle, raised: false);
            };

            Label trayIcon = new Label
            {
                Text = "🔊",
                Font = new Font("Segoe UI Emoji", 9),
                AutoSize = true,
                Location = new Point(6, 5),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            trayIcon.Click += (s, e) =>
            {
                volumeWidget.Location = new Point(
                    Math.Max(10, ClientSize.Width - volumeWidget.Width - 12),
                    taskbar.Top - volumeWidget.Height - 8);
                volumeWidget.Visible = !volumeWidget.Visible;
                if (volumeWidget.Visible)
                    volumeWidget.BringToFront();
            };

            clockLabel = new Label
            {
                Text = DateTime.Now.ToString("h:mm tt"),
                Font = new Font("Tahoma", 8.5f),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(84, 22),
                Location = new Point(34, 3),
                BackColor = Color.Transparent
            };

            trayPanel.Controls.Add(trayIcon);
            trayPanel.Controls.Add(clockLabel);

            taskbar.Controls.Add(startButton);
            taskbar.Controls.Add(qlMusic);
            taskbar.Controls.Add(qlHeart);
            taskbar.Controls.Add(runningAppsPanel);
            taskbar.Controls.Add(trayPanel);

            Controls.Add(taskbar);
            taskbar.BringToFront();
        }

        // ==========================================
        // START MENU (WITH RETRO SIDEBAR BANNER)
        // ==========================================

        private void SetupStartMenu()
        {
            startMenu = new Panel
            {
                Size = new Size(255, 456),
                BackColor = Theme.WindowGrey,
                Visible = false
            };

            startMenu.Paint += (s, e) =>
            {
                RetroUI.DrawBevel(e.Graphics, startMenu.ClientRectangle, raised: true);
            };

            Panel sideBanner = new Panel
            {
                Location = new Point(3, 3),
                Size = new Size(28, startMenu.Height - 6)
            };
            sideBanner.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    sideBanner.ClientRectangle,
                    Theme.PinkTitle,
                    Theme.DarkBlue,
                    LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, sideBanner.ClientRectangle);

                e.Graphics.TranslateTransform(4, sideBanner.Height - 12);
                e.Graphics.RotateTransform(-90);
                using var font = new Font("Tahoma", 11, FontStyle.Bold);
                e.Graphics.DrawString($"MiniOS 98 • {Theme.CurrentUser}", font, Brushes.White, 0, 0);
            };
            startMenu.Controls.Add(sideBanner);

            int itemIndex = 0;
            void AddMenuItem(string title, Action action)
            {
                Button item = new Button
                {
                    Text = "  " + title,
                    Font = Theme.MainFont,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(216, 31),
                    Location = new Point(34, 6 + itemIndex * 34),
                    BackColor = Theme.WindowGrey,
                    FlatStyle = FlatStyle.Flat
                };
                item.FlatAppearance.BorderSize = 0;
                item.FlatAppearance.MouseOverBackColor = Theme.PastelPink;

                item.Click += (s, e) =>
                {
                    startMenu.Visible = false;
                    action();
                };

                startMenu.Controls.Add(item);
                itemIndex++;
            }

            AddMenuItem("My Computer", () => OpenFileManager());
            AddMenuItem("Notepad", () => OpenNotepad());
            AddMenuItem("Calculator", () => OpenApplication("Calculator", false));
            AddMenuItem("MiniPaint", () => OpenApplication("MiniPaint", true));
            AddMenuItem("MiniTunes (MP3 Player)", () => OpenApplication("MiniTunes", true));
            AddMenuItem("MiniOS Arcade", () => OpenApplication("MiniOS Arcade", true));
            AddMenuItem("Tic-Tac-Toe", () => OpenApplication("Tic-Tac-Toe", true));
            AddMenuItem("Snake", () => OpenApplication("Snake", true));
            AddMenuItem("Minesweeper", () => OpenApplication("Minesweeper", true));
            AddMenuItem("System Information", () => OpenApplication("System Information", true));
            AddMenuItem("Settings", () => OpenApplication("Settings", true));
            AddMenuItem("Recycle Bin", () => OpenApplication("Recycle Bin", false));
            AddMenuItem("Shut Down / Restart...", () => ShowShutdownDialog());

            Controls.Add(startMenu);
            startMenu.BringToFront();
        }

        // ==========================================
        // CLOCK
        // ==========================================

        private void SetupClock()
        {
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                clockLabel.Text = DateTime.Now.ToString("h:mm tt");
            };
            clockTimer.Start();
        }

        // ==========================================
        // APPLICATION LAUNCHERS
        // ==========================================

        private void OpenFileManager()
        {
            OpenApplication("My Computer", false, isFileManager: true);
        }

        private void OpenNotepad(string? filePath = null)
        {
            OpenApplication("Notepad", true, isNotepad: true, filePath: filePath);
        }

        private void OpenTextFile(string filePath)
        {
            OpenNotepad(filePath);
        }

        private void OpenApplication(
            string name,
            bool pastel,
            bool isNotepad = false,
            string? filePath = null,
            bool isFileManager = false)
        {
            int windowWidth = name == "System Information" ? 560 :
                              name == "Minesweeper" ? 500 :
                              name == "MiniOS Arcade" ? 500 :
                              name == "MiniTunes" ? 500 :
                              name == "Recycle Bin" ? 600 :
                              name == "Settings" ? 430 :
                              name == "MiniPaint" ? 660 : 500;

            int windowHeight = name == "System Information" ? 560 :
                               name == "Minesweeper" ? 500 :
                               name == "MiniOS Arcade" ? 410 :
                               name == "MiniTunes" ? 385 :
                               name == "Recycle Bin" ? 430 :
                               name == "Settings" ? 440 :
                               name == "MiniPaint" ? 490 : 370;

            RetroWindow window = new RetroWindow(name, pastel)
            {
                Location = new Point(
                    Math.Max(20, (ClientSize.Width - windowWidth) / 2),
                    Math.Max(20, (ClientSize.Height - windowHeight - 40) / 2)),
                Size = new Size(windowWidth, windowHeight)
            };

            if (isFileManager)
            {
                window.ContentPanel.Controls.Add(new FileManager(OpenTextFile) { Dock = DockStyle.Fill });
            }
            else if (isNotepad)
            {
                CreateNotepad(window, filePath);
            }
            else if (name == "Calculator")
            {
                CreateCalculator(window);
            }
            else if (name == "MiniPaint")
            {
                window.ContentPanel.Controls.Add(new MiniPaint { Dock = DockStyle.Fill });
            }
            else if (name == "MiniTunes")
            {
                window.ContentPanel.Controls.Add(new MiniTunes { Dock = DockStyle.Fill });
            }
            else if (name == "Tic-Tac-Toe")
            {
                window.ContentPanel.Controls.Add(new TicTacToe { Dock = DockStyle.Fill });
            }
            else if (name == "Snake")
            {
                window.ContentPanel.Controls.Add(new SnakeGame { Dock = DockStyle.Fill });
            }
            else if (name == "Minesweeper")
            {
                window.ContentPanel.Controls.Add(new Minesweeper { Dock = DockStyle.Fill });
            }
            else if (name == "System Information")
            {
                window.ContentPanel.Controls.Add(new MiniOS.Applications.SystemInformation { Dock = DockStyle.Fill });
            }
            else if (name == "MiniOS Arcade")
            {
                window.ContentPanel.Controls.Add(new ArcadeLauncher(gameName => OpenApplication(gameName, true)) { Dock = DockStyle.Fill });
            }
            else if (name == "Recycle Bin")
            {
                window.ContentPanel.Controls.Add(new MiniOS.Applications.RecycleBin { Dock = DockStyle.Fill });
            }
            else if (name == "Settings")
            {
                window.ContentPanel.Controls.Add(new MiniOS.Applications.Settings(ApplyAppearance) { Dock = DockStyle.Fill });
            }

            // TASKBAR BUTTON
            RetroButton taskButton = new RetroButton(pastel: false)
            {
                Text = name,
                Size = new Size(130, 26),
                Margin = new Padding(2, 1, 2, 1),
                Font = new Font("Tahoma", 8.5f)
            };

            windowButtons.Add(window, taskButton);

            taskButton.Click += (s, e) =>
            {
                if (window.IsMinimized)
                    window.RestoreWindow();
                else if (activeWindow == window)
                    window.MinimizeWindow();
                else
                    window.ActivateWindow();
            };

            runningAppsPanel.Controls.Add(taskButton);

            // WINDOW ACTIVATION
            window.WindowActivated += (s, e) =>
            {
                activeWindow = window;

                foreach (var entry in windowButtons)
                {
                    bool isCurrent = entry.Key == window;
                    entry.Key.SetActiveState(isCurrent);
                    entry.Value.BackColor = isCurrent ? Theme.AccentColor : Theme.WindowGrey;
                }
            };

            // MINIMIZE / RESTORE
            window.WindowStateChanged += (s, e) =>
            {
                taskButton.Text = window.IsMinimized ? name + " (min)" : name;
                if (window.IsMinimized && activeWindow == window)
                    activeWindow = null;
            };

            // CLOSE WINDOW
            window.WindowClosed += (s, e) =>
            {
                runningAppsPanel.Controls.Remove(taskButton);
                windowButtons.Remove(window);
                if (activeWindow == window)
                    activeWindow = null;
            };

            Controls.Add(window);
            window.ActivateWindow();
            taskbar.BringToFront();

            if (startMenu.Visible)
                startMenu.BringToFront();
        }

        // ==========================================
        // NOTEPAD
        // ==========================================

        private void CreateNotepad(RetroWindow window, string? filePath)
        {
            string? currentFilePath = filePath;
            bool isDirty = false;
            bool isLoading = false;

            Panel toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Theme.WindowGrey
            };

            TextBox editor = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 11),
                ScrollBars = ScrollBars.Both,
                AcceptsTab = true,
                WordWrap = false,
                BackColor = Color.White
            };

            Label statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 23,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                BackColor = Theme.WindowGrey,
                Text = "Untitled"
            };

            void UpdateStatus()
            {
                string name = currentFilePath == null ? "Untitled" : Path.GetFileName(currentFilePath);
                statusLabel.Text = name + (isDirty ? "  *" : "");
            }

            bool ConfirmDiscard()
            {
                if (!isDirty) return true;
                return MessageBox.Show(
                    "You have unsaved changes. Do you want to discard them?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes;
            }

            bool SaveDocument()
            {
                if (currentFilePath == null) return SaveDocumentAs();
                try
                {
                    File.WriteAllText(currentFilePath, editor.Text);
                    isDirty = false;
                    UpdateStatus();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save file: " + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            bool SaveDocumentAs()
            {
                using SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    DefaultExt = "txt",
                    AddExtension = true,
                    FileName = currentFilePath == null ? "Untitled.txt" : Path.GetFileName(currentFilePath)
                };

                if (dialog.ShowDialog() != DialogResult.OK) return false;
                currentFilePath = dialog.FileName;
                return SaveDocument();
            }

            void OpenDocument()
            {
                if (!ConfirmDiscard()) return;
                using OpenFileDialog dialog = new OpenFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*" };
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    isLoading = true;
                    editor.Text = File.ReadAllText(dialog.FileName);
                    currentFilePath = dialog.FileName;
                    isDirty = false;
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open file: " + ex.Message, "Open Error");
                }
                finally { isLoading = false; }
            }

            void NewDocument()
            {
                if (!ConfirmDiscard()) return;
                isLoading = true;
                editor.Clear();
                currentFilePath = null;
                isDirty = false;
                isLoading = false;
                UpdateStatus();
            }

            void AddToolButton(string text, int x, Action action)
            {
                RetroButton button = new RetroButton(pastel: false)
                {
                    Text = text,
                    Location = new Point(x, 5),
                    Size = new Size(72, 27),
                    Font = new Font("Tahoma", 8.5f)
                };
                button.Click += (s, e) => action();
                toolbar.Controls.Add(button);
            }

            AddToolButton("New", 5, NewDocument);
            AddToolButton("Open", 81, OpenDocument);
            AddToolButton("Save", 157, () => SaveDocument());
            AddToolButton("Save As", 233, () => SaveDocumentAs());

            editor.TextChanged += (s, e) =>
            {
                if (!isLoading)
                {
                    isDirty = true;
                    UpdateStatus();
                }
            };

            window.ContentPanel.Controls.Add(editor);
            window.ContentPanel.Controls.Add(statusLabel);
            window.ContentPanel.Controls.Add(toolbar);

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                try
                {
                    isLoading = true;
                    editor.Text = File.ReadAllText(filePath);
                    currentFilePath = filePath;
                    isDirty = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open file: " + ex.Message);
                }
                finally { isLoading = false; }
            }

            UpdateStatus();
        }

        // ==========================================
        // CALCULATOR
        // ==========================================

        private void CreateCalculator(RetroWindow window)
        {
            Panel calculator = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.WindowGrey,
                Padding = new Padding(10)
            };

            TextBox display = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 46,
                Font = new Font("Consolas", 20, FontStyle.Bold),
                Text = "0",
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.White
            };

            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5,
                Padding = new Padding(0, 10, 0, 0)
            };

            for (int i = 0; i < 4; i++) buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            for (int i = 0; i < 5; i++) buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            string[,] keys =
            {
                { "7", "8", "9", "/" },
                { "4", "5", "6", "*" },
                { "1", "2", "3", "-" },
                { "0", ".", "=", "+" },
                { "C", "⌫", "±", "%" }
            };

            double firstNumber = 0;
            string operation = "";
            bool startNewNumber = true;

            void Calculate()
            {
                if (!double.TryParse(display.Text, out double secondNumber)) return;
                double result = 0;

                switch (operation)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "*": result = firstNumber * secondNumber; break;
                    case "/":
                        if (secondNumber == 0) { display.Text = "Cannot divide by zero"; return; }
                        result = firstNumber / secondNumber;
                        break;
                }

                display.Text = result.ToString();
                firstNumber = result;
            }

            void HandleKey(string key)
            {
                if (key == "C") { display.Text = "0"; firstNumber = 0; operation = ""; startNewNumber = true; return; }
                if (key == "⌫") { display.Text = display.Text.Length > 1 ? display.Text[..^1] : "0"; return; }
                if (key == "±") { if (double.TryParse(display.Text, out double v)) display.Text = (-v).ToString(); return; }
                if (key == "%") { if (double.TryParse(display.Text, out double v)) display.Text = (v / 100).ToString(); return; }
                if (key == ".")
                {
                    if (startNewNumber) { display.Text = "0."; startNewNumber = false; }
                    else if (!display.Text.Contains(".")) display.Text += ".";
                    return;
                }
                if (char.IsDigit(key[0]))
                {
                    if (startNewNumber) { display.Text = key; startNewNumber = false; }
                    else if (display.Text.Length < 15) display.Text = display.Text == "0" ? key : display.Text + key;
                    return;
                }
                if (key == "=")
                {
                    if (operation != "") { Calculate(); operation = ""; startNewNumber = true; }
                    return;
                }
                if (key is "+" or "-" or "*" or "/")
                {
                    if (!double.TryParse(display.Text, out double current)) return;
                    if (operation != "" && !startNewNumber)
                    {
                        Calculate();
                        if (display.Text == "Cannot divide by zero") return;
                    }
                    else firstNumber = current;

                    operation = key;
                    startNewNumber = true;
                }
            }

            for (int row = 0; row < keys.GetLength(0); row++)
            {
                for (int col = 0; col < keys.GetLength(1); col++)
                {
                    string key = keys[row, col];
                    bool isOp = "+-*/=".Contains(key);

                    RetroButton button = new RetroButton(pastel: isOp)
                    {
                        Text = key,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(3),
                        Font = new Font("Tahoma", 12, FontStyle.Bold)
                    };

                    button.Click += (s, e) => HandleKey(key);
                    buttons.Controls.Add(button, col, row);
                }
            }

            calculator.Controls.Add(buttons);
            calculator.Controls.Add(display);
            window.ContentPanel.Controls.Add(calculator);
        }

        // ==========================================
        // CLEANUP
        // ==========================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer?.Stop();
            clockTimer?.Dispose();
            idleTimer?.Stop();
            idleTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}