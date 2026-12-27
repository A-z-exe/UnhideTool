using System;
using System.Text;

namespace UnhideTool
{
    internal sealed class RiffInfo
    {
        public long Length;
        public string Ext = "";
    }

    internal sealed class Mp4Info
    {
        public long Length;
        public string Ext = "";
        public DateTime? Date;
    }

    /// <summary>
    /// Format-aware structure parsers. Each parser finds the exact logical end of
    /// one file, so embedded EXIF thumbnails and nested signatures are not carved
    /// as separate files.
    /// </summary>
    internal static class RecoveryParsers
    {
        public const long MaxImage = 256L * 1024 * 1024;
        public const long MaxVideo = 16L * 1024 * 1024 * 1024;
        private const int MaxSegment = 64 * 1024 * 1024;
        private static readonly byte[] PngSig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        public static int Le16(byte[] b, int i) { return b[i] | (b[i + 1] << 8); }
        public static long Le32(byte[] b, int i) { return (long)b[i] | ((long)b[i + 1] << 8) | ((long)b[i + 2] << 16) | ((long)b[i + 3] << 24); }
        public static long Be32(byte[] b, int i) { return ((long)b[i] << 24) | ((long)b[i + 1] << 16) | ((long)b[i + 2] << 8) | b[i + 3]; }
        public static ulong Be64(byte[] b, int i)
        {
            return ((ulong)Be32(b, i) << 32) | (ulong)Be32(b, i + 4);
        }

        public static bool IsPngSig(byte[] b, int i)
        {
            if (i + 8 > b.Length) return false;
            for (int k = 0; k < 8; k++) if (b[i + k] != PngSig[k]) return false;
            return true;
        }

        public static bool IsJpegSig(byte[] b, int i)
        {
            return i + 3 <= b.Length && b[i] == 0xFF && b[i + 1] == 0xD8 && b[i + 2] == 0xFF;
        }

        public static bool IsGifSig(byte[] b, int i)
        {
            if (i + 6 > b.Length) return false;
            return b[i] == (byte)'G' && b[i + 1] == (byte)'I' && b[i + 2] == (byte)'F' &&
                   b[i + 3] == (byte)'8' && (b[i + 4] == (byte)'7' || b[i + 4] == (byte)'9') && b[i + 5] == (byte)'a';
        }

        public static bool IsRiffSig(byte[] b, int i)
        {
            return i + 4 <= b.Length && b[i] == (byte)'R' && b[i + 1] == (byte)'I' && b[i + 2] == (byte)'F' && b[i + 3] == (byte)'F';
        }

        /// <summary>Cheap pre-filter so random "BM" bytes do not trigger thousands of parses.</summary>
        public static bool LooksLikeBmp(byte[] b, int i)
        {
            if (i + 54 > b.Length) return false;
            if (b[i] != (byte)'B' || b[i + 1] != (byte)'M') return false;
            if (b[i + 6] != 0 || b[i + 7] != 0 || b[i + 8] != 0 || b[i + 9] != 0) return false;
            long fileSize = Le32(b, i + 2);
            long dataOffset = Le32(b, i + 10);
            long dib = Le32(b, i + 14);
            if (dib != 12 && dib != 40 && dib != 52 && dib != 56 && dib != 64 && dib != 108 && dib != 124) return false;
            if (fileSize < dataOffset || dataOffset < 14 + dib || fileSize > MaxImage) return false;
            int planes, bpp, compression;
            if (dib == 12)
            {
                planes = Le16(b, i + 22);
                bpp = Le16(b, i + 24);
                compression = 0;
                if (Le16(b, i + 18) == 0 || Le16(b, i + 20) == 0) return false;
            }
            else
            {
                int width = (int)Le32(b, i + 18);
                int height = (int)Le32(b, i + 22);
                planes = Le16(b, i + 26);
                bpp = Le16(b, i + 28);
                compression = (int)Le32(b, i + 30);
                if (width <= 0 || height == 0) return false;
            }
            if (planes != 1) return false;
            if (bpp != 1 && bpp != 4 && bpp != 8 && bpp != 16 && bpp != 24 && bpp != 32) return false;
            if (compression < 0 || compression > 5) return false;
            return true;
        }

