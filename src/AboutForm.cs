using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UnhideTool
{
    /// <summary>Localized "About" dialog: version, developer, stack, links, license.</summary>
    internal sealed class AboutForm : Form
    {
        private readonly Panel _banner = new Panel();
        private readonly PictureBox _icon = new PictureBox();
        private readonly Label _name = new Label();
        private readonly Label _tagline = new Label();
        private readonly Panel _content = new Panel();
        private readonly TableLayoutPanel _stack = new TableLayoutPanel();
        private readonly Panel _footer = new Panel();
        private readonly Label _copyright = new Label();
        private readonly Button _btnClose = new Button();
        private readonly List<Label> _captions = new List<Label>();
        private readonly List<Label> _values = new List<Label>();
        private readonly FlowLayoutPanel _links = new FlowLayoutPanel();
        private readonly List<LinkLabel> _linkLabels = new List<LinkLabel>();
        private readonly List<string> _linkTargets = new List<string>();
        private Label _description;

        public AboutForm()
        {
            Text = L10n.S("about.title");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(600, 660);
            Font = new Font("Segoe UI", 9.75f);
            RightToLeft = L10n.IsRtl ? RightToLeft.Yes : RightToLeft.No;
            KeyPreview = true;
            try { Icon = AppIcon.Load(32); } catch { }

            BuildBanner();
            BuildContent();
            BuildFooter();

            Controls.Add(_content);
            Controls.Add(_footer);
            Controls.Add(_banner);

            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) Close();
            };

            ApplyTexts();
            ApplyTheme();
        }

        // ------------------------------------------------------------------ ui

        private void BuildBanner()
        {
            _banner.Dock = DockStyle.Top;
            _banner.Height = 128;
            _banner.Padding = new Padding(24, 22, 24, 16);

            _icon.Width = 76;
            _icon.Height = 76;
            _icon.SizeMode = PictureBoxSizeMode.Zoom;
            _icon.Dock = L10n.IsRtl ? DockStyle.Right : DockStyle.Left;
            _icon.BackColor = Color.Transparent;
            try { _icon.Image = AppIcon.Load(76).ToBitmap(); } catch { }

            Panel text = new Panel();
            text.Dock = DockStyle.Fill;
            text.BackColor = Color.Transparent;
            text.Padding = L10n.IsRtl ? new Padding(0, 2, 18, 0) : new Padding(18, 2, 0, 0);

            _name.Dock = DockStyle.Top;
            _name.Height = 40;
            _name.BackColor = Color.Transparent;
            _name.ForeColor = Color.White;
            _name.Font = new Font("Segoe UI", 21f, FontStyle.Bold);
            _name.TextAlign = L10n.IsRtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

            _tagline.Dock = DockStyle.Top;
            _tagline.Height = 24;
            _tagline.BackColor = Color.Transparent;
            _tagline.ForeColor = Color.FromArgb(225, 232, 255);
            _tagline.Font = new Font("Segoe UI", 10f);
            _tagline.TextAlign = _name.TextAlign;

            text.Controls.Add(_tagline);
            text.Controls.Add(_name);

            _banner.Controls.Add(text);
            _banner.Controls.Add(_icon);

            _banner.Paint += delegate(object s, PaintEventArgs e)
            {
                if (_banner.ClientSize.Width <= 0 || _banner.ClientSize.Height <= 0) return;
                using (LinearGradientBrush br = new LinearGradientBrush(
                    _banner.ClientRectangle, Theme.Accent, ControlPaint.Dark(Theme.Accent, 0.35f), 12f))
                {
                    e.Graphics.FillRectangle(br, _banner.ClientRectangle);
                }
            };
        }

        private void BuildContent()
        {
            _content.Dock = DockStyle.Fill;
            _content.AutoScroll = true;
            _content.Padding = new Padding(26, 10, 26, 10);

            _stack.Dock = DockStyle.Top;
            _stack.AutoSize = true;
            _stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _stack.ColumnCount = 1;
            _stack.RowCount = 0;
            _stack.Margin = Padding.Empty;

            _description = new Label();
            _description.AutoSize = true;
            _description.MaximumSize = new Size(520, 0);
            _description.Margin = new Padding(0, 4, 0, 10);
            _stack.Controls.Add(_description);

            AddInfoRow("about.version", L10n.AppVersion);
            AddInfoRow("about.developer", L10n.Developer + "  ·  @A-z-exe");
            AddInfoRow("about.lang", "C# 5.0");
            AddInfoRow("about.framework", ".NET Framework 4.0+  ·  WinForms");
            AddInfoRow("about.uiLangs", "فارسی  ·  English  ·  Deutsch");
            AddInfoRow("about.platform", "Windows 7  ·  8  ·  8.1  ·  10  ·  11");
            AddInfoRow("about.license", "MIT");

            Label linksCaption = Caption(L10n.S("about.links"));
            _stack.Controls.Add(linksCaption);

            _links.Dock = DockStyle.Top;
            _links.AutoSize = true;
            _links.WrapContents = true;
            _links.Margin = new Padding(0, 2, 0, 4);
            _links.BackColor = Color.Transparent;

            AddLink("GitHub", L10n.GitHubUrl);
            AddLink(L10n.WebsiteUrl.Replace("https://", "").TrimEnd('/'), L10n.WebsiteUrl);
            AddLink("@A_z_exe", L10n.TelegramUrl);
            AddLink("LinkedIn", L10n.LinkedInUrl);
            _stack.Controls.Add(_links);

            _content.Controls.Add(_stack);
        }

        private void BuildFooter()
        {
            _footer.Dock = DockStyle.Bottom;
            _footer.Height = 60;
            _footer.Padding = new Padding(24, 12, 24, 14);

            _btnClose.AutoSize = false;
            _btnClose.Height = 32;
            _btnClose.Width = 110;
            _btnClose.Tag = "primary";
            _btnClose.Dock = L10n.IsRtl ? DockStyle.Left : DockStyle.Right;
            _btnClose.Click += delegate { Close(); };

            _copyright.Dock = DockStyle.Fill;
            _copyright.AutoEllipsis = true;
            _copyright.TextAlign = L10n.IsRtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            _copyright.Font = new Font("Segoe UI", 8.5f);

            _footer.Controls.Add(_copyright);
            _footer.Controls.Add(_btnClose);
        }

        private Label Caption(string text)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Font = new Font("Segoe UI", 8.25f, FontStyle.Bold);
            l.Margin = new Padding(0, 10, 0, 0);
            _captions.Add(l);
            return l;
        }

        private Label Value(string text)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Font = new Font("Segoe UI", 10f);
            l.Margin = new Padding(0, 0, 0, 2);
            _values.Add(l);
            return l;
        }

        private string[] _rowCaptions = new string[0];

        private void AddInfoRow(string captionKey, string valueText)
        {
            Label cap = Caption(L10n.S(captionKey));
            Label val = Value(valueText);
            _stack.Controls.Add(cap);
            _stack.Controls.Add(val);

            List<string> keys = new List<string>(_rowCaptions);
            keys.Add(captionKey);
            _rowCaptions = keys.ToArray();
        }

        private void AddLink(string text, string url)
        {
            LinkLabel l = new LinkLabel();
            l.AutoSize = true;
            l.Text = text;
            l.Font = new Font("Segoe UI", 10f);
            l.Margin = new Padding(0, 2, 22, 2);
            l.Tag = url;
            l.LinkClicked += delegate(object s, LinkLabelLinkClickedEventArgs e)
            {
                Open(url);
            };
            _linkTargets.Add(url);
            _linkLabels.Add(l);
            _links.Controls.Add(l);
        }

        private static void Open(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch { }
        }

        // ------------------------------------------------------------- strings

        private void ApplyTexts()
        {
            _name.Text = L10n.AppName;
            _tagline.Text = L10n.S("about.tagline");
            _description.Text = L10n.S("about.desc");
            _description.Font = new Font("Segoe UI", 10f);
            _btnClose.Text = L10n.S("about.close");
            _copyright.Text = L10n.S("about.copyright");

            for (int i = 0; i < _rowCaptions.Length && i < _captions.Count; i++)
                _captions[i].Text = L10n.S(_rowCaptions[i]);

            if (_captions.Count > _rowCaptions.Length)
                _captions[_captions.Count - 1].Text = L10n.S("about.links");

            Text = L10n.S("about.title");
            _name.TextAlign = L10n.IsRtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            _tagline.TextAlign = _name.TextAlign;
            _copyright.TextAlign = _name.TextAlign;
        }

        // --------------------------------------------------------------- theme

        private void ApplyTheme()
        {
            Theme.Set(Settings.Theme);
            Theme.ApplyForm(this);

            BackColor = Theme.Bg;
            _content.BackColor = Theme.Bg;
            _stack.BackColor = Theme.Bg;
            _footer.BackColor = Theme.Surface;
            _banner.Invalidate();

            for (int i = 0; i < _captions.Count; i++) _captions[i].ForeColor = Theme.SubText;
            for (int i = 0; i < _values.Count; i++) _values[i].ForeColor = Theme.Text;
            _description.ForeColor = Theme.SubText;
            _copyright.ForeColor = Theme.SubText;

            for (int i = 0; i < _linkLabels.Count; i++)
            {
                _linkLabels[i].BackColor = Theme.Bg;
                _linkLabels[i].LinkColor = Theme.Mode == ThemeMode.Dark
                    ? Color.FromArgb(0x8F, 0xA8, 0xFF)
                    : Color.FromArgb(0x2A, 0x4B, 0xB0);
                _linkLabels[i].ActiveLinkColor = Theme.Accent;
            }
        }
    }
}
