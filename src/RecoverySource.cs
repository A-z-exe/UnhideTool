using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace UnhideTool
{
    /// <summary>Random-access read-only byte reader. Implementations are not shared between threads.</summary>
    internal interface IByteReader : IDisposable
    {
        /// <summary>Reads up to count bytes at offset. Returns fewer bytes only at end of source.</summary>
        byte[] ReadAt(long offset, int count);
    }

    /// <summary>A recovery source: either a raw Windows volume (\\.\X:) or a disk-image file.</summary>
    public sealed class RecoverySource : IDisposable
    {
        public const int SectorAlign = 4096;

        public string Path { get; private set; }
        public string DisplayName { get; private set; }
        public long Size { get; private set; }
        public bool IsRaw { get; private set; }
        public string DriveRoot { get; private set; }
        public string Letter { get; private set; }

        private RecoverySource() { }

        public static RecoverySource OpenFile(string path, string displayName)
        {
            string full = System.IO.Path.GetFullPath((path ?? "").Trim().Trim('"'));
            if (!File.Exists(full)) throw new FileNotFoundException("Image file not found.", full);
            FileInfo fi = new FileInfo(full);
            if (fi.Length <= 0) throw new IOException("The image file is empty.");
            RecoverySource s = new RecoverySource();
            s.Path = full;
            s.DisplayName = string.IsNullOrEmpty(displayName) ? full : displayName;
            s.Size = fi.Length;
            s.IsRaw = false;
            return s;
        }

        public static RecoverySource OpenVolume(string drive)
        {
            string root = Engine.NormalizeRoot(drive);
            if (root == null) throw new IOException("Drive is not ready: " + drive);
            string letter = root.Substring(0, 1).ToUpperInvariant();
            string rawPath = @"\\.\" + letter + ":";
            IntPtr h = IntPtr.Zero;
            try
            {
                h = RawIO.Open(rawPath, false);
                long size = RawIO.GetLength(h);
                if (size <= 0) throw new IOException("Could not determine the size of the volume.");
                RecoverySource s = new RecoverySource();
                s.Path = rawPath;
                s.DisplayName = rawPath;
                s.Size = size;
                s.IsRaw = true;
                s.DriveRoot = root;
                s.Letter = letter;
                return s;
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new RecoveryAccessException("Access to " + rawPath + " was denied.", ex);
            }
            catch (RecoveryAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (ex is IOException) throw;
                throw new IOException("Could not open " + rawPath + ": " + ex.Message, ex);
            }
            finally
            {
                if (h != IntPtr.Zero) RawIO.Close(h);
            }
        }

        internal IByteReader CreateReader()
        {
            if (IsRaw)
            {
                try { return new RawByteReader(Path, Size); }
                catch (UnauthorizedAccessException ex) { throw new RecoveryAccessException("Access denied.", ex); }
            }
            return new FileByteReader(Path, Size);
        }

        public void Dispose() { }

        /// <summary>Lists ready removable/fixed drives with their raw-volume paths.</summary>
        public static List<RecoveryDrive> ListDrives()
        {
            List<RecoveryDrive> list = new List<RecoveryDrive>();
            try
            {
                DriveInfo[] all = DriveInfo.GetDrives();
                for (int i = 0; i < all.Length; i++)
                {
                    DriveInfo d = all[i];
                    try
                    {
                        if (!d.IsReady) continue;
                        if (d.DriveType != DriveType.Removable && d.DriveType != DriveType.Fixed) continue;
                        RecoveryDrive rd = new RecoveryDrive();
                        rd.Root = d.RootDirectory.FullName;
                        rd.Letter = rd.Root.Substring(0, 1).ToUpperInvariant();
                        rd.RawPath = @"\\.\" + rd.Letter + ":";
                        rd.Removable = d.DriveType == DriveType.Removable;
                        try { rd.Label = d.VolumeLabel ?? ""; } catch { rd.Label = ""; }
                        try { rd.FileSystem = d.DriveFormat ?? ""; } catch { rd.FileSystem = ""; }
                        try { rd.Size = d.TotalSize; } catch { rd.Size = 0; }
                        rd.Display = rd.Letter + ":  [" + (rd.Removable ? "Removable" : "Fixed") + "]  " +
                                     (rd.Label.Length > 0 ? rd.Label : "-") + "  " +
                                     (rd.FileSystem.Length > 0 ? rd.FileSystem : "?") + "  " +
                                     FormatSize(rd.Size);
                        list.Add(rd);
                    }
                    catch { }
                }
            }
            catch { }
            list.Sort(delegate(RecoveryDrive a, RecoveryDrive b)
            {
                if (a.Removable != b.Removable) return a.Removable ? -1 : 1;
                return string.CompareOrdinal(a.Letter, b.Letter);
            });
            return list;
        }

        public static string FormatSize(long bytes)
        {
            if (bytes <= 0) return "0 B";
            if (bytes >= 1073741824L) return (bytes / 1073741824.0).ToString("0.##") + " GB";
            if (bytes >= 1048576L) return (bytes / 1048576.0).ToString("0.#") + " MB";
            if (bytes >= 1024L) return (bytes / 1024.0).ToString("0.#") + " KB";
            return bytes + " B";
        }
    }

    public sealed class RecoveryDrive
    {
        public string Root = "";
        public string Letter = "";
        public string RawPath = "";
        public string Label = "";
        public string FileSystem = "";
        public string Display = "";
        public long Size;
        public bool Removable;
    }

    internal sealed class FileByteReader : IByteReader
    {
        private readonly FileStream _fs;
        private readonly long _size;

        public FileByteReader(string path, long size)
        {
            _size = size;
            _fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096, FileOptions.RandomAccess);
        }

        public byte[] ReadAt(long offset, int count)
        {
            if (count <= 0 || offset < 0 || offset >= _size) return new byte[0];
            if (offset + count > _size) count = (int)Math.Min((long)count, _size - offset);
            byte[] result = new byte[count];
            int done = 0;
            _fs.Position = offset;
            while (done < count)
            {
                int n = _fs.Read(result, done, count - done);
                if (n <= 0) break;
                done += n;
            }
            if (done == count) return result;
            byte[] shorter = new byte[done];
            Buffer.BlockCopy(result, 0, shorter, 0, done);
            return shorter;
        }

        public void Dispose() { try { _fs.Dispose(); } catch { } }
    }

    internal sealed class RawByteReader : IByteReader
    {
        private IntPtr _h;
        private readonly long _size;

        public RawByteReader(string rawPath, long size)
        {
            _size = size;
            _h = RawIO.Open(rawPath, true);
        }

        public byte[] ReadAt(long offset, int count)
        {
            if (count <= 0 || offset < 0 || offset >= _size) return new byte[0];
            if (offset + count > _size) count = (int)Math.Min((long)count, _size - offset);
            const int align = RecoverySource.SectorAlign;
            long alignedStart = offset - (offset % align);
            long need = (offset - alignedStart) + count;
            long alignedLen = ((need + align - 1) / align) * align;
            if (alignedStart + alignedLen > _size) alignedLen = _size - alignedStart;
            if (alignedLen <= 0) return new byte[0];

            byte[] buf = new byte[alignedLen];
            int done = 0;
            while (done < buf.Length)
            {
                int want = (int)Math.Min(4 * 1024 * 1024, buf.Length - done);
                want = (int)(((long)want + align - 1) / align * align);
                if (want > buf.Length - done) want = buf.Length - done;
                int got = RawIO.ReadAt(_h, alignedStart + done, buf, done, want);
                if (got <= 0) break;
                done += got;
                // A partial read is only safe to continue from a sector boundary.
                if (got % align != 0) break;
            }
            int rel = (int)(offset - alignedStart);
            int avail = Math.Min(count, Math.Max(0, done - rel));
            byte[] result = new byte[avail];
            if (avail > 0) Buffer.BlockCopy(buf, rel, result, 0, avail);
            return result;
        }

        public void Dispose()
        {
            if (_h != IntPtr.Zero)
            {
                RawIO.Close(_h);
                _h = IntPtr.Zero;
            }
        }
    }

    /// <summary>Win32 raw-volume helpers (read-only).</summary>
    internal static class RawIO
    {
        private const uint GENERIC_READ = 0x80000000;
        private const uint FILE_SHARE_READ = 0x00000001;
        private const uint FILE_SHARE_WRITE = 0x00000002;
        private const uint OPEN_EXISTING = 3;
        private const uint FILE_BEGIN = 0;
        private const uint IOCTL_DISK_GET_LENGTH_INFO = 0x0007405C;
        private static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFileW(string name, uint access, uint share, IntPtr security,
                                                 uint disposition, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(IntPtr handle, byte[] buffer, int count, out int read, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetFilePointerEx(IntPtr handle, long distance, IntPtr newPos, uint method);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(IntPtr handle, uint code, IntPtr inBuffer, int inSize,
                                                   out long outBuffer, int outSize, out int returned, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        public static IntPtr Open(string rawPath, bool forReading)
        {
            IntPtr h = CreateFileW(rawPath, GENERIC_READ, FILE_SHARE_READ | FILE_SHARE_WRITE,
                                   IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
            if (h == INVALID_HANDLE || h == IntPtr.Zero)
            {
                int err = Marshal.GetLastWin32Error();
                if (err == 5) throw new UnauthorizedAccessException("Access denied: " + rawPath);
                throw new IOException("CreateFile failed (" + err + "): " + new System.ComponentModel.Win32Exception(err).Message);
            }
            return h;
        }

        public static long GetLength(IntPtr h)
        {
            long len;
            int returned;
            if (!DeviceIoControl(h, IOCTL_DISK_GET_LENGTH_INFO, IntPtr.Zero, 0, out len, 8, out returned, IntPtr.Zero))
            {
                int err = Marshal.GetLastWin32Error();
                throw new IOException("Could not determine volume size (" + err + "): " + new System.ComponentModel.Win32Exception(err).Message);
            }
            return len;
        }

        public static int ReadAt(IntPtr h, long offset, byte[] buffer, int index, int count)
        {
            if (!SetFilePointerEx(h, offset, IntPtr.Zero, FILE_BEGIN))
            {
                int err = Marshal.GetLastWin32Error();
                throw new IOException("Seek failed (" + err + "): " + new System.ComponentModel.Win32Exception(err).Message);
            }
            byte[] tmp = buffer;
            bool copied = false;
            if (index != 0)
            {
                tmp = new byte[count];
                copied = true;
            }
            int got;
            if (!ReadFile(h, tmp, count, out got, IntPtr.Zero))
            {
                int err = Marshal.GetLastWin32Error();
                throw new IOException("Read failed at offset " + offset + " (" + err + "): " + new System.ComponentModel.Win32Exception(err).Message);
            }
            if (copied && got > 0) Buffer.BlockCopy(tmp, 0, buffer, index, got);
            return got;
        }

        public static void Close(IntPtr h)
        {
            try { CloseHandle(h); } catch { }
        }
    }
}