        /// <summary>Returns the exact JPEG length including EOI, or -1 if invalid.</summary>
        public static int ParseJpeg(SeqReader sr)
        {
            if (sr.Read(2) == null) return -1;
            sr.Seek(0);
            byte[] so = sr.Read(2);
            if (so == null || so[0] != 0xFF || so[1] != 0xD8) return -1;
            int code = -1;
            long limit = sr.Limit - sr.Start;
            while (true)
            {
                if (code < 0)
                {
                    int b = sr.ReadU8();
                    if (b != 0xFF) return -1;
                    int m = sr.ReadU8();
                    while (m == 0xFF) m = sr.ReadU8();
                    if (m < 0) return -1;
                    code = m;
                }
                if (code == 0xD9) return sr.Tell() > MaxImage ? -1 : (int)sr.Tell();
                if (code == 0x01 || (code >= 0xD0 && code <= 0xD7)) { code = -1; continue; }
                if (code == 0x00 || code == 0xD8 || code == 0xFF) return -1;
                byte[] lb = sr.Read(2);
                if (lb == null) return -1;
                int length = (lb[0] << 8) | lb[1];
                if (length < 2) return -1;
                int payload = length - 2;
                if (code == 0xDA)
                {
                    if (!sr.Skip(payload)) return -1;
                    while (true)
                    {
                        int b = sr.ReadU8();
                        if (b < 0) return -1;
                        if (b != 0xFF) continue;
                        int nxt = sr.ReadU8();
                        while (nxt == 0xFF) nxt = sr.ReadU8();
                        if (nxt < 0) return -1;
                        if (nxt == 0x00 || (nxt >= 0xD0 && nxt <= 0xD7)) continue;
                        if (nxt == 0xD9) { long t = sr.Tell(); return t > MaxImage ? -1 : (int)t; }
                        code = nxt;
                        break;
                    }
                    continue;
                }
                if (!sr.Skip(payload)) return -1;
                code = -1;
                if (sr.Tell() > limit) return -1;
            }
        }

        public static int ParsePng(SeqReader sr)
        {
            byte[] sig = sr.Read(8);
            if (sig == null || !IsPngSig(sig, 0)) return -1;
            bool sawIhdr = false, sawIdat = false;
            while (true)
            {
                byte[] hdr = sr.Read(8);
                if (hdr == null) return -1;
                long len = Be32(hdr, 0);
                if (len > MaxSegment) return -1;
                for (int k = 4; k < 8; k++)
                    if (!((hdr[k] >= 65 && hdr[k] <= 90) || (hdr[k] >= 97 && hdr[k] <= 122))) return -1;
                string type = Encoding.ASCII.GetString(hdr, 4, 4);
                if (!sawIhdr)
                {
                    if (type != "IHDR" || len != 13) return -1;
                    sawIhdr = true;
                }
                if (type == "IDAT") sawIdat = true;
                if (!sr.Skip(len + 4)) return -1;
                if (type == "IEND")
                {
                    if (len != 0 || !sawIdat) return -1;
                    long t = sr.Tell();
                    return t > MaxImage ? -1 : (int)t;
                }
                if (sr.Tell() > MaxImage) return -1;
            }
        }

        public static int ParseGif(SeqReader sr)
        {
            byte[] hdr = sr.Read(6);
            if (hdr == null || !IsGifSig(hdr, 0)) return -1;
            byte[] lsd = sr.Read(7);
            if (lsd == null) return -1;
            int packed = lsd[4];
            if ((packed & 0x80) != 0)
            {
                if (!sr.Skip(3L * (1 << ((packed & 7) + 1)))) return -1;
            }
            while (true)
            {
                int b = sr.ReadU8();
                if (b < 0) return -1;
                if (b == 0x3B) { long t = sr.Tell(); return t > MaxImage ? -1 : (int)t; }
                if (b == 0x21)
                {
                    if (sr.ReadU8() < 0) return -1;
                    while (true)
                    {
                        int n = sr.ReadU8();
                        if (n < 0) return -1;
                        if (n == 0) break;
                        if (!sr.Skip(n)) return -1;
                    }
                }
                else if (b == 0x2C)
                {
                    byte[] desc = sr.Read(9);
                    if (desc == null) return -1;
                    int p = desc[8];
                    if ((p & 0x80) != 0)
                    {
                        if (!sr.Skip(3L * (1 << ((p & 7) + 1)))) return -1;
                    }
                    if (sr.ReadU8() < 0) return -1;
                    while (true)
                    {
                        int n = sr.ReadU8();
                        if (n < 0) return -1;
                        if (n == 0) break;
                        if (!sr.Skip(n)) return -1;
                    }
                }
                else return -1;
                if (sr.Tell() > MaxImage) return -1;
            }
        }

