using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace UnhideTool
{
    /// <summary>
    /// Recovery section: read-only photo/video carving from a memory card
    /// (raw volume, administrator) or from a disk-image file (no admin).
    /// </summary>
    internal sealed partial class RecoveryForm : Form
    {
        private const int MaxRows = 5000;

        private readonly RadioButton _rdoDrive = new RadioButton();
        private readonly ComboBox _cmbDrive = new ComboBox();
        private readonly Button _btnRefresh = new Button();
        private readonly RadioButton _rdoFile = new RadioButton();
        private readonly TextBox _txtImage = new TextBox();
        private readonly Button _btnBrowseImage = new Button();

        private readonly Label _lblOutput = new Label();
        private readonly TextBox _txtOutput = new TextBox();
        private readonly Button _btnBrowseOut = new Button();

        private readonly CheckBox _chkImages = new CheckBox();
        private readonly CheckBox _chkVideos = new CheckBox();
        private readonly CheckBox _chkOrganize = new CheckBox();
        private readonly CheckBox _chkDedupe = new CheckBox();

        private readonly Button _btnStart = new Button();
        private readonly Button _btnCancel = new Button();
        private readonly Button _btnOpenOut = new Button();

        private readonly ProgressBar _bar = new ProgressBar();
        private readonly Label _lblStatus = new Label();
        private readonly Label _lblCurrent = new Label();

        private readonly ListView _lv = new ListView();
        private readonly Label _logTitle = new Label();
        private readonly TextBox _log = new TextBox();

        private readonly Label _title = new Label();
        private readonly Label _subtitle = new Label();

        private TableLayoutPanel _root;
        private Panel _headerPanel, _sourcePanel, _outputPanel, _optionsPanel, _actionsPanel, _progressPanel, _logPanel;

        private readonly BackgroundWorker _bw = new BackgroundWorker();
        private volatile bool _cancelRequested;
        private volatile bool _closeWhenDone;
        private string _lastOutput = "";

        public RecoveryForm()
        {
            Font = new Font("Segoe UI", 9.75f);
            Text = L10n.S("rec.title");
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            ClientSize = new Size(980, 760);
            MinimumSize = new Size(860, 640);
            try { Icon = AppIcon.Load(32); } catch { }

            BuildHeader();
            BuildSource();
            BuildOutput();
            BuildOptions();
            BuildActions();
            BuildProgress();
            BuildResults();
            BuildLog();
            Compose();

            _rdoDrive.Checked = true;
            _chkImages.Checked = true;
            _chkVideos.Checked = true;
            _chkOrganize.Checked = true;
            _chkDedupe.Checked = true;

            _rdoDrive.CheckedChanged += delegate { UpdateSourceState(); };
            _rdoFile.CheckedChanged += delegate { UpdateSourceState(); };
            _btnRefresh.Click += delegate { LoadDrives(); };
            _btnBrowseImage.Click += BrowseImage;
            _btnBrowseOut.Click += BrowseOutput;
            _btnStart.Click += StartRecovery;
            _btnCancel.Click += delegate { if (_bw.IsBusy) { _cancelRequested = true; _lblStatus.Text = L10n.S("rec.status.cancelling"); } };
            _btnOpenOut.Click += delegate { OpenFolder(_lastOutput); };
            _lv.ItemActivate += delegate { OpenSelected(); };

            _bw.WorkerReportsProgress = true;
            _bw.WorkerSupportsCancellation = false;
            _bw.DoWork += Bw_DoWork;
            _bw.ProgressChanged += Bw_ProgressChanged;
            _bw.RunWorkerCompleted += Bw_Completed;

            FormClosing += delegate(object s, FormClosingEventArgs e)
            {
                if (_bw.IsBusy && !e.Cancel)
                {
                    _cancelRequested = true;
                    _closeWhenDone = true;
                    e.Cancel = true;
                }
            };

            LoadDrives();
            ApplyLanguage();
            ApplyTheme();
            UpdateSourceState();
            UpdateRunningState(false);
        }

        // =====================================================================
        //  layout
        // =====================================================================

        private static Label Cap()
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Margin = new Padding(0, 6, 8, 0);
            return l;
        }

        private void BuildHeader()
        {
            _headerPanel = new Panel();
            _headerPanel.Padding = new Padding(18, 10, 18, 8);
            _title.Dock = DockStyle.Top;
            _title.Height = 30;
            _title.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            _subtitle.Dock = DockStyle.Top;
            _subtitle.Height = 22;
            _headerPanel.Controls.Add(_subtitle);
            _headerPanel.Controls.Add(_title);
        }

        private void BuildSource()
        {
            _sourcePanel = new Panel();
            _sourcePanel.Padding = new Padding(16, 8, 16, 2);
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.ColumnCount = 1;
            grid.RowCount = 2;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            grid.Margin = Padding.Empty;

            FlowLayoutPanel r1 = new FlowLayoutPanel();
            r1.Dock = DockStyle.Fill;
            r1.WrapContents = false;
            r1.Margin = Padding.Empty;
            _rdoDrive.AutoSize = true;
            _rdoDrive.Margin = new Padding(0, 6, 8, 0);
            _cmbDrive.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbDrive.FlatStyle = FlatStyle.Flat;
            _cmbDrive.Width = 420;
            _cmbDrive.Margin = new Padding(0, 3, 8, 0);
            _btnRefresh.Height = 28;
            _btnRefresh.Margin = new Padding(0, 2, 0, 0);
            r1.Controls.Add(_rdoDrive);
            r1.Controls.Add(_cmbDrive);
            r1.Controls.Add(_btnRefresh);

            FlowLayoutPanel r2 = new FlowLayoutPanel();
            r2.Dock = DockStyle.Fill;
            r2.WrapContents = false;
            r2.Margin = Padding.Empty;
            _rdoFile.AutoSize = true;
            _rdoFile.Margin = new Padding(0, 6, 8, 0);
            _txtImage.Width = 420;
            _txtImage.Margin = new Padding(0, 3, 8, 0);
            _btnBrowseImage.Height = 28;
            _btnBrowseImage.Margin = new Padding(0, 2, 0, 0);
            r2.Controls.Add(_rdoFile);
            r2.Controls.Add(_txtImage);
            r2.Controls.Add(_btnBrowseImage);

            grid.Controls.Add(r1, 0, 0);
            grid.Controls.Add(r2, 0, 1);
            _sourcePanel.Controls.Add(grid);
        }

        private void BuildOutput()
        {
            _outputPanel = new Panel();
            _outputPanel.Padding = new Padding(16, 10, 16, 0);
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            row.Margin = Padding.Empty;
            _lblOutput.AutoSize = true;
            _lblOutput.Margin = new Padding(0, 6, 8, 0);
            _txtOutput.Width = 560;
            _txtOutput.Margin = new Padding(0, 3, 8, 0);
            _btnBrowseOut.Height = 28;
            _btnBrowseOut.Margin = new Padding(0, 2, 0, 0);
            row.Controls.Add(_lblOutput);
            row.Controls.Add(_txtOutput);
            row.Controls.Add(_btnBrowseOut);
            _outputPanel.Controls.Add(row);
        }

        private void BuildOptions()
        {
            _optionsPanel = new Panel();
            _optionsPanel.Padding = new Padding(16, 4, 16, 0);
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            row.Margin = Padding.Empty;
            CheckBox[] boxes = { _chkImages, _chkVideos, _chkOrganize, _chkDedupe };
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].AutoSize = true;
                boxes[i].Margin = new Padding(0, 3, 18, 0);
                row.Controls.Add(boxes[i]);
            }
            _optionsPanel.Controls.Add(row);
        }

        private void BuildActions()
        {
            _actionsPanel = new Panel();
            _actionsPanel.Padding = new Padding(16, 10, 16, 0);
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            row.Margin = Padding.Empty;
            _btnStart.Height = 32;
            _btnStart.Margin = new Padding(0, 0, 8, 0);
            _btnStart.Tag = "primary";
            _btnCancel.Height = 32;
            _btnCancel.Margin = new Padding(0, 0, 8, 0);
            _btnCancel.Enabled = false;
            _btnOpenOut.Height = 32;
            _btnOpenOut.Enabled = false;
            row.Controls.Add(_btnStart);
            row.Controls.Add(_btnCancel);
            row.Controls.Add(_btnOpenOut);
            _actionsPanel.Controls.Add(row);
        }

        private void BuildProgress()
        {
            _progressPanel = new Panel();
            _progressPanel.Padding = new Padding(16, 6, 16, 0);
            _bar.Dock = DockStyle.Top;
            _bar.Height = 14;
            _bar.Minimum = 0;
            _bar.Maximum = 1000;
            _lblStatus.Dock = DockStyle.Top;
            _lblStatus.Height = 22;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            _lblCurrent.Dock = DockStyle.Top;
            _lblCurrent.Height = 18;
            _lblCurrent.Font = new Font("Segoe UI", 8.5f);
            _lblCurrent.TextAlign = ContentAlignment.MiddleLeft;
            _lblCurrent.AutoEllipsis = true;
            _progressPanel.Controls.Add(_lblCurrent);
            _progressPanel.Controls.Add(_lblStatus);
            _progressPanel.Controls.Add(_bar);
        }

        private void BuildResults()
        {
            _lv.View = View.Details;
            _lv.FullRowSelect = true;
            _lv.HideSelection = false;
            _lv.BorderStyle = BorderStyle.FixedSingle;
            _lv.Dock = DockStyle.Fill;
            _lv.Columns.Add("", 330);
            _lv.Columns.Add("", 70);
            _lv.Columns.Add("", 90);
            _lv.Columns.Add("", 150);
            _lv.Columns.Add("", 110);
        }

        private void BuildLog()
        {
            _logPanel = new Panel();
            _logPanel.Padding = new Padding(16, 6, 16, 10);
            _logTitle.Dock = DockStyle.Top;
            _logTitle.Height = 18;
            _logTitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            _log.Dock = DockStyle.Fill;
            _log.Multiline = true;
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.BorderStyle = BorderStyle.FixedSingle;
            _log.Font = new Font("Consolas", 9f);
            _log.WordWrap = false;
            _log.RightToLeft = RightToLeft.No;
            Panel host = new Panel();
            host.Dock = DockStyle.Fill;
            host.Padding = new Padding(0, 2, 0, 0);
            host.Controls.Add(_log);
            _logPanel.Controls.Add(host);
            _logPanel.Controls.Add(_logTitle);
        }

        private void Compose()
        {
            _root = new TableLayoutPanel();
            _root.Dock = DockStyle.Fill;
            _root.ColumnCount = 1;
            _root.RowCount = 8;
            _root.Margin = Padding.Empty;
            _root.Padding = Padding.Empty;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));    // header
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 80f));    // source
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));    // output
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));    // options
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));    // actions
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64f));    // progress
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));    // results
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138f));   // log

            Control[] rows = { _headerPanel, _sourcePanel, _outputPanel, _optionsPanel, _actionsPanel, _progressPanel, _lv, _logPanel };
            for (int i = 0; i < rows.Length; i++)
            {
                Control c = rows[i];
                c.Dock = DockStyle.Fill;
                c.Margin = Padding.Empty;
                if (i == 6) c.Margin = new Padding(16, 6, 16, 2);
                _root.Controls.Add(c, 0, i);
            }
            Controls.Add(_root);
        }

        // =====================================================================
        //  language + theme + source state
        // =====================================================================

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _root.BackColor = Theme.Bg;
        }

        private void ApplyLanguage()
        {
            RightToLeft = L10n.IsRtl ? RightToLeft.Yes : RightToLeft.No;
            ContentAlignment align = L10n.IsRtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            _title.TextAlign = align;
            _subtitle.TextAlign = align;
            _lblStatus.TextAlign = align;
            _lblCurrent.TextAlign = align;

            Text = L10n.S("rec.title");
            _title.Text = L10n.S("rec.title");
            _subtitle.Text = L10n.S("rec.subtitle");
            _rdoDrive.Text = L10n.S("rec.source.drive");
            _rdoFile.Text = L10n.S("rec.source.file");
            _btnRefresh.Text = L10n.S("rec.refresh");
            _btnBrowseImage.Text = L10n.S("rec.browse");
            _lblOutput.Text = L10n.S("rec.output.label");
            _txtOutput.Text = BuildDefaultOutput();
            _btnBrowseOut.Text = L10n.S("rec.browse");
            _chkImages.Text = L10n.S("rec.opt.images");
            _chkVideos.Text = L10n.S("rec.opt.videos");
            _chkOrganize.Text = L10n.S("rec.opt.organize");
            _chkDedupe.Text = L10n.S("rec.opt.dedupe");
            _btnStart.Text = L10n.S("rec.btn.start");
            _btnCancel.Text = L10n.S("rec.btn.cancel");
            _btnOpenOut.Text = L10n.S("rec.btn.open");
            _logTitle.Text = L10n.S("rec.log.title");
            _lv.Columns[0].Text = L10n.S("rec.col.file");
            _lv.Columns[1].Text = L10n.S("rec.col.type");
            _lv.Columns[2].Text = L10n.S("rec.col.size");
            _lv.Columns[3].Text = L10n.S("rec.col.date");
            _lv.Columns[4].Text = L10n.S("rec.col.status");
            _lblStatus.Text = L10n.S("rec.status.ready");
            _lblCurrent.Text = "";
            SizeButton(_btnStart, 160);
            SizeButton(_btnCancel, 90);
            SizeButton(_btnOpenOut, 170);
            SizeButton(_btnRefresh, 80);
            SizeButton(_btnBrowseImage, 80);
            SizeButton(_btnBrowseOut, 80);
        }

        private static void SizeButton(Button b, int minWidth)
        {
            Size sz = TextRenderer.MeasureText(b.Text, b.Font);
            b.Width = Math.Max(minWidth, sz.Width + 32);
        }

        private void ApplyTheme()
        {
            Theme.Set(Settings.Theme);
            Theme.ApplyForm(this);
            _root.BackColor = Theme.Bg;
            _title.ForeColor = Theme.Text;
            _subtitle.ForeColor = Theme.SubText;
            _lblCurrent.ForeColor = Theme.SubText;
            _logTitle.ForeColor = Theme.SubText;
            _headerPanel.Invalidate();
            _bar.BackColor = Theme.SurfaceAlt;
        }

        private void UpdateSourceState()
        {
            bool raw = _rdoDrive.Checked;
            _cmbDrive.Enabled = raw;
            _btnRefresh.Enabled = raw;
            _txtImage.Enabled = !raw;
            _btnBrowseImage.Enabled = !raw;
        }

        private void UpdateRunningState(bool running)
        {
            _btnStart.Enabled = !running;
            _btnCancel.Enabled = running;
            _rdoDrive.Enabled = !running;
            _rdoFile.Enabled = !running;
            _cmbDrive.Enabled = !running && _rdoDrive.Checked;
            _btnRefresh.Enabled = !running && _rdoDrive.Checked;
            _txtImage.Enabled = !running && _rdoFile.Checked;
            _btnBrowseImage.Enabled = !running && _rdoFile.Checked;
            _txtOutput.Enabled = !running;
            _btnBrowseOut.Enabled = !running;
            _chkImages.Enabled = !running;
            _chkVideos.Enabled = !running;
            _chkOrganize.Enabled = !running;
            _chkDedupe.Enabled = !running;
            _btnOpenOut.Enabled = !string.IsNullOrEmpty(_lastOutput) && Directory.Exists(_lastOutput);
        }

        private string BuildDefaultOutput()
        {
            string source = _rdoFile.Checked ? _txtImage.Text.Trim() : (_cmbDrive.SelectedItem as RecoveryDrive != null ? ((RecoveryDrive)_cmbDrive.SelectedItem).Letter + ":" : "F:");
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(Environment.CurrentDirectory));
                string srcRoot = source.Length > 0 ? Path.GetPathRoot(Path.GetFullPath(source + (source.EndsWith(":") ? "\\" : ""))) : "";
                string drive = !string.IsNullOrEmpty(root) && !string.Equals(root, srcRoot, StringComparison.OrdinalIgnoreCase) ? root : "";
                if (drive.Length == 0 && !string.IsNullOrEmpty(srcRoot))
                {
                    DriveInfo[] all = DriveInfo.GetDrives();
                    for (int i = 0; i < all.Length; i++)
                    {
                        try
                        {
                            if (!all[i].IsReady) continue;
                            if (string.Equals(all[i].RootDirectory.FullName, srcRoot, StringComparison.OrdinalIgnoreCase)) continue;
                            drive = all[i].RootDirectory.FullName;
                            break;
                        }
                        catch { }
                    }
                }
                return Path.Combine(drive.Length > 0 ? drive : "C:\\", "Recovered");
            }
            catch { return "C:\\Recovered"; }
        }

        private void LoadDrives()
        {
            string previous = null;
            RecoveryDrive cur = _cmbDrive.SelectedItem as RecoveryDrive;
            if (cur != null) previous = cur.Letter;
            _cmbDrive.BeginUpdate();
            _cmbDrive.Items.Clear();
            List<RecoveryDrive> list = RecoverySource.ListDrives();
            int select = -1;
            for (int i = 0; i < list.Count; i++)
            {
                RecoveryDrive rd = list[i];
                rd.Display = rd.Letter + ":  [" + L10n.S(rd.Removable ? "rec.drive.removable" : "rec.drive.fixed") + "]  " +
                             (rd.Label.Length > 0 ? rd.Label : "-") + "  " +
                             (rd.FileSystem.Length > 0 ? rd.FileSystem : "?") + "  " + RecoverySource.FormatSize(rd.Size);
                _cmbDrive.Items.Add(rd);
                if (previous != null && string.Equals(previous, rd.Letter, StringComparison.OrdinalIgnoreCase)) select = i;
            }
            _cmbDrive.EndUpdate();
            if (select < 0 && _cmbDrive.Items.Count > 0) select = 0;
            _cmbDrive.SelectedIndex = select;
        }

        private void BrowseImage(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = L10n.S("rec.dlg.image");
                dlg.Filter = L10n.S("rec.dlg.imageFilter");
                dlg.CheckFileExists = true;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _txtImage.Text = dlg.FileName;
                    _rdoFile.Checked = true;
                    if (_txtOutput.Text.Trim().Length == 0 || _txtOutput.Text == BuildDefaultOutput())
                        _txtOutput.Text = BuildDefaultOutput();
                }
            }
        }

        private void BrowseOutput(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = L10n.S("rec.dlg.output");
                dlg.ShowNewFolderButton = true;
                string cur = _txtOutput.Text.Trim();
                if (cur.Length > 0 && Directory.Exists(cur)) dlg.SelectedPath = cur;
                if (dlg.ShowDialog(this) == DialogResult.OK) _txtOutput.Text = dlg.SelectedPath;
            }
        }

        // =====================================================================
        //  logging + misc
        // =====================================================================

        private void Log(string line)
        {
            _log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "]  " + line + Environment.NewLine);
        }

        private static string Shorten(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Length <= max) return s;
            return "…" + s.Substring(s.Length - max);
        }

        private static void OpenFolder(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try { Process.Start("explorer.exe", "\"" + dir + "\""); } catch { }
        }

        private void OpenSelected()
        {
            if (_lv.SelectedItems.Count == 0) return;
            object tag = _lv.SelectedItems[0].Tag;
            string full = tag as string;
            if (string.IsNullOrEmpty(full) || !File.Exists(full)) return;
            try { Process.Start("explorer.exe", "/select,\"" + full + "\""); } catch { }
        }
    }
}
