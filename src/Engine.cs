using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace UnhideTool
{
    /// <summary>Outcome of a scan.</summary>
    public sealed class ScanResult
    {
        public List<string> Items = new List<string>();
        public List<string> Errors = new List<string>();
        public long Scanned;
    }

    /// <summary>
    /// Core logic shared by the UI. Only file attributes are touched:
    /// nothing is ever deleted, moved or rewritten.
    /// </summary>
    public static class Engine
    {
        public static readonly string[] SkipRootDirs = { "System Volume Information", "$RECYCLE.BIN", ".Trashes" };

        private const string LongPrefix = @"\\?\";

        public static string Pfx(string path)
        {
            if (path.Length >= 240 && !path.StartsWith(LongPrefix, StringComparison.Ordinal))
                return LongPrefix + path;
            return path;
        }

        public static string UnPfx(string path)
        {
            if (path.StartsWith(LongPrefix, StringComparison.Ordinal)) return path.Substring(LongPrefix.Length);
            return path;
        }

        public static bool IsSkippedItem(string name, bool includeAll)
        {
            if (includeAll) return false;
            if (string.Equals(name, "desktop.ini", StringComparison.OrdinalIgnoreCase)) return true;
            if (name.StartsWith(".temp-", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static bool IsSkipRootDir(string name)
        {
            for (int i = 0; i < SkipRootDirs.Length; i++)
                if (string.Equals(SkipRootDirs[i], name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static FileAttributes Attr(string path)
        {
            try { return File.GetAttributes(Pfx(path)); }
            catch { return 0; }
        }

        /// <summary>H = hidden, S = system, D = directory, A = archive.</summary>
        public static string AttrCode(FileAttributes a)
        {
            StringBuilder sb = new StringBuilder(4);
            sb.Append((a & FileAttributes.Hidden) != 0 ? 'H' : '-');
            sb.Append((a & FileAttributes.System) != 0 ? 'S' : '-');
            sb.Append((a & FileAttributes.Directory) != 0 ? 'D' : '-');
            sb.Append((a & FileAttributes.Archive) != 0 ? 'A' : '-');
            return sb.ToString();
        }

        public static string DescribeDrive(string root)
        {
            try
            {
                DriveInfo d = new DriveInfo(root);
                string label = "";
                try { label = d.VolumeLabel; } catch { }
                if (label.Length == 0) label = "-";
                double gb = d.TotalSize / 1073741824.0;
                return string.Format("{0}  |  {1}  |  {2:0.#} GB", label, d.DriveFormat, gb);
            }
            catch { return ""; }
        }

        public static string NormalizeRoot(string drive)
        {
            if (drive == null) return null;
            drive = drive.Trim().Trim('"');
            if (drive.Length == 0) return null;
            if (drive.Length == 1 && char.IsLetter(drive[0])) drive = drive + ":";
            if (!drive.EndsWith("\\")) drive = drive + "\\";
            try
            {
                DriveInfo d = new DriveInfo(drive);
                if (!d.IsReady) return null;
                return d.RootDirectory.FullName;
            }
            catch { return null; }
        }

        /// <summary>
        /// Recursively collects hidden entries. Never changes anything.
        /// Reports progress (found, scanned, current) if a worker is supplied.
        /// </summary>
        public static ScanResult Scan(string root, bool includeAll, BackgroundWorker worker)
        {
            ScanResult result = new ScanResult();
            Stack<string> stack = new Stack<string>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                if (worker != null && worker.CancellationPending)
                    throw new OperationCanceledException();

                string dir = stack.Pop();
                string[] entries;
                try { entries = Directory.GetFileSystemEntries(Pfx(dir)); }
                catch (Exception ex)
                {
                    if (result.Errors.Count < 1000) result.Errors.Add(dir + " :: " + ex.Message);
                    continue;
                }

                for (int i = 0; i < entries.Length; i++)
                {
                    string path = UnPfx(entries[i]);
                    result.Scanned++;

                    FileAttributes at;
                    try { at = File.GetAttributes(Pfx(path)); }
                    catch { continue; }

                    bool isDir = (at & FileAttributes.Directory) != 0;
                    string name = Path.GetFileName(path);

                    if (isDir && !includeAll && SameDir(dir, root) && IsSkipRootDir(name))
                        continue;

                    if ((at & FileAttributes.Hidden) != 0 && !IsSkippedItem(name, includeAll))
                    {
                        result.Items.Add(path);
                        if (worker != null && result.Items.Count % 25 == 0)
                            worker.ReportProgress(0, new object[] { result.Items.Count, result.Scanned, path });
                    }

                    if (isDir && (at & FileAttributes.ReparsePoint) == 0)
                        stack.Push(path);
                }

                if (worker != null && result.Scanned % 2000 == 0)
                    worker.ReportProgress(0, new object[] { result.Items.Count, result.Scanned, dir });
            }

            return result;
        }

        private static bool SameDir(string a, string b)
        {
            return string.Equals(TrimSlash(a), TrimSlash(b), StringComparison.OrdinalIgnoreCase);
        }

        private static string TrimSlash(string p)
        {
            if (p.Length > 3 && (p[p.Length - 1] == '\\' || p[p.Length - 1] == '/')) return p.Substring(0, p.Length - 1);
            return p;
        }

        /// <summary>Writes the previous attributes to %TEMP%\UnhideTool\backup-*.txt. Returns null on failure.</summary>
        public static string WriteBackup(string root, List<string> items)
        {
            try
            {
                string folder = Path.Combine(Path.GetTempPath(), "UnhideTool");
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, "backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# Unhide Tool backup");
                sb.AppendLine("# drive: " + root);
                sb.AppendLine("# date : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                sb.AppendLine("# format: attributes<TAB>path");
                for (int i = 0; i < items.Count; i++)
                    sb.AppendLine(Attr(items[i]).ToString() + "\t" + items[i]);
                File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
                return file;
            }
            catch { return null; }
        }

        /// <summary>Clears Hidden + System. Returns the number of successes.</summary>
        public static int Apply(List<string> items, out int failed, Action<string, Exception> onError)
        {
            int ok = 0;
            failed = 0;
            for (int i = 0; i < items.Count; i++)
            {
                string path = items[i];
                try
                {
                    FileAttributes at = File.GetAttributes(Pfx(path));
                    File.SetAttributes(Pfx(path), at & ~(FileAttributes.Hidden | FileAttributes.System));
                    ok++;
                }
                catch (Exception ex)
                {
                    failed++;
                    if (onError != null) onError(path, ex);
                }
            }
            return ok;
        }
    }
}
