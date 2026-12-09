using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace UnhideTool
{
    /// <summary>
    /// Persists the two user preferences (language and theme) in
    /// %APPDATA%\UnhideTool\settings.ini. Fails silently: defaults are fine.
    /// </summary>
    internal static class Settings
    {
        public static Lang Language = Lang.En;
        public static ThemeMode Theme = ThemeMode.Light;

        private static bool _loaded;

        private static string Folder
        {
            get
            {
                string b = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                if (string.IsNullOrEmpty(b)) b = Path.GetTempPath();
                return Path.Combine(b, "UnhideTool");
            }
        }

        private static string FilePath { get { return Path.Combine(Folder, "settings.ini"); } }

        public static void Load()
        {
            if (_loaded) return;
            _loaded = true;

            Language = L10n.DetectFromOs();
            Theme = DetectOsTheme();

            try
            {
                if (!File.Exists(FilePath)) return;
                string[] lines = File.ReadAllLines(FilePath);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string value = line.Substring(eq + 1).Trim();
                    if (key == "language") Language = L10n.FromCode(value);
                    else if (key == "theme") Theme = value.Equals("dark", StringComparison.OrdinalIgnoreCase) ? ThemeMode.Dark : ThemeMode.Light;
                }
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string body =
                    "language=" + L10n.CodeOf(Language) + Environment.NewLine +
                    "theme=" + (Theme == ThemeMode.Dark ? "dark" : "light") + Environment.NewLine;
                File.WriteAllText(FilePath, body);
            }
            catch { }
        }

        /// <summary>Windows 10/11 "app mode" preference: 0 = dark, 1 = light.</summary>
        private static ThemeMode DetectOsTheme()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AppsUseLightTheme");
                        if (v is int && (int)v == 0) return ThemeMode.Dark;
                    }
                }
            }
            catch { }
            return ThemeMode.Light;
        }
    }
}
