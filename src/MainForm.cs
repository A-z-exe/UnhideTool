using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UnhideTool
{
    internal sealed class MainForm : Form
    {
        private const int MaxRows = 5000;

        // --- menu -----------------------------------------------------------
        private readonly MenuStrip _menu = new MenuStrip();
        private ToolStripMenuItem _miApp, _miReload, _miExit, _miLang, _miTheme, _miLight, _miDark, _miAbout, _miRecovery;
        private ToolStripMenuItem[] _miLanguages;

        // --- header ---------------------------------------------------------
        private Panel _headerPanel;
        private readonly PictureBox _icon = new PictureBox();
        private readonly Label _title = new Label();
        private readonly Label _subtitle = new Label();

        // --- rows -----------------------------------------------------------
        private Panel _stepsPanel;
        private readonly FlowLayoutPanel _steps = new FlowLayoutPanel();
        private readonly Label[] _chips = new Label[3];
        private Panel _drivePanel;
        private readonly Label _lblDrive = new Label();
        private readonly ComboBox _cmbDrive = new ComboBox();
        private Panel _optionsPanel;
        private readonly CheckBox _chkAll = new CheckBox();
        private readonly CheckBox _chkDry = new CheckBox();
        private Panel _actionsPanel;
        private readonly Button _btnScan = new Button();
        private readonly Button _btnApply = new Button();
        private readonly Button _btnCancel = new Button();
        private readonly Button _btnRecovery = new Button();
        private Panel _hintPanel;
        private readonly Label _hint = new Label();

        // --- body / footer --------------------------------------------------
        private readonly ListView _lv = new ListView();
        private readonly Label _lblCurrent = new Label();
        private Panel _logPanel;
        private readonly Label _logTitle = new Label();
        private readonly TextBox _log = new TextBox();
        private Panel _statusPanel;
        private readonly Label _lblStatus = new Label();
        private readonly BusyBar _busy = new BusyBar();

        private TableLayoutPanel _root;
        private readonly BackgroundWorker _bw = new BackgroundWorker();

        private List<string> _found = new List<string>();
        private string _rootPath;
        private bool _scanValid;
        private bool _applied;
        private int _activeStep = 1;

        public MainForm(string preselectedDrive)
        {
            Font = new Font("Segoe UI", 9.75f);
            Text = L10n.AppName + "  " + L10n.AppVersion;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 760);
            MinimumSize = new Size(900, 620);
            try { Icon = AppIcon.Load(32); } catch { }

            BuildMenu();
            BuildHeader();
            BuildSteps();
            BuildDriveRow();
            BuildOptions();
            BuildActions();
            BuildHint();
            BuildBody();
            BuildFooter();
            ComposeLayout();

            _bw.WorkerReportsProgress = true;
            _bw.WorkerSupportsCancellation = true;
            _bw.DoWork += Bw_DoWork;
            _bw.ProgressChanged += Bw_ProgressChanged;
            _bw.RunWorkerCompleted += Bw_Completed;

            _lv.SizeChanged += delegate { FitColumns(); };
            _lv.ItemActivate += delegate { };

            LoadDrives(preselectedDrive);
            ApplyLanguage(true);
            ApplyTheme();
        }

        // =====================================================================
        //  layout
        // =====================================================================

        private void ComposeLayout()
        {
            _root = new TableLayoutPanel();
            _root.Dock = DockStyle.Fill;
            _root.ColumnCount = 1;
            _root.RowCount = 11;
            _root.Margin = Padding.Empty;
            _root.Padding = Padding.Empty;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));         // menu
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));    // header
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));    // steps
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));    // drive
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));    // options
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));    // actions
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));    // hint
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));    // list
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 22f));    // current path
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150f));   // log
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));    // status

            Control[] rows =
            {
                _menu, _headerPanel, _stepsPanel, _drivePanel, _optionsPanel,
                _actionsPanel, _hintPanel, _lv, _lblCurrent, _logPanel, _statusPanel
            };
            for (int i = 0; i < rows.Length; i++)
            {
                Control c = rows[i];
                c.Dock = DockStyle.Fill;
                c.Margin = Padding.Empty;
                _root.Controls.Add(c, 0, i);
            }

            Controls.Add(_root);
            MainMenuStrip = _menu;
        }

        private void BuildMenu()
        {
            _menu.GripStyle = ToolStripGripStyle.Hidden;
            _menu.Padding = new Padding(6, 2, 0, 2);
            _menu.Dock = DockStyle.Fill;

            _miApp = new ToolStripMenuItem();
            _miReload = new ToolStripMenuItem();
            _miReload.ShortcutKeys = Keys.F5;
            _miReload.Click += delegate { LoadDrives(null); };
            _miExit = new ToolStripMenuItem();
            _miExit.ShortcutKeys = Keys.Control | Keys.Q;
            _miExit.Click += delegate { Close(); };
            _miApp.DropDownItems.Add(_miReload);
            _miApp.DropDownItems.Add(new ToolStripSeparator());
            _miApp.DropDownItems.Add(_miExit);

            _miLang = new ToolStripMenuItem();
            _miLanguages = new ToolStripMenuItem[3];
            for (int i = 0; i < 3; i++)
            {
                Lang lang = (Lang)i;
                ToolStripMenuItem mi = new ToolStripMenuItem(L10n.NativeName(lang));
                mi.ShortcutKeys = Keys.Control | (Keys.D1 + i);
                mi.Click += delegate { ChangeLanguage(lang); };
                _miLanguages[i] = mi;
                _miLang.DropDownItems.Add(mi);
            }

            _miTheme = new ToolStripMenuItem();
            _miLight = new ToolStripMenuItem();
            _miLight.ShortcutKeys = Keys.Control | Keys.L;
            _miLight.Click += delegate { ChangeTheme(ThemeMode.Light); };
            _miDark = new ToolStripMenuItem();
            _miDark.ShortcutKeys = Keys.Control | Keys.D;
            _miDark.Click += delegate { ChangeTheme(ThemeMode.Dark); };
            _miTheme.DropDownItems.Add(_miLight);
            _miTheme.DropDownItems.Add(_miDark);

            _miRecovery = new ToolStripMenuItem();
            _miRecovery.ShortcutKeys = Keys.Control | Keys.R;
            _miRecovery.Click += delegate { OpenRecovery(); };

            _miAbout = new ToolStripMenuItem();
            _miAbout.ShortcutKeys = Keys.F1;
            _miAbout.Click += delegate { ShowAbout(); };

            _menu.Items.Add(_miApp);
            _menu.Items.Add(_miLang);
            _menu.Items.Add(_miTheme);
            _menu.Items.Add(_miRecovery);
            _menu.Items.Add(_miAbout);
        }

        private void BuildHeader()
        {
            _headerPanel = new Panel();
            _headerPanel.Padding = new Padding(18, 10, 18, 8);

            _icon.Width = 64;
            _icon.Height = 64;
            _icon.SizeMode = PictureBoxSizeMode.Zoom;
            _icon.Dock = DockStyle.Left;
            try { _icon.Image = AppIcon.Load(64).ToBitmap(); } catch { }

            Panel text = new Panel();
            text.Dock = DockStyle.Fill;
            text.Padding = new Padding(16, 2, 0, 0);

            _title.Dock = DockStyle.Top;
            _title.Height = 36;
            _title.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            _title.TextAlign = ContentAlignment.MiddleLeft;

            _subtitle.Dock = DockStyle.Top;
            _subtitle.Height = 22;
            _subtitle.Font = new Font("Segoe UI", 9.75f);
            _subtitle.TextAlign = ContentAlignment.MiddleLeft;

            text.Controls.Add(_subtitle);
            text.Controls.Add(_title);

            _headerPanel.Controls.Add(text);
            _headerPanel.Controls.Add(_icon);

            _headerPanel.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Theme.Border))
                    e.Graphics.DrawLine(p, 0, _headerPanel.Height - 1, _headerPanel.Width, _headerPanel.Height - 1);
            };
        }

        private void BuildSteps()
        {
            _stepsPanel = new Panel();
            _stepsPanel.Padding = new Padding(16, 5, 16, 0);

            _steps.Dock = DockStyle.Fill;
            _steps.WrapContents = false;
            _steps.Padding = Padding.Empty;

            for (int i = 0; i < 3; i++)
            {
                Label l = new Label();
                l.AutoSize = true;
                l.Padding = new Padding(12, 6, 12, 6);
                l.Margin = new Padding(0, 0, 8, 0);
                l.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                _chips[i] = l;
                _steps.Controls.Add(l);
            }

            _stepsPanel.Controls.Add(_steps);
        }

        private void BuildDriveRow()
        {
            _drivePanel = new Panel();
            _drivePanel.Padding = new Padding(16, 6, 16, 0);

            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;
            row.Padding = Padding.Empty;
            row.Margin = Padding.Empty;

            _lblDrive.AutoSize = true;
            _lblDrive.Margin = new Padding(0, 7, 8, 0);
            _lblDrive.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            _cmbDrive.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbDrive.FlatStyle = FlatStyle.Flat;
            _cmbDrive.Width = 560;
            _cmbDrive.Margin = new Padding(0, 2, 0, 0);
            _cmbDrive.SelectedIndexChanged += DriveChanged;

            row.Controls.Add(_lblDrive);
            row.Controls.Add(_cmbDrive);
            _drivePanel.Controls.Add(row);
        }

        private void BuildOptions()
        {
            _optionsPanel = new Panel();
            _optionsPanel.Padding = new Padding(16, 4, 16, 0);

            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;

            _chkAll.AutoSize = true;
            _chkAll.Margin = new Padding(0, 5, 24, 0);
            _chkAll.CheckedChanged += OptionsChanged;

            _chkDry.AutoSize = true;
            _chkDry.Margin = new Padding(0, 5, 0, 0);
            _chkDry.CheckedChanged += OptionsChanged;

            row.Controls.Add(_chkAll);
            row.Controls.Add(_chkDry);
            _optionsPanel.Controls.Add(row);
        }

        private void BuildActions()
        {
            _actionsPanel = new Panel();
            _actionsPanel.Padding = new Padding(16, 10, 16, 0);

            FlowLayoutPanel row = new FlowLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.WrapContents = false;

            _btnScan.AutoSize = false;
            _btnScan.Height = 32;
            _btnScan.Margin = new Padding(0, 0, 8, 0);
            _btnScan.Click += BtnScan_Click;

            _btnApply.AutoSize = false;
            _btnApply.Height = 32;
            _btnApply.Margin = new Padding(0, 0, 8, 0);
            _btnApply.Tag = "primary";
            _btnApply.Enabled = false;
            _btnApply.Click += BtnApply_Click;

            _btnCancel.AutoSize = false;
            _btnCancel.Height = 32;
            _btnCancel.Enabled = false;
            _btnCancel.Click += delegate { if (_bw.IsBusy) _bw.CancelAsync(); };

            _btnRecovery.AutoSize = false;
            _btnRecovery.Height = 32;
            _btnRecovery.Margin = new Padding(24, 0, 0, 0);
            _btnRecovery.Click += delegate { OpenRecovery(); };

            row.Controls.Add(_btnScan);
            row.Controls.Add(_btnApply);
            row.Controls.Add(_btnCancel);
            row.Controls.Add(_btnRecovery);
            _actionsPanel.Controls.Add(row);
        }

        private void BuildHint()
        {
            _hintPanel = new Panel();
            _hintPanel.Padding = new Padding(18, 2, 18, 0);

            _hint.Dock = DockStyle.Fill;
            _hint.AutoEllipsis = true;
            _hint.TextAlign = ContentAlignment.MiddleLeft;
            _hintPanel.Controls.Add(_hint);
        }

        private void BuildBody()
        {
            _lv.View = View.Details;
            _lv.FullRowSelect = true;
            _lv.GridLines = false;
            _lv.HideSelection = false;
            _lv.BorderStyle = BorderStyle.FixedSingle;
            _lv.Columns.Add("", 760);
            _lv.Columns.Add("", 110);
            _lv.Padding = new Padding(0);
        }

        private void BuildFooter()
        {
            _lblCurrent.Dock = DockStyle.Fill;
            _lblCurrent.Padding = new Padding(18, 0, 18, 0);
            _lblCurrent.TextAlign = ContentAlignment.MiddleLeft;
            _lblCurrent.AutoEllipsis = true;
            _lblCurrent.Font = new Font("Segoe UI", 8.5f);

            // ---- log ----
            _logPanel = new Panel();
            _logPanel.Padding = new Padding(18, 2, 18, 8);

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

            Panel logHost = new Panel();
            logHost.Dock = DockStyle.Fill;
            logHost.Padding = new Padding(0, 2, 0, 0);
            logHost.Controls.Add(_log);

            _logPanel.Controls.Add(logHost);
            _logPanel.Controls.Add(_logTitle);

            // ---- status ----
            _statusPanel = new Panel();
            _statusPanel.Padding = new Padding(18, 2, 18, 4);

            _lblStatus.Dock = DockStyle.Top;
            _lblStatus.Height = 22;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            _busy.Dock = DockStyle.Bottom;

            _statusPanel.Controls.Add(_lblStatus);
            _statusPanel.Controls.Add(_busy);
        }

        // =====================================================================
        //  localization + theme
        // =====================================================================

        private void ApplyLanguage(bool initial)
        {
            SuspendLayout();
            try
            {
                L10n.Current = Settings.Language;

                bool rtl = L10n.IsRtl;
                RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No;
                _title.TextAlign = rtl ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                _subtitle.TextAlign = _title.TextAlign;
                _lblStatus.TextAlign = _title.TextAlign;
                _lblCurrent.TextAlign = _title.TextAlign;
                _hint.TextAlign = _title.TextAlign;

                _icon.Dock = rtl ? DockStyle.Right : DockStyle.Left;
                Panel headerText = _title.Parent as Panel;
                if (headerText != null)
                    headerText.Padding = rtl ? new Padding(0, 2, 16, 0) : new Padding(16, 2, 0, 0);

                _miApp.Text = L10n.S("menu.app");
                _miReload.Text = L10n.S("menu.reload");
                _miExit.Text = L10n.S("menu.exit");
                _miLang.Text = L10n.S("menu.lang");
                _miTheme.Text = L10n.S("menu.theme");
                _miLight.Text = L10n.S("menu.themeLight");
                _miDark.Text = L10n.S("menu.themeDark");
                _miAbout.Text = L10n.S("menu.about");
                _miRecovery.Text = L10n.S("menu.recovery");
                for (int i = 0; i < 3; i++) _miLanguages[i].Checked = ((int)L10n.Current == i);
                _miLight.Checked = Settings.Theme == ThemeMode.Light;
                _miDark.Checked = Settings.Theme == ThemeMode.Dark;

                _title.Text = L10n.AppName;
                _subtitle.Text = L10n.S("app.subtitle");

                _chips[0].Text = L10n.S("step.1");
                _chips[1].Text = L10n.S("step.2");
                _chips[2].Text = L10n.S("step.3");

                _lblDrive.Text = L10n.S("drive.label");
                _chkAll.Text = L10n.S("opt.all");
                _chkDry.Text = L10n.S("opt.dry");
                _btnScan.Text = L10n.S("btn.scan");
                _btnApply.Text = L10n.S("btn.apply");
                _btnCancel.Text = L10n.S("btn.cancel");
                _btnRecovery.Text = L10n.S("menu.recovery") + "…";
                _logTitle.Text = L10n.S("log.title");

                _lv.Columns[0].Text = L10n.S("col.path");
                _lv.Columns[1].Text = L10n.S("col.attr");

                SizeButton(_btnScan, 120);
                SizeButton(_btnApply, 230);
                SizeButton(_btnCancel, 90);
                SizeButton(_btnRecovery, 130);

                if (initial)
                {
                    _lblStatus.Text = L10n.S("status.ready");
                    Log(L10n.S("log.ready"));
                }
                else
                {
                    RefreshDriveLabels();
                }

                RefreshHint();
                RefreshSteps();
                FitColumns();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void ChangeLanguage(Lang lang)
        {
            if (Settings.Language == lang) return;
            Settings.Language = lang;
            Settings.Save();
            ApplyLanguage(false);
            ApplyTheme();
        }

        private void ChangeTheme(ThemeMode mode)
        {
            if (Settings.Theme == mode) return;
            Settings.Theme = mode;
            Settings.Save();
            ApplyLanguage(false);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            Theme.Set(Settings.Theme);
            Theme.ApplyForm(this);

            _root.BackColor = Theme.Bg;
            _headerPanel.BackColor = Theme.Surface;
            _stepsPanel.BackColor = Theme.Bg;
            _drivePanel.BackColor = Theme.Bg;
            _optionsPanel.BackColor = Theme.Bg;
            _actionsPanel.BackColor = Theme.Surface;
            _hintPanel.BackColor = Theme.Bg;
            _logPanel.BackColor = Theme.Surface;
            _statusPanel.BackColor = Theme.Surface;

            _title.ForeColor = Theme.Text;
            _subtitle.ForeColor = Theme.SubText;
            _hint.ForeColor = Theme.SubText;
            _lblDrive.ForeColor = Theme.Text;
            _lblCurrent.ForeColor = Theme.SubText;
            _lblStatus.ForeColor = Theme.Text;
            _logTitle.ForeColor = Theme.SubText;

            _log.BackColor = Theme.InputBg;
            _log.ForeColor = Theme.Text;
            _cmbDrive.BackColor = Theme.InputBg;
            _cmbDrive.ForeColor = Theme.Text;

            _headerPanel.Invalidate();
            _busy.Invalidate();
            RefreshSteps();
        }

        private static void SizeButton(Button b, int minWidth)
        {
            Size sz = TextRenderer.MeasureText(b.Text, b.Font);
            b.Width = Math.Max(minWidth, sz.Width + 36);
        }

        // =====================================================================
        //  drives
        // =====================================================================

        private void LoadDrives(string preselect)
        {
            if (!string.IsNullOrEmpty(preselect))
            {
                string normalized = Engine.NormalizeRoot(preselect);
                if (normalized != null) preselect = normalized;
            }

            string previous = preselect;
            if (string.IsNullOrEmpty(previous))
            {
                DriveItem cur = _cmbDrive.SelectedItem as DriveItem;
                if (cur != null) previous = cur.Root;
            }

            _cmbDrive.BeginUpdate();
            _cmbDrive.Items.Clear();
            int select = -1;
            try
            {
                DriveInfo[] all = DriveInfo.GetDrives();
                for (int i = 0; i < all.Length; i++)
                {
                    DriveInfo d = all[i];
                    try
                    {
                        if (!d.IsReady) continue;
                        if (d.DriveType == DriveType.NoRootDirectory) continue;
                        DriveItem it = new DriveItem(d.RootDirectory.FullName, BuildDriveText(d));
                        _cmbDrive.Items.Add(it);
                        if (!string.IsNullOrEmpty(previous) &&
                            string.Equals(it.Root, previous, StringComparison.OrdinalIgnoreCase))
                            select = _cmbDrive.Items.Count - 1;
                    }
                    catch { }
                }
            }
            catch { }
            _cmbDrive.EndUpdate();

            _cmbDrive.SelectedIndex = select;   // -1 => user must pick a drive first
            InvalidateScan();
        }

        private string BuildDriveText(DriveInfo d)
        {
            string label = "";
            try { label = d.VolumeLabel; } catch { }
            if (string.IsNullOrEmpty(label)) label = L10n.S("drive.unlabeled");
            string size = "";
            try { size = (d.TotalSize / 1073741824.0).ToString("0.#") + " GB"; } catch { }
            string fmt = "";
            try { fmt = d.DriveFormat; } catch { }
            return string.Format("{0}   [{1}]   {2}   {3}", d.Name, label, fmt, size);
        }

        private void RefreshDriveLabels()
        {
            for (int i = 0; i < _cmbDrive.Items.Count; i++)
            {
                DriveItem cur = _cmbDrive.Items[i] as DriveItem;
                if (cur == null) continue;
                try { cur.Text = BuildDriveText(new DriveInfo(cur.Root)); }
                catch { }
            }
            _cmbDrive.Invalidate();
        }

        private void DriveChanged(object sender, EventArgs e)
        {
            DriveItem it = _cmbDrive.SelectedItem as DriveItem;
            _rootPath = it != null ? it.Root : null;
            InvalidateScan();
        }

        private void OptionsChanged(object sender, EventArgs e)
        {
            if (_bw.IsBusy) return;
            InvalidateScan();
        }

        /// <summary>A new drive or new options invalidate any previous scan.</summary>
        private void InvalidateScan()
        {
            _scanValid = false;
            _applied = false;
            _found.Clear();
            _lv.Items.Clear();

            bool hasDrive = _cmbDrive.SelectedIndex >= 0;
            _btnApply.Enabled = false;
            _btnScan.Enabled = hasDrive && !_bw.IsBusy;
            if (hasDrive) _lblStatus.Text = L10n.S("status.ready");

            RefreshHint();
            RefreshSteps();
        }

        private void RefreshHint()
        {
            bool hasDrive = _cmbDrive.SelectedIndex >= 0;
            if (_applied) _hint.Text = L10n.S("hint.applied");
            else if (_scanValid && _found.Count > 0) _hint.Text = L10n.F("hint.apply", _found.Count);
            else if (hasDrive) _hint.Text = L10n.S("hint.scan");
            else _hint.Text = L10n.S("hint.pickDrive");
        }

        private void RefreshSteps()
        {
            if (_applied) _activeStep = 3;
            else if (_scanValid && _found.Count > 0) _activeStep = 3;
            else if (_cmbDrive.SelectedIndex >= 0) _activeStep = 2;
            else _activeStep = 1;

            for (int i = 0; i < _chips.Length; i++)
            {
                bool active = (i + 1) == _activeStep;
                _chips[i].BackColor = active ? Theme.Accent : Theme.ChipBg;
                _chips[i].ForeColor = active ? Theme.AccentText : Theme.ChipText;
            }
        }

        // =====================================================================
        //  scan
        // =====================================================================

        private void BtnScan_Click(object sender, EventArgs e)
        {
            if (_bw.IsBusy) return;

            DriveItem it = _cmbDrive.SelectedItem as DriveItem;
            if (it == null)
            {
                MessageBox.Show(this, L10n.S("msg.needDrive.body"), L10n.S("msg.needDrive.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _rootPath = it.Root;
            _found = new List<string>();
            _lv.Items.Clear();
            _scanValid = false;
            _applied = false;
            _btnApply.Enabled = false;
            _btnScan.Enabled = false;
            _btnCancel.Enabled = true;
            _busy.Start();

            Log(L10n.F("log.drive", _rootPath, Engine.DescribeDrive(_rootPath)));
            Log(L10n.F("log.started", _rootPath));
            _lblStatus.Text = L10n.F("status.scanning", 0, 0);

            _bw.RunWorkerAsync(new object[] { _rootPath, _chkAll.Checked });
            RefreshSteps();
        }

        private void Bw_DoWork(object sender, DoWorkEventArgs e)
        {
            object[] args = (object[])e.Argument;
            try
            {
                e.Result = Engine.Scan((string)args[0], (bool)args[1], _bw);
            }
            catch (OperationCanceledException)
            {
                e.Cancel = true;
            }
        }

        private void Bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            object[] p = (object[])e.UserState;
            _lblStatus.Text = L10n.F("status.scanning", p[0], p[1]);
            _lblCurrent.Text = Shorten((string)p[2], 130);
        }

        private void Bw_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            _busy.Stop();
            _btnScan.Enabled = _cmbDrive.SelectedIndex >= 0;
            _btnCancel.Enabled = false;
            _lblCurrent.Text = "";

            if (e.Cancelled)
            {
                _lblStatus.Text = L10n.S("status.cancelled");
                Log(L10n.S("log.cancelled"));
                RefreshHint();
                RefreshSteps();
                return;
            }
            if (e.Error != null)
            {
                _lblStatus.Text = L10n.F("log.error", e.Error.Message, "");
                Log(L10n.F("log.error", e.Error.Message, e.Error.GetType().Name));
                RefreshHint();
                RefreshSteps();
                return;
            }

            ScanResult r = (ScanResult)e.Result;
            _found = r.Items;
            _scanValid = true;

            _lv.BeginUpdate();
            int shown = Math.Min(_found.Count, MaxRows);
            for (int i = 0; i < shown; i++)
            {
                ListViewItem li = new ListViewItem(_found[i]);
                li.SubItems.Add(Engine.AttrCode(Engine.Attr(_found[i])));
                _lv.Items.Add(li);
            }
            _lv.EndUpdate();

            _lblStatus.Text = L10n.F("status.scanDone", _found.Count, r.Scanned);
            Log(L10n.F("log.scanDone", _found.Count, r.Scanned));
            if (r.Errors.Count > 0) Log(L10n.F("log.accessErrors", r.Errors.Count));
            if (_found.Count > shown) Log(L10n.F("log.limit", shown));

            if (_found.Count == 0)
            {
                Log(L10n.S("log.nothing"));
                MessageBox.Show(this, L10n.S("msg.nothing.body"), L10n.S("msg.nothing.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _btnApply.Enabled = true;
                Log(L10n.S("log.hintApply"));
            }

            RefreshHint();
            RefreshSteps();
        }

        // =====================================================================
        //  apply
        // =====================================================================

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (!_scanValid || _found.Count == 0) return;

            if (_chkDry.Checked)
            {
                Log(L10n.S("log.dryRun"));
                MessageBox.Show(this, L10n.S("msg.dry.body"), L10n.S("msg.dry.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string msg = L10n.F("msg.confirm.body", _found.Count);
            DialogResult dr = MessageBox.Show(this, msg, L10n.S("msg.confirm.title"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes)
            {
                Log(L10n.S("log.confirmCancelled"));
                return;
            }

            _btnApply.Enabled = false;
            _btnScan.Enabled = false;
            Cursor = Cursors.WaitCursor;
            _busy.Start();

            string backup = Engine.WriteBackup(_rootPath, _found);
            if (backup != null) Log(L10n.F("log.backup", backup));
            else Log(L10n.S("log.backupFail"));

            int failed = 0;
            int logged = 0;
            int ok = Engine.Apply(_found, out failed, delegate(string path, Exception ex)
            {
                logged++;
                if (logged <= 50) Log(L10n.F("log.error", path, ex.Message));
            });

            _busy.Stop();
            Cursor = Cursors.Default;
            _btnScan.Enabled = _cmbDrive.SelectedIndex >= 0;

            _lv.BeginUpdate();
            for (int i = 0; i < _lv.Items.Count; i++)
            {
                ListViewItem li = _lv.Items[i];
                if (li.SubItems.Count > 1) li.SubItems[1].Text = Engine.AttrCode(Engine.Attr(li.Text));
            }
            _lv.EndUpdate();

            _applied = true;
            _scanValid = false;   // a new scan is required before another apply
            _btnApply.Enabled = false;
            _lblStatus.Text = L10n.F("status.applied", ok, failed);
            Log(L10n.F("log.applied", ok, failed));
            Log(L10n.S("log.refresh"));
            RefreshHint();
            RefreshSteps();

            if (failed > 0)
                MessageBox.Show(this, L10n.F("msg.done.warn", ok, failed), L10n.S("msg.done.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show(this, L10n.F("msg.done.ok", ok), L10n.S("msg.done.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================================
        //  misc
        // =====================================================================

        private void ShowAbout()
        {
            using (AboutForm f = new AboutForm())
            {
                f.ShowDialog(this);
            }
        }

        private void OpenRecovery()
        {
            if (_bw.IsBusy)
            {
                MessageBox.Show(this, L10n.S("rec.msg.busy"), L10n.S("rec.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (RecoveryForm f = new RecoveryForm())
            {
                f.ShowDialog(this);
            }
        }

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

        private void FitColumns()
        {
            if (_lv.Columns.Count < 2) return;
            int attr = 100;
            int path = Math.Max(200, _lv.ClientSize.Width - attr - 30);
            _lv.Columns[0].Width = path;
            _lv.Columns[1].Width = attr;
        }
    }

    internal sealed class DriveItem
    {
        public string Root;
        public string Text;
        public DriveItem(string root, string text) { Root = root; Text = text; }
        public override string ToString() { return Text; }
    }

    /// <summary>Thin animated accent bar used as a busy indicator in both themes.</summary>
    internal sealed class BusyBar : Control
    {
        private readonly Timer _timer = new Timer();
        private int _pos;
        private bool _running;

        public BusyBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 6;
            _timer.Interval = 25;
            _timer.Tick += delegate
            {
                if (!_running) return;
                _pos += 4;
                if (_pos > Width) _pos = -Math.Max(40, Width / 5);
                Invalidate();
            };
        }

        public void Start()
        {
            _running = true;
            _pos = -Math.Max(40, Width / 5);
            _timer.Start();
            Invalidate();
        }

        public void Stop()
        {
            _running = false;
            _timer.Stop();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.SurfaceAlt);
            if (!_running) return;
            int w = Math.Max(40, Width / 5);
            using (SolidBrush b = new SolidBrush(Theme.Accent))
                e.Graphics.FillRectangle(b, _pos, 1, w, Math.Max(1, Height - 2));
        }
    }
}
