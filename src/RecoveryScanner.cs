using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace UnhideTool
{
    internal sealed class RecoveryCandidate
    {
        public long Offset;
        public long Length;
        public string Ext = "";
        public bool IsImage;
        public bool DecodeValidated;
        public DateTime? Date;
        public int Width;
        public int Height;
        public long End { get { return Offset + Length; } }
    }

    /// <summary>Parallel, read-only signature scanner / carver.</summary>
    internal static class RecoveryScanner
    {
        private const int Overlap = 64;

        private sealed class ScanContext
        {
            public RecoverySource Source;
            public RecoveryOptions Options;
            public List<RecoveryCandidate> Candidates = new List<RecoveryCandidate>();
            public object Gate = new object();
            public int NextChunk;
            public int TotalChunks;
            public int ChunkSize;
            public long TotalSize;
            public long BytesDone;
            public int ChunksDone;
            public int CandidatesFound;
            public int Rejected;
            public int LastTick;
            public Exception Fatal;
            public List<string> Errors = new List<string>();
            public Func<bool> IsCancelled;
            public Action<RecoveryProgress> Progress;

            public bool Cancel()
            {
                if (Fatal != null) return true;
                return IsCancelled != null && IsCancelled();
            }
        }

        public static List<RecoveryCandidate> Scan(RecoverySource source, RecoveryOptions options,
            Action<RecoveryProgress> progress, Func<bool> isCancelled,
            out int rejected, out long bytesScanned, out List<string> errors)
        {
            ScanContext ctx = new ScanContext();
            ctx.Source = source;
            ctx.Options = options;
            ctx.TotalSize = source.Size;
            ctx.ChunkSize = Math.Max(1024 * 1024, options.ChunkSize);
            ctx.TotalChunks = (int)((source.Size + ctx.ChunkSize - 1) / ctx.ChunkSize);
            ctx.IsCancelled = isCancelled;
            ctx.Progress = progress;

            int workers = Math.Max(1, Math.Min(Math.Max(1, options.Workers), Math.Max(1, ctx.TotalChunks)));
            Thread[] threads = new Thread[workers];
            for (int w = 0; w < workers; w++)
            {
                Thread t = new Thread(WorkerLoop);
                t.IsBackground = true;
                t.Name = "RecoveryScan-" + w;
                threads[w] = t;
                t.Start(ctx);
            }
            for (int w = 0; w < workers; w++) threads[w].Join();

            if (isCancelled != null && isCancelled()) throw new OperationCanceledException();
            if (ctx.Fatal != null)
            {
                throw new IOException("Scan failed: " + ctx.Fatal.Message, ctx.Fatal);
            }

            List<RecoveryCandidate> list = new List<RecoveryCandidate>(ctx.Candidates);
            list.Sort(delegate(RecoveryCandidate a, RecoveryCandidate b)
            {
                int c = a.Offset.CompareTo(b.Offset);
                if (c != 0) return c;
                return b.Length.CompareTo(a.Length);
            });
            rejected = ctx.Rejected;
            bytesScanned = Interlocked.Read(ref ctx.BytesDone);
            errors = ctx.Errors;
            return list;
        }

        private static void WorkerLoop(object state)
        {
            ScanContext ctx = (ScanContext)state;
            IByteReader reader = null;
            try
            {
                reader = ctx.Source.CreateReader();
                while (true)
                {
                    if (ctx.Cancel()) return;
                    int idx = Interlocked.Increment(ref ctx.NextChunk) - 1;
                    if (idx >= ctx.TotalChunks) return;

                    long start = (long)idx * ctx.ChunkSize;
                    long end = Math.Min(ctx.TotalSize, start + ctx.ChunkSize);
                    int scanLen = (int)(end - start);
                    int readLen = (int)Math.Min((long)scanLen + Overlap, ctx.TotalSize - start);
                    byte[] buf = reader.ReadAt(start, readLen);
                    if (buf.Length < scanLen) scanLen = buf.Length;
                    if (scanLen > 0) ScanBuffer(ctx, reader, buf, scanLen, start);
                    Interlocked.Add(ref ctx.BytesDone, scanLen);
                    Interlocked.Increment(ref ctx.ChunksDone);
                    Report(ctx, false);
                }
            }
            catch (Exception ex)
            {
                lock (ctx.Gate)
                {
                    if (ctx.Fatal == null) ctx.Fatal = ex;
                    if (ctx.Errors.Count < 100) ctx.Errors.Add("Scan: " + ex.Message);
                }
            }
            finally
            {
                if (reader != null) reader.Dispose();
            }
        }

        private static void Report(ScanContext ctx, bool force)
        {
            if (ctx.Progress == null) return;
            int now = Environment.TickCount;
            if (!force && unchecked(now - ctx.LastTick) < 120) return;
            ctx.LastTick = now;
            RecoveryProgress p = new RecoveryProgress();
            p.Stage = "scanning";
            p.BytesDone = Interlocked.Read(ref ctx.BytesDone);
            p.BytesTotal = ctx.TotalSize;
            p.FilesFound = ctx.CandidatesFound;
            ctx.Progress(p);
        }

        private static void ScanBuffer(ScanContext ctx, IByteReader reader, byte[] buf, int scanLen, long baseOffset)
        {
            bool images = ctx.Options.IncludeImages;
            bool videos = ctx.Options.IncludeVideos;
            int i = 0;
            while (i < scanLen)
            {
                if (ctx.Cancel()) return;
                byte c = buf[i];
                RecoveryCandidate cand = null;
                bool attempted = false;

                if (images && c == 0xFF && i + 2 < buf.Length && buf[i + 1] == 0xD8 && buf[i + 2] == 0xFF)
                {
                    attempted = true;
                    cand = CarveStill(ctx, reader, baseOffset + i, "jpg");
                }
                else if (images && c == 0x89 && i + 8 <= buf.Length && RecoveryParsers.IsPngSig(buf, i))
                {
                    attempted = true;
                    cand = CarveStill(ctx, reader, baseOffset + i, "png");
                }
                else if (images && c == (byte)'G' && RecoveryParsers.IsGifSig(buf, i))
                {
                    attempted = true;
                    cand = CarveStill(ctx, reader, baseOffset + i, "gif");
                }
                else if (images && c == (byte)'B' && i + 2 <= buf.Length && buf[i + 1] == (byte)'M')
                {
                    if (i + 54 <= buf.Length && RecoveryParsers.LooksLikeBmp(buf, i))
                    {
                        attempted = true;
                        cand = CarveStill(ctx, reader, baseOffset + i, "bmp");
                    }
                }
                else if ((images || videos) && c == (byte)'R' && i + 12 <= buf.Length && RecoveryParsers.IsRiffSig(buf, i))
                {
                    attempted = true;
                    cand = CarveRiff(ctx, reader, baseOffset + i);
                }
                else if ((images || videos) && i + 8 <= buf.Length && RecoveryParsers.LooksLikeMp4(buf, i))
                {
                    if (videos)
                    {
                        attempted = true;
                        cand = CarveMp4(ctx, reader, baseOffset + i);
                    }
                }

                if (cand != null)
                {
                    lock (ctx.Gate) ctx.Candidates.Add(cand);
                    Interlocked.Increment(ref ctx.CandidatesFound);
                    long rest = scanLen - i;
                    int skip = (int)Math.Min(cand.Length, rest);
                    if (skip < 1) skip = 1;
                    i += skip;
                    continue;
                }
                if (attempted) Interlocked.Increment(ref ctx.Rejected);
                i++;
            }
        }

        private static RecoveryCandidate CarveStill(ScanContext ctx, IByteReader reader, long absStart, string format)
        {
            long avail = ctx.TotalSize - absStart;
            if (avail < 16) return null;
            SeqReader sr = new SeqReader(reader.ReadAt, absStart, ctx.TotalSize);
            int len;
            if (format == "jpg") len = RecoveryParsers.ParseJpeg(sr);
            else if (format == "png") len = RecoveryParsers.ParsePng(sr);
            else if (format == "gif") len = RecoveryParsers.ParseGif(sr);
            else len = RecoveryParsers.ParseBmp(sr);
            if (len <= 0 || len > avail || len > RecoveryParsers.MaxImage) return null;

            byte[] data = reader.ReadAt(absStart, len);
            if (data.Length != len) return null;
            ImageCheckResult check = RecoveryImage.Validate(data);
            if (!check.Ok) return null;

            RecoveryCandidate cand = new RecoveryCandidate();
            cand.Offset = absStart;
            cand.Length = len;
            cand.Ext = format;
            cand.IsImage = true;
            cand.DecodeValidated = true;
            cand.Date = check.Date;
            cand.Width = check.Width;
            cand.Height = check.Height;
            return cand;
        }

        private static RecoveryCandidate CarveRiff(ScanContext ctx, IByteReader reader, long absStart)
        {
            long avail = ctx.TotalSize - absStart;
            if (avail < 20) return null;
            SeqReader sr = new SeqReader(reader.ReadAt, absStart, ctx.TotalSize);
            RiffInfo info = RecoveryParsers.ParseRiff(sr);
            if (info == null || info.Length < 12 || info.Length > avail) return null;
            bool isWebp = info.Ext == "webp";
            if (isWebp && !ctx.Options.IncludeImages) return null;
            if (!isWebp && !ctx.Options.IncludeVideos) return null;
            RecoveryCandidate cand = new RecoveryCandidate();
            cand.Offset = absStart;
            cand.Length = info.Length;
            cand.Ext = info.Ext;
            cand.IsImage = isWebp;
            cand.DecodeValidated = false;
            return cand;
        }

        private static RecoveryCandidate CarveMp4(ScanContext ctx, IByteReader reader, long absStart)
        {
            long avail = ctx.TotalSize - absStart;
            if (avail < 16) return null;
            Mp4Info info = RecoveryParsers.ParseMp4(reader.ReadAt, absStart, ctx.TotalSize);
            if (info == null || info.Length < 16 || info.Length > avail) return null;
            if (info.Ext == "heic" && !ctx.Options.IncludeImages) return null;
            if (info.Ext != "heic" && !ctx.Options.IncludeVideos) return null;
            RecoveryCandidate cand = new RecoveryCandidate();
            cand.Offset = absStart;
            cand.Length = info.Length;
            cand.Ext = info.Ext;
            cand.IsImage = info.Ext == "heic";
            cand.DecodeValidated = false;
            cand.Date = info.Date;
            return cand;
        }
    }
}
