
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MiniOS.Applications
{
    public class FileManager : UserControl
    {
        private readonly string rootPath;
        private readonly string recycleBinPath;
        private readonly Action<string> openTextFile;

        private string currentPath;
        private ListView fileList;
        private Label pathLabel;

        public FileManager(Action<string> openTextFile)
        {
            this.openTextFile = openTextFile;

            rootPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MiniOS", "Files");

            recycleBinPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MiniOS", "RecycleBin");

            Directory.CreateDirectory(rootPath);
            Directory.CreateDirectory(recycleBinPath);

            currentPath = rootPath;

            BuildInterface();
            RefreshFiles();
        }

        private void BuildInterface()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            Panel toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(225, 225, 225)
            };

            AddButton(toolbar, "Back", 5, GoBack);
            AddButton(toolbar, "New Folder", 75, CreateFolder);
            AddButton(toolbar, "New File", 165, CreateFile);
            AddButton(toolbar, "Rename", 245, RenameItem);
            AddButton(toolbar, "Delete", 325, DeleteItem);
            AddButton(toolbar, "Open", 405, OpenSelected);

            pathLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(8, 6, 0, 0),
                BackColor = Color.WhiteSmoke
            };

            fileList = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                HideSelection = false
            };

            fileList.Columns.Add("Name", 260);
            fileList.Columns.Add("Type", 120);
            fileList.Columns.Add("Date Modified", 160);

            fileList.DoubleClick += (s, e) => OpenSelected();

            Controls.Add(fileList);
            Controls.Add(pathLabel);
            Controls.Add(toolbar);
        }

        private void AddButton(
            Panel parent, string text, int x, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 7),
                Size = new Size(82, 27)
            };

            button.Click += (s, e) => action();
            parent.Controls.Add(button);
        }

        private void RefreshFiles()
        {
            fileList.Items.Clear();
            pathLabel.Text = "Location: " + currentPath;

            try
            {
                foreach (string directory in Directory.GetDirectories(currentPath))
                {
                    DirectoryInfo info = new DirectoryInfo(directory);

                    ListViewItem item = new ListViewItem(info.Name);
                    item.SubItems.Add("File Folder");
                    item.SubItems.Add(info.LastWriteTime.ToString());

                    item.Tag = directory;
                    fileList.Items.Add(item);
                }

                foreach (string file in Directory.GetFiles(currentPath))
                {
                    FileInfo info = new FileInfo(file);

                    ListViewItem item = new ListViewItem(info.Name);
                    item.SubItems.Add(info.Extension + " File");
                    item.SubItems.Add(info.LastWriteTime.ToString());

                    item.Tag = file;
                    fileList.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load folder: " + ex.Message);
            }
        }

        private void GoBack()
        {
            if (currentPath == rootPath)
                return;

            DirectoryInfo parent = Directory.GetParent(currentPath);

            if (parent != null &&
                parent.FullName.StartsWith(
                    rootPath, StringComparison.OrdinalIgnoreCase))
            {
                currentPath = parent.FullName;
                RefreshFiles();
            }
        }

        private void CreateFolder()
        {
            string name = AskForName("Create Folder", "Folder name:");

            if (string.IsNullOrWhiteSpace(name))
                return;

            if (!IsValidName(name))
                return;

            string newPath = Path.Combine(currentPath, name);

            if (Directory.Exists(newPath) || File.Exists(newPath))
            {
                MessageBox.Show("An item with that name already exists.");
                return;
            }

            Directory.CreateDirectory(newPath);
            RefreshFiles();
        }

        private void CreateFile()
        {
            string name = AskForName(
                "Create Text File", "File name:");

            if (string.IsNullOrWhiteSpace(name))
                return;

            if (!IsValidName(name))
                return;

            if (!name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                name += ".txt";

            string newPath = Path.Combine(currentPath, name);

            if (File.Exists(newPath) || Directory.Exists(newPath))
            {
                MessageBox.Show("An item with that name already exists.");
                return;
            }

            File.WriteAllText(newPath, "");
            RefreshFiles();
        }

        private void RenameItem()
        {
            if (fileList.SelectedItems.Count == 0)
                return;

            string oldPath = fileList.SelectedItems[0].Tag.ToString();
            bool isDirectory = Directory.Exists(oldPath);

            string oldName = Path.GetFileName(oldPath);

            string newName = AskForName(
                "Rename", "Enter the new name:", oldName);

            if (string.IsNullOrWhiteSpace(newName) ||
                !IsValidName(newName))
                return;

            string newPath = Path.Combine(currentPath, newName);

            if (File.Exists(newPath) || Directory.Exists(newPath))
            {
                MessageBox.Show("An item with that name already exists.");
                return;
            }

            if (isDirectory)
                Directory.Move(oldPath, newPath);
            else
                File.Move(oldPath, newPath);

            RefreshFiles();
        }

        private void DeleteItem()
        {
            if (fileList.SelectedItems.Count == 0)
                return;

            string selectedPath = fileList.SelectedItems[0].Tag.ToString();

            DialogResult answer = MessageBox.Show(
                "Move this item to the Recycle Bin?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                string name = Path.GetFileName(selectedPath);
                string destination = Path.Combine(
                    recycleBinPath,
                    DateTime.Now.Ticks + "_" + name);

                if (Directory.Exists(selectedPath))
                    Directory.Move(selectedPath, destination);
                else
                    File.Move(selectedPath, destination);

                RefreshFiles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete item: " + ex.Message);
            }
        }

        private void OpenSelected()
        {
            if (fileList.SelectedItems.Count == 0)
                return;

            string selectedPath = fileList.SelectedItems[0].Tag.ToString();

            if (Directory.Exists(selectedPath))
            {
                currentPath = selectedPath;
                RefreshFiles();
                return;
            }

            if (File.Exists(selectedPath) &&
                Path.GetExtension(selectedPath).Equals(
                    ".txt", StringComparison.OrdinalIgnoreCase))
            {
                openTextFile?.Invoke(selectedPath);
            }
            else
            {
                MessageBox.Show("MiniOS cannot open this file type yet.");
            }
        }

        private bool IsValidName(string name)
        {
            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                name == "." || name == "..")
            {
                MessageBox.Show("Please enter a valid name.");
                return false;
            }

            return true;
        }

        private string AskForName(
            string title, string message, string defaultValue = "")
        {
            using Form prompt = new Form
            {
                Text = title,
                Size = new Size(350, 155),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label label = new Label
            {
                Text = message,
                Location = new Point(12, 12),
                AutoSize = true
            };

            TextBox input = new TextBox
            {
                Text = defaultValue,
                Location = new Point(12, 38),
                Width = 310
            };

            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(160, 75)
            };

            Button cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(245, 75)
            };

            prompt.Controls.AddRange(
                new Control[] { label, input, ok, cancel });

            prompt.AcceptButton = ok;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog(this) == DialogResult.OK
                ? input.Text.Trim()
                : null;
        }
    }
}
