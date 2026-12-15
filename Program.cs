using System;
using System.Windows.Forms;
using MiniOS.Components;

namespace MiniOS;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        bool skipBoot = false;

        while (true)
        {
            using LoginForm login = new LoginForm(skipBoot);
            if (login.ShowDialog() != DialogResult.OK)
                break;

            using Form1 desktop = new Form1();
            Application.Run(desktop);

            if (desktop.ExitAction == PowerAction.Restart)
            {
                skipBoot = false;
                continue;
            }

            if (desktop.ExitAction == PowerAction.LogOff)
            {
                skipBoot = true;
                continue;
            }

            break;
        }
    }
}