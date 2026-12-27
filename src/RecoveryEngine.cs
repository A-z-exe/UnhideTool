using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace UnhideTool
{
    /// <summary>
    /// Read-only recovery pipeline: parallel carving, nested-file filtering,
    /// validation, SHA-256 de-duplication, date organisation and reporting.
    /// Nothing is ever written to the source.
    /// </summary>
    public static class RecoveryEngine
    {
        public static void ValidateOutput(RecoverySource source, string outputDir)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (string.IsNullOrEmpty(outputDir) || outputDir.Trim().Length == 0)
                throw new ArgumentException("Choose an output folder.");
            string outFull = Path.GetFullPath(outputDir.Trim());
            if (source.IsRaw && !string.IsNullOrEmpty(source.DriveRoot))
            {
                string root = Path.GetPathRoot(outFull);
                if (!string.IsNullOrEmpty(root) &&
                    string.Equals(root, source.DriveRoot, StringComparison.OrdinalIgnoreCase))
                {
                    throw new RecoveryOutputConflictException(
                        "The output folder must not be on the same drive as the raw source.");
                }
            }
        }

        public static RecoveryResult Run(RecoverySource source, string outputDir, RecoveryOptions options,
            Action<RecoveryProgress> progress, Func<bool> isCancelled)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (options == null) options = new RecoveryOptions();
            if (isCancelled == null) isCancelled = delegate { return false; };
            if (!options.IncludeImages && !options.IncludeVideos)
                throw new ArgumentException("Enable at least one file type (photos or videos).");
            if (string.IsNullOrEmpty(outputDir) || outputDir.Trim().Length == 0)
                throw new ArgumentException("Choose an output folder.");
            string outFull = Path.GetFullPath(outputDir.Trim());
            ValidateOutput(source, outFull);

            RecoveryResult result = new RecoveryResult();
            result.OutputDirectory = outFull;
            Stopwatch sw = Stopwatch.StartNew();

            Directory.CreateDirectory(outFull);
            Report(progress, "scanning", 0, source.Size, 0, 0, 0, 0, "", null);

            int rejected = 0;
            long scanned = 0;
            List<string> scanErrors = null;
            List<RecoveryCandidate> candidates;
            try
            {
                candidates = RecoveryScanner.Scan(source, options, progress, isCancelled, out rejected, out scanned, out scanErrors);
            }
            catch (OperationCanceledException)
            {
                result.Cancelled = true;
                result.Elapsed = sw.Elapsed;
                return result;
            }
            result.CandidatesFound = candidates.Count;
            result.CandidatesRejected = rejected;
            result.BytesScanned = scanned;
            if (scanErrors != null) result.Errors.AddRange(scanErrors);

            // Drop candidates that lie completely inside a larger accepted file
            // (for example EXIF thumbnails or previews inside a movie container).
            List<RecoveryCandidate> accepted = new List<RecoveryCandidate>();
            long maxEnd = -1;
            for (int i = 0; i < candidates.Count; i++)
            {
                RecoveryCandidate c = candidates[i];
                if (c.Offset < maxEnd && c.End <= maxEnd)
                {
                    RecoveredItem nested = BaseItem(c);
                    nested.Status = "nested";
                    nested.Reason = "inside a larger recovered file";
                    result.Nested.Add(nested);
                }
                else
                {
                    accepted.Add(c);
                    if (c.End > maxEnd) maxEnd = c.End;
                }
            }

            long totalProcBytes = 0;
            for (int i = 0; i < accepted.Count; i++) totalProcBytes += accepted[i].Length;
            long processedBytes = 0;
            long bytesRecovered = 0;
            Dictionary<string, string> seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            int lastReport = 0;

            if (accepted.Count > 0)
            {
                Report(progress, "recovering", 0, totalProcBytes, accepted.Count, 0, accepted.Count, 0, "", null);
                using (IByteReader reader = source.CreateReader())
                {
                    for (int i = 0; i < accepted.Count; i++)
                    {
                        if (isCancelled())
                        {
                            result.Cancelled = true;
                            break;
                        }
                        RecoveryCandidate c = accepted[i];
                        string relDir = RelativeDir(c, options);
                        RecoveredItem item;
                        try
                        {
                            item = ProcessOne(reader, c, outFull, relDir, options, seen, isCancelled);
                        }
                        catch (OperationCanceledException)
                        {
                            result.Cancelled = true;
                            break;
                        }
                        if (item.Status == "recovered")
                        {
                            result.Recovered.Add(item);
                            bytesRecovered += item.Length;
                        }
                        else if (item.Status == "duplicate")
                        {
                            result.Duplicates.Add(item);
                        }
                        else
                        {
                            result.Failed.Add(item);
                            if (result.Errors.Count < 500)
                                result.Errors.Add("f" + c.Offset.ToString(CultureInfo.InvariantCulture) + "." + c.Ext + ": " + item.Reason);
                        }
                        processedBytes += c.Length;

                        int now = Environment.TickCount;
                        bool last = (i + 1) >= accepted.Count;
                        if (last || unchecked(now - lastReport) >= 80)
                        {
                            lastReport = now;
                            Report(progress, "recovering", processedBytes, Math.Max(totalProcBytes, 1),
                                   result.CandidatesFound, i + 1, accepted.Count, bytesRecovered,
                                   string.IsNullOrEmpty(item.RelativePath) ? ("f" + c.Offset.ToString(CultureInfo.InvariantCulture) + "." + c.Ext) : item.RelativePath,
                                   null);
                        }
                    }
                }
            }

            result.BytesRecovered = bytesRecovered;
            result.Elapsed = sw.Elapsed;
            Report(progress, "finishing", processedBytes, Math.Max(totalProcBytes, 1),
                   result.CandidatesFound, accepted.Count - (result.Cancelled ? 1 : 0), accepted.Count,
                   bytesRecovered, "", null);

            try
            {
                RecoveryReport.Write(result, source, options);
            }
            catch (Exception ex)
            {
                result.Errors.Add("Report: " + ex.Message);
            }
            sw.Stop();
            result.Elapsed = sw.Elapsed;
            Report(progress, "finishing", processedBytes, Math.Max(totalProcBytes, 1),
                   result.CandidatesFound, accepted.Count, accepted.Count, bytesRecovered,
                   result.ReportPath, result.Cancelled ? "cancelled" : "done");
            return result;
        }

        private static RecoveredItem BaseItem(RecoveryCandidate c)
        {
            RecoveredItem it = new RecoveredItem();
            it.Offset = c.Offset;
            it.Length = c.Length;
            it.Ext = c.Ext;
            it.IsImage = c.IsImage;
            it.Date = c.Date;
            it.Width = c.Width;
            it.Height = c.Height;
            return it;
        }

        private static RecoveredItem FailedItem(RecoveryCandidate c, string reason)
        {
            RecoveredItem it = BaseItem(c);
            it.Status = "failed";
            it.Reason = reason ?? "";
            return it;
        }

        private static string RelativeDir(RecoveryCandidate c, RecoveryOptions options)
        {
            if (!options.OrganizeByDate) return "";
            if (c.Date.HasValue) return c.Date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return "_no_date";
        }

        private static string MakeTarget(string outputDir, string relDir, string baseName, string ext)
        {
            string dir = string.IsNullOrEmpty(relDir) ? outputDir : Path.Combine(outputDir, relDir);
            Directory.CreateDirectory(dir);
            for (int n = 0; n < 100000; n++)
            {
                string name = n == 0 ? baseName + "." + ext : baseName + "_" + n.ToString(CultureInfo.InvariantCulture) + "." + ext;
                string full = Path.Combine(dir, name);
                if (!File.Exists(full)) return full;
            }
            throw new IOException("Could not choose a free file name for " + baseName);
        }

        private static RecoveredItem ProcessOne(IByteReader reader, RecoveryCandidate c, string outputDir,
            string relDir, RecoveryOptions opts, Dictionary<string, string> seen, Func<bool> isCancelled)
        {
            string baseName = "f" + c.Offset.ToString(CultureInfo.InvariantCulture);

            if (c.DecodeValidated && c.Length <= int.MaxValue)
            {
                byte[] data = reader.ReadAt(c.Offset, (int)c.Length);
                if (data.Length != c.Length) return FailedItem(c, "unexpected end of source");
                string hash = HexHash(data);
                if (opts.SkipDuplicates && seen.ContainsKey(hash))
                {
                    RecoveredItem dup = BaseItem(c);
                    dup.Status = "duplicate";
                    dup.Sha256 = hash;
                    dup.Reason = "same content as " + seen[hash];
                    return dup;
                }
                string full = MakeTarget(outputDir, relDir, baseName, c.Ext);
                try
                {
                    File.WriteAllBytes(full, data);
                }
                catch (Exception ex)
                {
                    return FailedItem(c, ex.Message);
                }
                RecoveredItem it = BaseItem(c);
                it.Status = "recovered";
                it.Sha256 = hash;
                it.RelativePath = RelativeOf(outputDir, relDir, full);
                seen[hash] = it.RelativePath;
                return it;
            }

            string target = MakeTarget(outputDir, relDir, baseName, c.Ext);
            string relPath = RelativeOf(outputDir, relDir, target);
            FileStream fs = null;
            SHA256 sha = null;
            try
            {
                fs = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1024 * 1024);
                sha = SHA256.Create();
                byte[] buf = new byte[1024 * 1024];
                long pos = 0;
                while (pos < c.Length)
                {
                    if (isCancelled()) throw new OperationCanceledException();
                    int want = (int)Math.Min((long)buf.Length, c.Length - pos);
                    byte[] part = reader.ReadAt(c.Offset + pos, want);
                    if (part.Length != want) throw new IOException("unexpected end of source");
                    sha.TransformBlock(part, 0, part.Length, null, 0);
                    fs.Write(part, 0, part.Length);
                    pos += part.Length;
                }
                fs.Flush();
                fs.Dispose();
                fs = null;
                sha.TransformFinalBlock(new byte[0], 0, 0);
                string hash = HexBytes(sha.Hash);
                sha.Dispose();
                sha = null;

                if (opts.SkipDuplicates && seen.ContainsKey(hash))
                {
                    TryDelete(target);
                    RecoveredItem dup = BaseItem(c);
                    dup.Status = "duplicate";
                    dup.Sha256 = hash;
                    dup.Reason = "same content as " + seen[hash];
                    return dup;
                }
                RecoveredItem it = BaseItem(c);
                it.Status = "recovered";
                it.Sha256 = hash;
                it.RelativePath = relPath;
                seen[hash] = relPath;
                return it;
            }
            catch (OperationCanceledException)
            {
                DisposeQuiet(fs, sha);
                TryDelete(target);
                throw;
            }
            catch (Exception ex)
            {
                DisposeQuiet(fs, sha);
                TryDelete(target);
                return FailedItem(c, ex.Message);
            }
        }

        private static void DisposeQuiet(FileStream fs, SHA256 sha)
        {
            try { if (fs != null) fs.Dispose(); } catch { }
            try { if (sha != null) sha.Dispose(); } catch { }
        }

        private static string RelativeOf(string outputDir, string relDir, string full)
        {
            string name = Path.GetFileName(full);
            if (string.IsNullOrEmpty(relDir)) return name;
            return Path.Combine(relDir, name);
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }

        private static string HexHash(byte[] data)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return HexBytes(sha.ComputeHash(data));
            }
        }

        private static string HexBytes(byte[] hash)
        {
            if (hash == null) return "";
            System.Text.StringBuilder sb = new System.Text.StringBuilder(hash.Length * 2);
            for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        private static void Report(Action<RecoveryProgress> progress, string stage, long bytesDone, long bytesTotal,
            int filesFound, int filesDone, int filesTotal, long bytesRecovered, string current, string message)
        {
            if (progress == null) return;
            RecoveryProgress p = new RecoveryProgress();
            p.Stage = stage;
            p.BytesDone = bytesDone;
            p.BytesTotal = bytesTotal;
            p.FilesFound = filesFound;
            p.FilesDone = filesDone;
            p.FilesTotal = filesTotal;
            p.BytesRecovered = bytesRecovered;
            p.Current = current ?? "";
            p.Message = message ?? "";
            progress(p);
        }
    }
}
