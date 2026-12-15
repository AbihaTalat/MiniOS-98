
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MiniOS.Applications
{
    public class RecycleBin : UserControl
    {
        private readonly string filesPath;
        private readonly string recyclePath;

        private ListView fileList = null!;
        private Label statusLabel = null!;

        public RecycleBin()
        {
            string basePath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MiniOS"
            );

            filesPath = Path.Combine(basePath, "Files");
            recyclePath = Path.Combine(basePath, "RecycleBin");

            Directory.CreateDirectory(filesPath);
            Directory.CreateDirectory(recyclePath);

            BuildInterface();
            LoadDeletedItems();
        }

        private void BuildInterface()
        {
            BackColor = Color.FromArgb(245, 240, 250);
            Dock = DockStyle.Fill;

            Label title = new Label
            {
                Text = "RECYCLE BIN",
                Font = new Font("Tahoma", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 75, 135),
                Location = new Point(15, 12),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Restore deleted items or permanently remove them.",
                Font = new Font("Tahoma", 9),
                ForeColor = Color.DimGray,
                Location = new Point(18, 45),
                AutoSize = true
            };

            fileList = new ListView
            {
                Location = new Point(15, 78),
                Size = new Size(455, 185),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                HideSelection = false,
                Font = new Font("Tahoma", 9),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            fileList.Columns.Add("Name", 190);
            fileList.Columns.Add("Type", 90);
            fileList.Columns.Add("Date Modified", 150);

            fileList.DoubleClick += (s, e) => RestoreSelectedItem();

            Button restoreButton = CreateButton(
                "Restore",
                15,
                275,
                Color.FromArgb(205, 230, 215)
            );

            Button deleteButton = CreateButton(
                "Delete Permanently",
                115,
                275,
                Color.FromArgb(245, 205, 210)
            );

            Button emptyButton = CreateButton(
                "Empty Bin",
                270,
                275,
                Color.FromArgb(230, 215, 245)
            );

            Button refreshButton = CreateButton(
                "Refresh",
                370,
                275,
                Color.FromArgb(215, 225, 245)
            );

            restoreButton.Click += (s, e) => RestoreSelectedItem();
            deleteButton.Click += (s, e) => DeleteSelectedItem();
            emptyButton.Click += (s, e) => EmptyRecycleBin();
            refreshButton.Click += (s, e) => LoadDeletedItems();

            statusLabel = new Label
            {
                Text = "0 items",
                Font = new Font("Tahoma", 8),
                ForeColor = Color.DimGray,
                Location = new Point(18, 315),
                AutoSize = true
            };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(fileList);
            Controls.Add(restoreButton);
            Controls.Add(deleteButton);
            Controls.Add(emptyButton);
            Controls.Add(refreshButton);
            Controls.Add(statusLabel);
        }

        private Button CreateButton(
            string text,
            int x,
            int y,
            Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(
                    text == "Delete Permanently" ? 150 : 95,
                    32
                ),
                BackColor = color,
                Font = new Font("Tahoma", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        // ==========================================
        // LOAD DELETED ITEMS
        // ==========================================

        private void LoadDeletedItems()
        {
            fileList.Items.Clear();

            try
            {
                Directory.CreateDirectory(recyclePath);

                foreach (string file in Directory.GetFiles(recyclePath))
                {
                    FileInfo info = new FileInfo(file);

                    ListViewItem item = new ListViewItem(info.Name);

                    item.SubItems.Add("File");
                    item.SubItems.Add(
                        info.LastWriteTime.ToString("dd/MM/yyyy")
                    );

                    item.Tag = file;

                    fileList.Items.Add(item);
                }

                foreach (string folder in Directory.GetDirectories(recyclePath))
                {
                    DirectoryInfo info = new DirectoryInfo(folder);

                    ListViewItem item = new ListViewItem(info.Name);

                    item.SubItems.Add("Folder");
                    item.SubItems.Add(
                        info.LastWriteTime.ToString("dd/MM/yyyy")
                    );

                    item.Tag = folder;

                    fileList.Items.Add(item);
                }

                statusLabel.Text =
                    fileList.Items.Count + " item(s) in Recycle Bin";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load Recycle Bin: " + ex.Message,
                    "Recycle Bin Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // RESTORE SELECTED ITEM
        // ==========================================

        private void RestoreSelectedItem()
        {
            if (fileList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an item to restore.");
                return;
            }

            string sourcePath =
                fileList.SelectedItems[0].Tag?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(sourcePath) ||
                (!File.Exists(sourcePath) &&
                 !Directory.Exists(sourcePath)))
            {
                MessageBox.Show("The selected item could not be found.");
                LoadDeletedItems();
                return;
            }

            try
            {
                string originalName = Path.GetFileName(sourcePath);
                string destinationPath = Path.Combine(
                    filesPath,
                    originalName
                );

                destinationPath = GetAvailablePath(destinationPath);

                if (File.Exists(sourcePath))
                {
                    File.Move(sourcePath, destinationPath);
                }
                else if (Directory.Exists(sourcePath))
                {
                    Directory.Move(sourcePath, destinationPath);
                }

                MessageBox.Show(
                    "Item restored successfully!",
                    "Recycle Bin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadDeletedItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not restore item: " + ex.Message,
                    "Restore Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // DELETE SELECTED ITEM
        // ==========================================

        private void DeleteSelectedItem()
        {
            if (fileList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an item first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Permanently delete the selected item?",
                "Confirm Permanent Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            string path =
                fileList.SelectedItems[0].Tag?.ToString() ?? "";

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
                else if (Directory.Exists(path))
                    Directory.Delete(path, true);

                LoadDeletedItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete item: " + ex.Message,
                    "Delete Error"
                );
            }
        }

        // ==========================================
        // EMPTY RECYCLE BIN
        // ==========================================

        private void EmptyRecycleBin()
        {
            if (fileList.Items.Count == 0)
            {
                MessageBox.Show("The Recycle Bin is already empty.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete ALL items?",
                "Empty Recycle Bin",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                foreach (string file in Directory.GetFiles(recyclePath))
                {
                    File.Delete(file);
                }

                foreach (string folder in Directory.GetDirectories(recyclePath))
                {
                    Directory.Delete(folder, true);
                }

                LoadDeletedItems();

                MessageBox.Show(
                    "Recycle Bin emptied successfully!",
                    "Recycle Bin"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not empty Recycle Bin: " + ex.Message,
                    "Error"
                );

                LoadDeletedItems();
            }
        }

        // ==========================================
        // HANDLE DUPLICATE NAMES
        // ==========================================

        private string GetAvailablePath(string path)
        {
            if (!File.Exists(path) && !Directory.Exists(path))
                return path;

            string directory = Path.GetDirectoryName(path) ?? filesPath;
            string name = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);

            int counter = 1;

            string newPath;

            do
            {
                newPath = Path.Combine(
                    directory,
                    name + " (" + counter + ")" + extension
                );

                counter++;
            }
            while (File.Exists(newPath) || Directory.Exists(newPath));

            return newPath;
        }
    }
}
