using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;

namespace UnhideTool
{
    internal sealed class ImageCheckResult
    {
        public bool Ok;
        public int Width;
        public int Height;
        public DateTime? Date;
        public string Error = "";
    }

    /// <summary>Decodes a carved still image with GDI+ and extracts its EXIF date.</summary>
    internal static class RecoveryImage
    {
        private static readonly int[] DateTags = { 36867, 36868, 306 }; // DateTimeOriginal, Digitized, DateTime

        public static ImageCheckResult Validate(byte[] bytes)
        {
            ImageCheckResult r = new ImageCheckResult();
            if (bytes == null || bytes.Length < 16) { r.Error = "too small"; return r; }
            try
            {
                using (MemoryStream ms = new MemoryStream(bytes, false))
                using (Image img = Image.FromStream(ms, false, true))
                {
                    r.Width = img.Width;
                    r.Height = img.Height;
                    if (r.Width <= 0 || r.Height <= 0) { r.Error = "empty image"; return r; }
                    r.Date = ReadDate(img);
                    r.Ok = true;
                    return r;
                }
            }
            catch (Exception ex)
            {
                r.Error = ex.Message;
                return r;
            }
        }

        private static DateTime? ReadDate(Image img)
        {
            PropertyItem[] items;
            try { items = img.PropertyItems; }
            catch { return null; }
            if (items == null) return null;
            for (int t = 0; t < DateTags.Length; t++)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    PropertyItem p = items[i];
                    if (p == null || p.Id != DateTags[t] || p.Value == null) continue;
                    DateTime? d = ParseExifDate(p.Value);
                    if (d.HasValue) return d;
                }
            }
            return null;
        }

        public static DateTime? ParseExifDate(byte[] value)
        {
            if (value == null || value.Length == 0) return null;
            int len = value.Length;
            while (len > 0 && (value[len - 1] == 0 || value[len - 1] == (byte)' ' || value[len - 1] == 13 || value[len - 1] == 10)) len--;
            if (len < 19 || len > 64) return null;
            string s = System.Text.Encoding.ASCII.GetString(value, 0, len).Trim();
            DateTime d;
            string[] formats = { "yyyy:MM:dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy:MM:dd HH:mm:ss.fff" };
            if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                if (d.Year >= 1990 && d.Year <= 2100) return d;
            }
            return null;
        }
    }
}
