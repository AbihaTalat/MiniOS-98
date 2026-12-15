using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public enum PowerAction
    {
        Cancel,
        ShutDown,
        Restart,
        LogOff
    }

    public class ShutdownDialog : Form
    {
        public PowerAction SelectedAction { get; private set; } = PowerAction.Cancel;

        public ShutdownDialog()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(370, 215);
            BackColor = Theme.WindowGrey;
            ShowInTaskbar = false;

            Panel titleBar = new Panel
            {
                Location = new Point(4, 4),
                Size = new Size(Width - 8, 26)
            };
            titleBar.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    titleBar.ClientRectangle, Theme.DarkBlue, Theme.PinkTitle, LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, titleBar.ClientRectangle);
            };

            Label titleLbl = new Label
            {
                Text = "Shut Down MiniOS",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = Theme.TitleFont,
                AutoSize = true,
                Location = new Point(8, 5)
            };
            titleBar.Controls.Add(titleLbl);

            Label prompt = new Label
            {
                Text = "What do you want MiniOS to do?",
                Font = new Font("Tahoma", 9.5f, FontStyle.Bold),
                Location = new Point(22, 46),
                AutoSize = true
            };

            RadioButton rbShutdown = new RadioButton
            {
                Text = "Shut down MiniOS",
                Font = Theme.MainFont,
                Location = new Point(32, 78),
                AutoSize = true,
                Checked = true
            };

            RadioButton rbRestart = new RadioButton
            {
                Text = "Restart MiniOS (reboot to startup screen)",
                Font = Theme.MainFont,
                Location = new Point(32, 105),
                AutoSize = true
            };

            RadioButton rbLogOff = new RadioButton
            {
                Text = $"Log off {Theme.CurrentUser} (return to login)",
                Font = Theme.MainFont,
                Location = new Point(32, 132),
                AutoSize = true
            };

            RetroButton okBtn = new RetroButton(pastel: true)
            {
                Text = "OK",
                Size = new Size(88, 30),
                Location = new Point(166, 168),
                Font = new Font("Tahoma", 9, FontStyle.Bold)
            };
            okBtn.Click += (s, e) =>
            {
                SelectedAction = rbShutdown.Checked ? PowerAction.ShutDown
                               : rbRestart.Checked ? PowerAction.Restart
                               : PowerAction.LogOff;
                DialogResult = DialogResult.OK;
                Close();
            };

            RetroButton cancelBtn = new RetroButton(pastel: false)
            {
                Text = "Cancel",
                Size = new Size(88, 30),
                Location = new Point(262, 168)
            };
            cancelBtn.Click += (s, e) =>
            {
                SelectedAction = PowerAction.Cancel;
                DialogResult = DialogResult.Cancel;
                Close();
            };

            AcceptButton = okBtn;
            CancelButton = cancelBtn;

            Controls.AddRange(new Control[]
            {
                titleBar, prompt, rbShutdown, rbRestart, rbLogOff, okBtn, cancelBtn
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RetroUI.DrawBevel(e.Graphics, ClientRectangle, raised: true);
        }
    }
}