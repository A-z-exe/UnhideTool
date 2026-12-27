using System;
using System.Windows.Forms;

namespace UnhideTool
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // defaults first (OS culture + Windows app theme), then command line
            Settings.Load();

            string drive = null;
            bool aboutOnly = false;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (string.IsNullOrEmpty(a)) continue;

                if (a.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
                {
                    Settings.Language = L10n.FromCode(a.Substring("--lang=".Length));
                }
                else if (a.StartsWith("--theme=", StringComparison.OrdinalIgnoreCase))
                {
                    Settings.Theme = a.Substring("--theme=".Length).Equals("dark", StringComparison.OrdinalIgnoreCase)
                        ? ThemeMode.Dark : ThemeMode.Light;
                }
                else if (a.Equals("--dark", StringComparison.OrdinalIgnoreCase)) Settings.Theme = ThemeMode.Dark;
                else if (a.Equals("--light", StringComparison.OrdinalIgnoreCase)) Settings.Theme = ThemeMode.Light;
                else if (a.Equals("--about", StringComparison.OrdinalIgnoreCase)) aboutOnly = true;
                else if (a.Equals("--help", StringComparison.OrdinalIgnoreCase) || a.Equals("/?", StringComparison.OrdinalIgnoreCase))
                {
                    ShowHelp();
                    return;
                }
                else if (!a.StartsWith("-", StringComparison.Ordinal))
                {
                    drive = a;
                }
            }

            L10n.Current = Settings.Language;

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show(e.Exception.Message, L10n.AppName + " — Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                if (aboutOnly) Application.Run(new AboutForm());
                else Application.Run(new MainForm(drive));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, L10n.AppName + " — Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ShowHelp()
        {
            string text =
                L10n.AppName + " " + L10n.AppVersion + Environment.NewLine + Environment.NewLine +
                "UnhideTool.exe [drive] [--lang=fa|en|de] [--theme=light|dark]" + Environment.NewLine + Environment.NewLine +
                "  drive          Root to preselect, e.g.  J:  or  \"J:\\\"" + Environment.NewLine +
                "  --lang=fa      Persian UI (also en, de)" + Environment.NewLine +
                "  --theme=dark   Start with the dark theme (also light)" + Environment.NewLine +
                "  --about        Open the About dialog only" + Environment.NewLine + Environment.NewLine +
                "Shortcuts: Ctrl+1/2/3 language  ·  Ctrl+L/Ctrl+D theme  ·  Ctrl+R recovery  ·  F1 about";
            MessageBox.Show(text, L10n.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
