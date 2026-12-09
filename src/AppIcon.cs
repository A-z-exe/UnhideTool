using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace UnhideTool
{
    /// <summary>
    /// Loads the application icon from the embedded resource (falling back to a
    /// copy next to the executable, then to the generic Windows icon).
    /// </summary>
    internal static class AppIcon
    {
        private const string ResourceName = "UnhideTool.ico";
        private static Icon _cached;

        public static Icon Load(int size)
        {
            if (_cached != null && _cached.Width >= size) return _cached;

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(ResourceName))
                {
                    if (s != null)
                    {
                        _cached = new Icon(s, size, size);
                        return _cached;
                    }
                }
            }
            catch { }

            try
            {
                string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ResourceName);
                if (File.Exists(p))
                {
                    _cached = new Icon(p, size, size);
                    return _cached;
                }
            }
            catch { }

            return SystemIcons.Application;
        }
    }
}
