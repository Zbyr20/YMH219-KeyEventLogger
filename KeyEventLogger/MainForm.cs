using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using KeyEventLogger.Logging;

namespace KeyEventLogger
{
    /// <summary>
    /// Eğitsel klavye olayı kaydedici.
    /// GÜVENLİK SINIRI: Olaylar yalnızca bu formun KeyDown/KeyUp/KeyPress olaylarından gelir
    /// (KeyPreview = true). Global hook, arka plan çalışması, ağ gönderimi YOKTUR.
    /// Form odakta değilken Windows bu olayları zaten bu uygulamaya iletmez.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int TopKeyCount = 8;

        private readonly KeyEventLog _log = new KeyEventLog();
        private bool _filterActive;
        private List<KeyEventRecord> _filteredView = new List<KeyEventRecord>();

        public MainForm()
        {
            InitializeComponent();

            _log.RecordAdded += Log_RecordAdded;
            _log.RecordingStateChanged += Log_RecordingStateChanged;
            _log.Cleared += Log_Cleared;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            dtpFrom.Value = now.AddMinutes(-10);
            dtpTo.Value = now.AddHours(1);

            UpdateRecordingIndicator();
            UpdateStatistics();
            UpdateFilterInfo();
        }

        // ------------------------------------------------------------ klavye olayları

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (chkKeyDown.Checked)
                _log.Add(KeyEventRecord.FromKeyEvent(KeyEventKind.KeyDown, e));
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (chkKeyUp.Checked)
                _log.Add(KeyEventRecord.FromKeyEvent(KeyEventKind.KeyUp, e));
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (chkKeyPress.Checked)
                _log.Add(KeyEventRecord.FromKeyPress(e));
        }

        // ------------------------------------------------------------ log olayları

        private void Log_RecordAdded(object sender, KeyEventRecord record)
        {
            // Filtre açıkken yeni kayıt listeye eklenmez; filtre kaldırılınca görünür.
            if (!_filterActive)
            {
                lstLog.Items.Add(record);
                lstLog.TopIndex = Math.Max(0, lstLog.Items.Count - 1);   // otomatik en alta kaydır
            }
            UpdateStatistics();
        }

        private void Log_RecordingStateChanged(object sender, EventArgs e)
        {
            UpdateRecordingIndicator();
        }

        private void Log_Cleared(object sender, EventArgs e)
        {
            _filterActive = false;
            _filteredView.Clear();
            lstLog.Items.Clear();
            UpdateStatistics();
            UpdateFilterInfo();
        }

        // ------------------------------------------------------------ butonlar

        private void BtnStart_Click(object sender, EventArgs e)
        {
            _log.Start();
            txtTest.Focus();
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            _log.Stop();
            txtTest.Focus();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (_log.Count == 0)
            {
                txtTest.Focus();
                return;
            }

            DialogResult answer = MessageBox.Show(
                _log.Count + " kayıt silinecek. Emin misiniz?", "Temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                _log.Clear();
                txtTest.Clear();
            }
            txtTest.Focus();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            IReadOnlyList<KeyEventRecord> toSave = _filterActive ? _filteredView : _log.Records;

            if (toSave.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog.FileName = "key-events-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                LogFileWriter.Save(saveFileDialog.FileName, toSave);
                lblStatusBar.Text = toSave.Count + " kayıt kaydedildi: " + saveFileDialog.FileName;
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Bu konuma yazma izniniz yok. Başka bir klasör seçin.");
            }
            catch (IOException ex)
            {
                ShowError("Dosya yazılamadı: " + ex.Message);
            }
            txtTest.Focus();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            _filteredView = _log.Filter(dtpFrom.Value, dtpTo.Value);
            _filterActive = true;
            ReloadList(_filteredView);
            UpdateFilterInfo();
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            _filterActive = false;
            _filteredView.Clear();
            ReloadList(_log.Records);
            UpdateFilterInfo();
        }

        // ------------------------------------------------------------ odak durumu

        private void MainForm_Activated(object sender, EventArgs e)
        {
            lblFocus.Text = "Pencere odakta";
            lblFocus.ForeColor = Color.DarkGreen;
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            lblFocus.Text = "Pencere odakta değil — tuşlar yakalanmıyor";
            lblFocus.ForeColor = Color.DarkRed;
        }

        // ------------------------------------------------------------ yardımcılar

        private void ReloadList(IEnumerable<KeyEventRecord> records)
        {
            lstLog.BeginUpdate();
            lstLog.Items.Clear();
            foreach (KeyEventRecord r in records) lstLog.Items.Add(r);
            lstLog.EndUpdate();
            if (lstLog.Items.Count > 0) lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void UpdateRecordingIndicator()
        {
            bool on = _log.IsRecording;
            lblRecordState.Text = on ? "●  KAYIT AKTİF" : "■  KAYIT DURDU";
            lblRecordState.BackColor = on ? Color.FromArgb(200, 40, 40) : Color.DimGray;
            btnStart.Enabled = !on;
            btnStop.Enabled = on;
            Text = on ? "YMH219 - Key Event Logger  [KAYITTA]" : "YMH219 - Key Event Logger";

            if (on && _log.RecordingStartedAt.HasValue)
                lblStatusBar.Text = "Kayıt başladı: " + _log.RecordingStartedAt.Value.ToString("HH:mm:ss");
            else if (!on)
                lblStatusBar.Text = "Kayıt durduruldu.";
        }

        private void UpdateStatistics()
        {
            lblTotal.Text = "Toplam kayıt: " + _log.Count;
            lblDownCount.Text = "KeyDown: " + _log.CountOf(KeyEventKind.KeyDown);
            lblUpCount.Text = "KeyUp: " + _log.CountOf(KeyEventKind.KeyUp);
            lblPressCount.Text = "KeyPress: " + _log.CountOf(KeyEventKind.KeyPress);

            lstTopKeys.BeginUpdate();
            lstTopKeys.Items.Clear();
            foreach (KeyStat s in _log.TopKeys(TopKeyCount)) lstTopKeys.Items.Add(s);
            lstTopKeys.EndUpdate();
        }

        private void UpdateFilterInfo()
        {
            lblFilterInfo.Text = _filterActive
                ? "Filtre açık: " + _filteredView.Count + " kayıt gösteriliyor"
                : "Filtre kapalı (tüm kayıtlar)";
            lblFilterInfo.ForeColor = _filterActive ? Color.DarkOrange : SystemColors.ControlText;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
