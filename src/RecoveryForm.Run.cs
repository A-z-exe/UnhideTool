using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace UnhideTool
{
    internal sealed partial class RecoveryForm
    {
        // =====================================================================
        //  start / worker
        // =====================================================================

        private void StartRecovery(object sender, EventArgs e)
        {
            if (_bw.IsBusy) return;

            bool raw = _rdoDrive.Checked;
            string sourceId;
            string sourceDisplay;
            if (raw)
            {
                RecoveryDrive d = _cmbDrive.SelectedItem as RecoveryDrive;
                if (d == null)
                {
                    Info("rec.msg.needSource.title", "rec.msg.needSource.body");
                    return;
                }
                sourceId = d.Letter;
                sourceDisplay = d.Letter + ":";
            }
            else
            {
                string p = _txtImage.Text.Trim().Trim('"');
                if (p.Length == 0 || !File.Exists(p))
                {
                    Info("rec.msg.needSource.title", "rec.msg.needSource.body");
                    return;
                }
                sourceId = Path.GetFullPath(p);
                sourceDisplay = sourceId;
            }

            string outDir = _txtOutput.Text.Trim().Trim('"');
            if (outDir.Length == 0)
            {
                Info("rec.msg.needOutput.title", "rec.msg.needOutput.body");
                return;
            }
            if (!_chkImages.Checked && !_chkVideos.Checked)
            {
                Info("rec.msg.needType.title", "rec.msg.needType.body");
                return;
            }
            try { outDir = Path.GetFullPath(outDir); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, L10n.S("rec.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (raw)
            {
                string outRoot = Path.GetPathRoot(outDir);
                string srcRoot = sourceId + ":\\";
                if (!string.IsNullOrEmpty(outRoot) && string.Equals(outRoot, srcRoot, StringComparison.OrdinalIgnoreCase))
                {
                    Info("rec.msg.conflict.title", "rec.msg.conflict.body");
                    return;
                }
            }

            if (MessageBox.Show(this, L10n.F("rec.msg.confirm.body", sourceDisplay, outDir, L10n.S("rec.msg.confirm.readOnly")),
                    L10n.S("rec.msg.confirm.title"), MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.OK)
            {
                return;
            }

            RecoveryOptions opt = new RecoveryOptions();
            opt.IncludeImages = _chkImages.Checked;
            opt.IncludeVideos = _chkVideos.Checked;
            opt.OrganizeByDate = _chkOrganize.Checked;
            opt.SkipDuplicates = _chkDedupe.Checked;

            _cancelRequested = false;
            _lv.Items.Clear();
            _bar.Value = 0;
            _lblCurrent.Text = "";
            _lblStatus.Text = L10n.S("rec.status.starting");
            _lastOutput = outDir;
            UpdateRunningState(true);
            Log(L10n.F("rec.log.start", sourceDisplay, outDir));
            _bw.RunWorkerAsync(new object[] { sourceId, raw, outDir, opt });
        }

        private void Bw_DoWork(object sender, DoWorkEventArgs e)
        {
            object[] a = (object[])e.Argument;
            try
            {
                string id = (string)a[0];
                bool raw = (bool)a[1];
                string outDir = (string)a[2];
                RecoveryOptions opt = (RecoveryOptions)a[3];
                RecoverySource source = raw ? RecoverySource.OpenVolume(id) : RecoverySource.OpenFile(id, id);
                e.Result = RecoveryEngine.Run(source, outDir, opt, delegate(RecoveryProgress p)
                {
                    try { _bw.ReportProgress(0, p); } catch { }
                }, delegate { return _cancelRequested; });
            }
            catch (Exception ex)
            {
                e.Result = ex;
            }
        }

        private void Bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            RecoveryProgress p = e.UserState as RecoveryProgress;
            if (p == null) return;
            int value = 0;
            if (p.Stage == "scanning")
            {
                value = p.BytesTotal > 0 ? (int)Math.Min(1000L, p.BytesDone * 1000L / p.BytesTotal) : 0;
                _lblStatus.Text = L10n.F("rec.status.scanning", RecoverySource.FormatSize(p.BytesDone),
                    RecoverySource.FormatSize(p.BytesTotal), (value / 10).ToString(CultureInfo.InvariantCulture), p.FilesFound);
                _lblCurrent.Text = "";
            }
            else if (p.Stage == "recovering")
            {
                value = p.FilesTotal > 0 ? (int)Math.Min(1000L, (long)p.FilesDone * 1000L / p.FilesTotal) : 1000;
                _lblStatus.Text = L10n.F("rec.status.recovering", p.FilesDone, p.FilesTotal, p.FilesFound, RecoverySource.FormatSize(p.BytesRecovered));
                _lblCurrent.Text = Shorten(p.Current, 110);
            }
            else
            {
                value = 1000;
                _lblStatus.Text = L10n.S("rec.status.writing");
            }
            if (value < _bar.Minimum) value = _bar.Minimum;
            if (value > _bar.Maximum) value = _bar.Maximum;
            _bar.Value = value;
        }

        private void Bw_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_closeWhenDone)
            {
                _closeWhenDone = false;
                Close();
                return;
            }
            UpdateRunningState(false);
            _lblCurrent.Text = "";

            Exception ex = e.Error;
            if (ex == null && e.Result is Exception) ex = (Exception)e.Result;
            if (ex != null)
            {
                string msg;
                if (ex is RecoveryAccessException || ex is UnauthorizedAccessException)
                {
                    msg = L10n.S("rec.msg.access.body");
                }
                else
                {
                    msg = ex.Message;
                    if (msg != null && msg.IndexOf("Access", StringComparison.OrdinalIgnoreCase) >= 0)
                        msg = msg + "\n\n" + L10n.S("rec.msg.access.body");
                }
                _lblStatus.Text = L10n.F("rec.status.failed", Shorten(ex.Message, 90));
                Log(L10n.F("rec.status.failed", ex.Message));
                MessageBox.Show(this, msg, L10n.S("rec.msg.access.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RecoveryResult r = e.Result as RecoveryResult;
            if (r == null) return;

            _lastOutput = r.OutputDirectory;
            FillResults(r);

            if (r.Cancelled)
            {
                _lblStatus.Text = L10n.S("rec.status.cancelled");
                Log(L10n.S("rec.status.cancelled"));
                return;
            }

            _bar.Value = _bar.Maximum;
            _lblStatus.Text = L10n.F("rec.status.done", r.Recovered.Count, RecoverySource.FormatSize(r.BytesRecovered));
            Log(L10n.F("rec.log.done", r.Recovered.Count, r.CandidatesFound, r.Duplicates.Count, r.Failed.Count, r.Nested.Count, r.Elapsed.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)));
            if (r.ReportPath.Length > 0) Log(L10n.F("rec.log.report", r.ReportPath));
            for (int i = 0; i < r.Errors.Count && i < 20; i++) Log("  " + r.Errors[i]);
            UpdateRunningState(false);
            if (r.CandidatesFound == 0 && r.CandidatesRejected == 0)
                Log(L10n.S("rec.log.nothing"));

            string details = L10n.F("rec.msg.done.body", r.Recovered.Count, RecoverySource.FormatSize(r.BytesRecovered),
                r.Duplicates.Count, r.Failed.Count, r.Nested.Count, r.ReportPath.Length > 0 ? r.ReportPath : r.OutputDirectory);
            MessageBox.Show(this, details, L10n.S("rec.msg.done.title"), MessageBoxButtons.OK,
                r.Failed.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void Info(string titleKey, string bodyKey)
        {
            MessageBox.Show(this, L10n.S(bodyKey), L10n.S(titleKey), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FillResults(RecoveryResult r)
        {
            _lv.BeginUpdate();
            try
            {
                _lv.Items.Clear();
                int shown = 0;
                List<RecoveredItem>[] groups = { r.Recovered, r.Duplicates, r.Failed, r.Nested };
                for (int g = 0; g < groups.Length && shown < MaxRows; g++)
                {
                    List<RecoveredItem> list = groups[g];
                    for (int i = 0; i < list.Count && shown < MaxRows; i++, shown++)
                    {
                        RecoveredItem it = list[i];
                        string name = it.RelativePath.Length > 0 ? it.RelativePath : "f" + it.Offset.ToString(CultureInfo.InvariantCulture) + "." + it.Ext;
                        ListViewItem li = new ListViewItem(name);
                        li.SubItems.Add(it.Ext);
                        li.SubItems.Add(it.SizeText);
                        li.SubItems.Add(it.Date.HasValue ? it.Date.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) : "-");
                        li.SubItems.Add(L10n.S("rec.state." + it.Status));
                        if (it.Status == "recovered")
                        {
                            try { li.Tag = Path.Combine(r.OutputDirectory, it.RelativePath); } catch { }
                        }
                        _lv.Items.Add(li);
                    }
                }
            }
            finally
            {
                _lv.EndUpdate();
            }
        }
    }
}
