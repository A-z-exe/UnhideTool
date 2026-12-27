using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace UnhideTool
{
    /// <summary>Writes report.txt and files.csv next to the recovered files.</summary>
    internal static class RecoveryReport
    {
        public static void Write(RecoveryResult result, RecoverySource source, RecoveryOptions options)
        {
            string dir = result.OutputDirectory;
            Directory.CreateDirectory(dir);

            string reportPath = UniqueFree(dir, "recovery-report.txt");
            string csvPath = UniqueFree(dir, "recovery-files.csv");
            result.ReportPath = reportPath;
            result.SummaryPath = csvPath;

            UTF8Encoding utf8 = new UTF8Encoding(false);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Unhide Tool " + L10n.AppVersion + " — Recovery report");
            sb.AppendLine("Generated : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            sb.AppendLine("Source    : " + source.DisplayName + (source.IsRaw ? " (raw volume)" : " (image file)"));
            sb.AppendLine("Source sz : " + source.Size.ToString("N0", CultureInfo.InvariantCulture) + " bytes");
            sb.AppendLine("Output    : " + dir);
            sb.AppendLine("Mode      : " + (options.IncludeImages ? "photos " : "") + (options.IncludeVideos ? "videos" : "") +
                          (options.OrganizeByDate ? " | date folders" : " | flat") +
                          (options.SkipDuplicates ? " | de-duplicate" : ""));
            sb.AppendLine("Elapsed   : " + result.Elapsed.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture));
            sb.AppendLine("Cancelled : " + (result.Cancelled ? "yes" : "no"));
            sb.AppendLine();
            sb.AppendLine("Scanned bytes      : " + result.BytesScanned.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine("Candidates found   : " + result.CandidatesFound.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine("Candidates rejected: " + result.CandidatesRejected.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine("Nested (skipped)   : " + result.Nested.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine("Recovered          : " + result.Recovered.Count.ToString("N0", CultureInfo.InvariantCulture) +
                          " (" + result.BytesRecovered.ToString("N0", CultureInfo.InvariantCulture) + " bytes)");
            sb.AppendLine("Duplicates skipped : " + result.Duplicates.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine("Failed             : " + result.Failed.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.AppendLine();
            sb.AppendLine("Nothing was written to the source. Recovery only reads the source device or image.");
            if (result.Errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Errors (" + result.Errors.Count + "):");
                for (int i = 0; i < result.Errors.Count; i++) sb.AppendLine("  " + result.Errors[i]);
            }
            File.WriteAllText(reportPath, sb.ToString(), utf8);

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("status,path,ext,size_bytes,offset,offset_hex,date,width,height,sha256,reason");
            AppendRows(csv, result.Recovered, false);
            AppendRows(csv, result.Duplicates, true);
            AppendRows(csv, result.Failed, true);
            AppendRows(csv, result.Nested, true);
            File.WriteAllText(csvPath, csv.ToString(), utf8);
        }

        private static void AppendRows(StringBuilder csv, List<RecoveredItem> items, bool includeReason)
        {
            for (int i = 0; i < items.Count; i++)
            {
                RecoveredItem it = items[i];
                csv.Append(Csv(it.Status)).Append(',');
                csv.Append(Csv(it.RelativePath)).Append(',');
                csv.Append(Csv(it.Ext)).Append(',');
                csv.Append(it.Length.ToString(CultureInfo.InvariantCulture)).Append(',');
                csv.Append(it.Offset.ToString(CultureInfo.InvariantCulture)).Append(',');
                csv.Append("0x").Append(it.Offset.ToString("X", CultureInfo.InvariantCulture)).Append(',');
                csv.Append(Csv(it.Date.HasValue ? it.Date.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : "")).Append(',');
                csv.Append(it.Width > 0 ? it.Width.ToString(CultureInfo.InvariantCulture) : "").Append(',');
                csv.Append(it.Height > 0 ? it.Height.ToString(CultureInfo.InvariantCulture) : "").Append(',');
                csv.Append(Csv(it.Sha256)).Append(',');
                csv.Append(Csv(includeReason ? it.Reason : "")).AppendLine();
            }
        }

        private static string Csv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            bool need = s.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) >= 0;
            if (!need) return s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        private static string UniqueFree(string dir, string name)
        {
            string baseName = Path.GetFileNameWithoutExtension(name);
            string ext = Path.GetExtension(name);
            for (int n = 0; n < 10000; n++)
            {
                string candidate = Path.Combine(dir, n == 0 ? name : baseName + "_" + n.ToString(CultureInfo.InvariantCulture) + ext);
                if (!File.Exists(candidate)) return candidate;
            }
            return Path.Combine(dir, baseName + "_" + DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture) + ext);
        }
    }
}