        public static int ParseBmp(SeqReader sr)
        {
            byte[] d = sr.Read(54);
            if (d == null || d[0] != (byte)'B' || d[1] != (byte)'M') return -1;
            long fileSize = Le32(d, 2);
            long reserved = Le32(d, 6);
            long dataOffset = Le32(d, 10);
            long dib = Le32(d, 14);
            if (reserved != 0) return -1;
            if (dib != 12 && dib != 40 && dib != 52 && dib != 56 && dib != 64 && dib != 108 && dib != 124) return -1;
            int width, height, planes, bpp, compression;
            if (dib == 12)
            {
                width = Le16(d, 18);
                height = Le16(d, 20);
                planes = Le16(d, 22);
                bpp = Le16(d, 24);
                compression = 0;
            }
            else
            {
                width = (int)Le32(d, 18);
                height = (int)Le32(d, 22);
                planes = Le16(d, 26);
                bpp = Le16(d, 28);
                compression = (int)Le32(d, 30);
            }
            if (planes != 1) return -1;
            if (bpp != 1 && bpp != 4 && bpp != 8 && bpp != 16 && bpp != 24 && bpp != 32) return -1;
            if (width <= 0 || height == 0 || Math.Abs((long)width) > 100000 || Math.Abs((long)height) > 100000) return -1;
            if (compression < 0 || compression > 5) return -1;
            if (fileSize < dataOffset || dataOffset < 14 + dib || fileSize > MaxImage) return -1;
            if (fileSize > sr.Limit - sr.Start) return -1;
            return (int)fileSize;
        }

        private static bool Printable4(byte[] b, int i)
        {
            for (int k = 0; k < 4; k++) if (b[i + k] < 0x20 || b[i + k] > 0x7E) return false;
            return true;
        }

        private static string FourCC(byte[] b, int i)
        {
            return Encoding.ASCII.GetString(b, i, 4);
        }

        /// <summary>Parses RIFF containers (AVI video and WebP still images).</summary>
        public static RiffInfo ParseRiff(SeqReader sr)
        {
            byte[] hdr = sr.Read(12);
            if (hdr == null || !IsRiffSig(hdr, 0)) return null;
            string form = FourCC(hdr, 8);
            long total = Le32(hdr, 4) + 8;
            long avail = sr.Limit - sr.Start;
            if (total < 12 || total > avail) return null;

            if (form == "WEBP")
            {
                byte[] ch = sr.Read(8);
                if (ch == null) return null;
                string four = FourCC(ch, 0);
                if (four != "VP8 " && four != "VP8L" && four != "VP8X") return null;
                long csize = Le32(ch, 4);
                if (csize <= 0 || 20 + csize > total) return null;
                if (total > MaxImage) return null;
                RiffInfo w = new RiffInfo();
                w.Length = total;
                w.Ext = "webp";
                return w;
            }
            if (form != "AVI ") return null;
            if (total > MaxVideo) return null;
            bool sawHdrl = false, sawMovi = false;
            long pos = 12;
            int chunks = 0;
            while (pos + 8 <= total && chunks < 100000)
            {
                if (!sr.Seek(pos)) return null;
                byte[] ch = sr.Read(8);
                if (ch == null || !Printable4(ch, 0)) return null;
                string four = FourCC(ch, 0);
                long size = Le32(ch, 4);
                long payload = pos + 8;
                if (size > total - payload) return null;
                if (four == "LIST")
                {
                    if (size < 4) return null;
                    byte[] lt = sr.Read(4);
                    if (lt == null) return null;
                    string ltype = FourCC(lt, 0);
                    if (ltype == "hdrl") sawHdrl = true;
                    else if (ltype == "movi") sawMovi = true;
                }
                pos = payload + size + (size & 1);
                chunks++;
            }
            if (!sawHdrl || !sawMovi) return null;
            if (pos > total + 1) return null;
            RiffInfo a = new RiffInfo();
            a.Length = total;
            a.Ext = "avi";
            return a;
        }

        /// <summary>Cheap pre-filter for ISO BMFF files: size + 'ftyp' at the candidate offset.</summary>
        public static bool LooksLikeMp4(byte[] b, int i)
        {
            if (i + 8 > b.Length) return false;
            if (b[i + 4] != (byte)'f' || b[i + 5] != (byte)'t' || b[i + 6] != (byte)'y' || b[i + 7] != (byte)'p') return false;
            long sz = Be32(b, i);
            return sz == 1 || (sz >= 16 && sz <= 8192);
        }

        private static byte[] ReadAt(SeqReader.ReadAtFunc readAt, long off, int count)
        {
            byte[] b = readAt(off, count);
            return b ?? new byte[0];
        }

        private static DateTime? Mp4Date(long ct)
        {
            if (ct <= 2082844800L || ct > 6000000000L) return null;
            try
            {
                DateTime epoch = new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                DateTime d = epoch.AddSeconds(ct).ToLocalTime();
                if (d.Year >= 1990 && d.Year <= 2040) return d;
            }
            catch { }
            return null;
        }

