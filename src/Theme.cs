using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnhideTool
{
    public enum ThemeMode
    {
        Light = 0,
        Dark = 1
    }

    /// <summary>Color palettes and a recursive themer for WinForms controls.</summary>
    public static class Theme
    {
        public static ThemeMode Mode = ThemeMode.Light;

        // Palette (assigned by Set)
        public static Color Bg;
        public static Color Surface;
        public static Color SurfaceAlt;
        public static Color Text;
        public static Color SubText;
        public static Color Border;
        public static Color Accent;
        public static Color AccentText;
        public static Color InputBg;
        public static Color ListBg;
        public static Color Selection;
        public static Color ChipBg;
        public static Color ChipText;

        static Theme() { Set(ThemeMode.Light); }

        public static void Set(ThemeMode mode)
        {
            Mode = mode;
            if (mode == ThemeMode.Light)
            {
                Bg = Color.FromArgb(0xF4, 0xF5, 0xF7);
                Surface = Color.White;
                SurfaceAlt = Color.FromArgb(0xEB, 0xED, 0xF2);
                Text = Color.FromArgb(0x1F, 0x23, 0x29);
                SubText = Color.FromArgb(0x5F, 0x67, 0x73);
                Border = Color.FromArgb(0xD5, 0xD9, 0xE0);
                Accent = Color.FromArgb(0x3F, 0x4E, 0xD8);
                AccentText = Color.White;
                InputBg = Color.White;
                ListBg = Color.White;
                Selection = Color.FromArgb(0xDC, 0xE4, 0xFF);
                ChipBg = Color.FromArgb(0xE7, 0xEA, 0xF1);
                ChipText = Color.FromArgb(0x4A, 0x51, 0x5D);
            }
            else
            {
                Bg = Color.FromArgb(0x17, 0x18, 0x1C);
                Surface = Color.FromArgb(0x20, 0x22, 0x28);
                SurfaceAlt = Color.FromArgb(0x28, 0x2B, 0x33);
                Text = Color.FromArgb(0xE8, 0xEA, 0xEF);
                SubText = Color.FromArgb(0x9A, 0xA1, 0xB0);
                Border = Color.FromArgb(0x35, 0x39, 0x44);
                Accent = Color.FromArgb(0x5B, 0x6C, 0xFF);
                AccentText = Color.White;
                InputBg = Color.FromArgb(0x1B, 0x1D, 0x23);
                ListBg = Color.FromArgb(0x1B, 0x1D, 0x23);
                Selection = Color.FromArgb(0x2A, 0x33, 0x5E);
                ChipBg = Color.FromArgb(0x26, 0x29, 0x31);
                ChipText = Color.FromArgb(0xA9, 0xB0, 0xBE);
            }
        }

        public static void ApplyForm(Form f)
        {
            f.BackColor = Bg;
            f.ForeColor = Text;
            ApplyTo(f);
        }

        public static void ApplyTo(Control root)
        {
            root.BackColor = Bg;
            root.ForeColor = Text;
            for (int i = 0; i < root.Controls.Count; i++)
            {
                Control c = root.Controls[i];
                Style(c);
                ApplyTo(c);
            }
        }

        private static void Style(Control c)
        {
            if (c is MenuStrip)
            {
                MenuStrip m = (MenuStrip)c;
                m.BackColor = Surface;
                m.ForeColor = Text;
                if (Mode == ThemeMode.Dark) m.Renderer = new DarkMenuRenderer();
                else m.Renderer = new ToolStripProfessionalRenderer();
                StyleItems(m.Items);
                return;
            }

            if (c is ListView)
            {
                ListView lv = (ListView)c;
                lv.BackColor = ListBg;
                lv.ForeColor = Text;
                lv.BorderStyle = BorderStyle.FixedSingle;
                return;
            }

            if (c is TextBox || c is ComboBox)
            {
                c.BackColor = InputBg;
                c.ForeColor = Text;
                return;
            }

            if (c is LinkLabel)
            {
                LinkLabel ll = (LinkLabel)c;
                ll.BackColor = Bg;
                ll.LinkColor = Mode == ThemeMode.Dark ? Color.FromArgb(0x8F, 0xA8, 0xFF) : Color.FromArgb(0x2A, 0x4B, 0xB0);
                ll.ActiveLinkColor = Accent;
                ll.VisitedLinkColor = ll.LinkColor;
                ll.ForeColor = Text;
                return;
            }

            if (c is Button)
            {
                Button b = (Button)c;
                bool primary = (b.Tag != null && string.Equals(b.Tag.ToString(), "primary", StringComparison.OrdinalIgnoreCase));
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 1;
                if (primary)
                {
                    b.BackColor = Accent;
                    b.ForeColor = AccentText;
                    b.FlatAppearance.BorderColor = Accent;
                    b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(Accent, 0.12f);
                }
                else
                {
                    b.BackColor = Surface;
                    b.ForeColor = Text;
                    b.FlatAppearance.BorderColor = Border;
                    b.FlatAppearance.MouseOverBackColor = SurfaceAlt;
                }
                b.FlatAppearance.MouseDownBackColor = SurfaceAlt;
                b.UseVisualStyleBackColor = false;
                return;
            }

            if (c is Panel || c is FlowLayoutPanel || c is TableLayoutPanel)
            {
                // transparent-ish panels need the parent's background
                c.BackColor = (c.Parent != null && c.Parent is Form) ? Bg : Surface;
                return;
            }

            if (c is PictureBox || c is Label || c is CheckBox || c is RadioButton)
            {
                c.BackColor = c.Parent != null ? c.Parent.BackColor : Bg;
                c.ForeColor = Text;
                return;
            }

            c.BackColor = Bg;
            c.ForeColor = Text;
        }

        private static void StyleItems(ToolStripItemCollection items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                ToolStripItem it = items[i];
                it.ForeColor = Text;
                ToolStripMenuItem mi = it as ToolStripMenuItem;
                if (mi != null) StyleItems(mi.DropDownItems);
            }
        }

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColors()) { }
        }

        private sealed class DarkColors : ProfessionalColorTable
        {
            public override Color MenuItemSelected { get { return SurfaceAlt; } }
            public override Color MenuItemSelectedGradientBegin { get { return SurfaceAlt; } }
            public override Color MenuItemSelectedGradientEnd { get { return SurfaceAlt; } }
            public override Color MenuItemBorder { get { return Border; } }
            public override Color MenuBorder { get { return Border; } }
            public override Color ToolStripDropDownBackground { get { return Surface; } }
            public override Color ImageMarginGradientBegin { get { return Surface; } }
            public override Color ImageMarginGradientMiddle { get { return Surface; } }
            public override Color ImageMarginGradientEnd { get { return Surface; } }
            public override Color SeparatorDark { get { return Border; } }
            public override Color SeparatorLight { get { return Border; } }
        }
    }
}
