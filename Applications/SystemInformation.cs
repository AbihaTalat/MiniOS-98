using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MiniOS.Applications
{
    public class SystemInformation : UserControl
    {
        private readonly Color background =
            Color.FromArgb(245, 239, 247);

        private readonly Color heading =
            Color.FromArgb(85, 65, 110);

        public SystemInformation()
        {
            Dock = DockStyle.Fill;
            BackColor = background;
            AutoScroll = true;

            BuildInterface();
        }

        private void BuildInterface()
        {
            Label title = new Label
            {
                Text = "SYSTEM INFORMATION",
                Font = new Font("Tahoma", 16, FontStyle.Bold),
                ForeColor = heading,
                AutoSize = true,
                Location = new Point(22, 18)
            };

            Label subtitle = new Label
            {
                Text = "A little look inside your MiniOS computer.",
                Font = new Font("Tahoma", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(24, 49)
            };

            Controls.Add(title);
            Controls.Add(subtitle);

            int y = 90;

            AddSection("OPERATING SYSTEM", ref y);
            AddInfo("System Name", "MiniOS", ref y);
            AddInfo("Version", "1.0.0", ref y);
            AddInfo("Platform", Environment.OSVersion.Platform.ToString(), ref y);
            AddInfo("OS Version", Environment.OSVersion.VersionString, ref y);

            AddSection("PROCESSOR", ref y);
            AddInfo("Architecture",
                Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit",
                ref y);
            AddInfo("Logical Processors",
                Environment.ProcessorCount.ToString(),
                ref y);

            AddSection("RUNTIME", ref y);
            AddInfo(".NET Version", Environment.Version.ToString(), ref y);
            AddInfo("Application Architecture",
                Environment.Is64BitProcess ? "64-bit" : "32-bit",
                ref y);
            AddInfo("Application Memory",
                $"{Environment.WorkingSet / (1024 * 1024)} MB",
                ref y);

            AddSection("STORAGE", ref y);

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (drive.IsReady)
                    {
                        long total = drive.TotalSize / (1024 * 1024 * 1024);
                        long free = drive.AvailableFreeSpace / (1024 * 1024 * 1024);

                        AddInfo(
                            drive.Name,
                            $"{free} GB free / {total} GB total",
                            ref y
                        );
                    }
                }
                catch
                {
                    // Ignore drives that cannot be accessed.
                }
            }

            AddSection("ABOUT MINIOS", ref y);
            AddInfo("Developer", "MiniOS Project Team", ref y);
            AddInfo("Project", "C# Windows Forms", ref y);
            AddInfo("Edition", "Retro Desktop Edition", ref y);

            Label footer = new Label
            {
                Text = "MINIOS • MADE WITH CARE",
                Font = new Font("Consolas", 8),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(24, y + 15)
            };

            Controls.Add(footer);
        }

        private void AddSection(string text, ref int y)
        {
            Label section = new Label
            {
                Text = text,
                Font = new Font("Tahoma", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 100, 145),
                AutoSize = true,
                Location = new Point(24, y)
            };

            Controls.Add(section);
            y += 27;
        }

        private void AddInfo(string label, string value, ref int y)
        {
            Panel row = new Panel
            {
                Location = new Point(22, y),
                Size = new Size(425, 27),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label nameLabel = new Label
            {
                Text = label,
                Font = new Font("Tahoma", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 80, 100),
                Location = new Point(9, 6),
                AutoSize = true
            };

            Label valueLabel = new Label
            {
                Text = value,
                Font = new Font("Tahoma", 8),
                ForeColor = Color.FromArgb(110, 100, 120),
                Location = new Point(175, 6),
                AutoSize = true
            };

            row.Controls.Add(nameLabel);
            row.Controls.Add(valueLabel);
            Controls.Add(row);

            y += 31;
        }
    }
}