        /// <summary>Walks the top-level boxes of an MP4/MOV/3GP/HEIC file.</summary>
        public static Mp4Info ParseMp4(SeqReader.ReadAtFunc readAt, long start, long sourceSize)
        {
            long limit = Math.Min(sourceSize, start + MaxVideo);
            byte[] first = ReadAt(readAt, start, 32);
            if (first.Length < 16) return null;
            if (!(first[4] == (byte)'f' && first[5] == (byte)'t' && first[6] == (byte)'y' && first[7] == (byte)'p')) return null;
            long ftypSize = Be32(first, 0);
            string brand = FourCC(first, 8);
            long minFtyp = 16;
            if (ftypSize == 1)
            {
                if (first.Length < 32) return null;
                ulong big = Be64(first, 8);
                if (big > 8192) return null;
                ftypSize = (long)big;
                brand = FourCC(first, 16);
                minFtyp = 24;
            }
            if (ftypSize < minFtyp || ftypSize > 8192) return null;
            bool printableBrand = true;
            for (int k = 0; k < 4; k++) if ((byte)brand[k] < 0x20 || (byte)brand[k] > 0x7E) printableBrand = false;
            if (!printableBrand) return null;

            long pos = start;
            bool seenFtyp = false, hasMoov = false, hasMoof = false, hasMeta = false;
            DateTime? date = null;
            int boxes = 0;
            while (boxes < 100000)
            {
                if (pos + 8 > limit) break;
                byte[] hdr = ReadAt(readAt, pos, 16);
                if (hdr.Length < 8) break;
                if (!Printable4(hdr, 4)) break;
                long size = Be32(hdr, 0);
                string btype = FourCC(hdr, 4);
                int hlen = 8;
                if (size == 1)
                {
                    if (hdr.Length < 16) break;
                    ulong big = Be64(hdr, 8);
                    if (big > (ulong)(limit - pos)) break;
                    size = (long)big;
                    hlen = 16;
                }
                else if (size == 0)
                {
                    break; // "to end of file": unsafe to guess while carving
                }
                if (size < hlen || size > limit - pos) break;
                if (btype == "ftyp")
                {
                    if (seenFtyp) break; // a second ftyp starts the next movie
                    seenFtyp = true;
                }
                else if (btype == "moov")
                {
                    hasMoov = true;
                    if (!date.HasValue)
                    {
                        int want = (int)Math.Min(size - hlen, 2L * 1024 * 1024);
                        byte[] chunk = ReadAt(readAt, pos + hlen, want);
                        int idx = IndexOf(chunk, "mvhd");
                        if (idx >= 0 && idx + 12 <= chunk.Length)
                        {
                            int version = chunk[idx + 4];
                            long ct;
                            if (version == 0)
                                ct = Be32(chunk, idx + 8);
                            else if (version == 1 && idx + 16 <= chunk.Length)
                                ct = (long)Math.Min((ulong)long.MaxValue, Be64(chunk, idx + 8));
                            else ct = 0;
                            DateTime? d = Mp4Date(ct);
                            if (d.HasValue) date = d;
                        }
                    }
                }
                else if (btype == "moof") hasMoof = true;
                else if (btype == "meta") hasMeta = true;
                pos += size;
                boxes++;
            }
            if (!seenFtyp) return null;
            bool heic = brand == "heic" || brand == "heix" || brand == "hevc" || brand == "heim" || brand == "heis" ||
                        brand == "hevm" || brand == "hevs" || brand == "mif1" || brand == "msf1";
            bool ok = heic ? (hasMeta || hasMoov) : (hasMoov || hasMoof);
            if (!ok) return null;
            long length = pos - start;
            if (length < 16) return null;
            Mp4Info info = new Mp4Info();
            info.Length = length;
            info.Date = date;
            if (heic) info.Ext = "heic";
            else if (brand == "qt  ") info.Ext = "mov";
            else if (brand.StartsWith("3g", StringComparison.Ordinal)) info.Ext = "3gp";
            else info.Ext = "mp4";
            return info;
        }

        private static int IndexOf(byte[] haystack, string ascii)
        {
            int n = ascii.Length;
            if (haystack == null || haystack.Length < n) return -1;
            for (int i = 0; i <= haystack.Length - n; i++)
            {
                bool match = true;
                for (int k = 0; k < n; k++)
                {
                    if (haystack[i + k] != (byte)ascii[k]) { match = false; break; }
                }
                if (match) return i;
            }
            return -1;
        }
    }
}
