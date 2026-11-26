namespace KeyEventLogger
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblRecordState = new System.Windows.Forms.Label();
            this.chkKeyDown = new System.Windows.Forms.CheckBox();
            this.chkKeyUp = new System.Windows.Forms.CheckBox();
            this.chkKeyPress = new System.Windows.Forms.CheckBox();
            this.grpTest = new System.Windows.Forms.GroupBox();
            this.lblTestHint = new System.Windows.Forms.Label();
            this.txtTest = new System.Windows.Forms.TextBox();
            this.lblSafety = new System.Windows.Forms.Label();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDownCount = new System.Windows.Forms.Label();
            this.lblUpCount = new System.Windows.Forms.Label();
            this.lblPressCount = new System.Windows.Forms.Label();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.lstTopKeys = new System.Windows.Forms.ListBox();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblFilterInfo = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblFocus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusBar = new System.Windows.Forms.ToolStripStatusLabel();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.grpControl.SuspendLayout();
            this.grpTest.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // grpControl
            //
            this.grpControl.Controls.Add(this.btnStart);
            this.grpControl.Controls.Add(this.btnStop);
            this.grpControl.Controls.Add(this.btnClear);
            this.grpControl.Controls.Add(this.btnSave);
            this.grpControl.Controls.Add(this.lblRecordState);
            this.grpControl.Controls.Add(this.chkKeyDown);
            this.grpControl.Controls.Add(this.chkKeyUp);
            this.grpControl.Controls.Add(this.chkKeyPress);
            this.grpControl.Location = new System.Drawing.Point(12, 12);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(300, 190);
            this.grpControl.TabIndex = 0;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "Kontrol";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(15, 25);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(130, 32);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "▶ Başlat";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Location = new System.Drawing.Point(155, 25);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(130, 32);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "■ Durdur";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(15, 63);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 32);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(155, 63);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Kaydet (.txt)";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // lblRecordState
            //
            this.lblRecordState.BackColor = System.Drawing.Color.DimGray;
            this.lblRecordState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecordState.ForeColor = System.Drawing.Color.White;
            this.lblRecordState.Location = new System.Drawing.Point(15, 104);
            this.lblRecordState.Name = "lblRecordState";
            this.lblRecordState.Size = new System.Drawing.Size(270, 34);
            this.lblRecordState.TabIndex = 4;
            this.lblRecordState.Text = "■  KAYIT DURDU";
            this.lblRecordState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // chkKeyDown
            //
            this.chkKeyDown.AutoSize = true;
            this.chkKeyDown.Checked = true;
            this.chkKeyDown.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkKeyDown.Location = new System.Drawing.Point(15, 152);
            this.chkKeyDown.Name = "chkKeyDown";
            this.chkKeyDown.Size = new System.Drawing.Size(77, 19);
            this.chkKeyDown.TabIndex = 5;
            this.chkKeyDown.Text = "KeyDown";
            this.chkKeyDown.UseVisualStyleBackColor = true;
            //
            // chkKeyUp
            //
            this.chkKeyUp.AutoSize = true;
            this.chkKeyUp.Location = new System.Drawing.Point(110, 152);
            this.chkKeyUp.Name = "chkKeyUp";
            this.chkKeyUp.Size = new System.Drawing.Size(61, 19);
            this.chkKeyUp.TabIndex = 6;
            this.chkKeyUp.Text = "KeyUp";
            this.chkKeyUp.UseVisualStyleBackColor = true;
            //
            // chkKeyPress
            //
            this.chkKeyPress.AutoSize = true;
            this.chkKeyPress.Location = new System.Drawing.Point(195, 152);
            this.chkKeyPress.Name = "chkKeyPress";
            this.chkKeyPress.Size = new System.Drawing.Size(73, 19);
            this.chkKeyPress.TabIndex = 7;
            this.chkKeyPress.Text = "KeyPress";
            this.chkKeyPress.UseVisualStyleBackColor = true;
            //
            // grpTest
            //
            this.grpTest.Controls.Add(this.lblTestHint);
            this.grpTest.Controls.Add(this.txtTest);
            this.grpTest.Location = new System.Drawing.Point(12, 210);
            this.grpTest.Name = "grpTest";
            this.grpTest.Size = new System.Drawing.Size(300, 190);
            this.grpTest.TabIndex = 1;
            this.grpTest.TabStop = false;
            this.grpTest.Text = "Deneme Alanı";
            //
            // lblTestHint
            //
            this.lblTestHint.Location = new System.Drawing.Point(15, 22);
            this.lblTestHint.Name = "lblTestHint";
            this.lblTestHint.Size = new System.Drawing.Size(270, 36);
            this.lblTestHint.TabIndex = 0;
            this.lblTestHint.Text = "Kayıt aktifken buraya (veya pencerenin herhangi bir yerine) yazın.";
            //
            // txtTest
            //
            this.txtTest.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtTest.Location = new System.Drawing.Point(15, 60);
            this.txtTest.Multiline = true;
            this.txtTest.Name = "txtTest";
            this.txtTest.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTest.Size = new System.Drawing.Size(270, 115);
            this.txtTest.TabIndex = 1;
            //
            // lblSafety
            //
            this.lblSafety.ForeColor = System.Drawing.Color.DimGray;
            this.lblSafety.Location = new System.Drawing.Point(12, 410);
            this.lblSafety.Name = "lblSafety";
            this.lblSafety.Size = new System.Drawing.Size(300, 120);
            this.lblSafety.TabIndex = 2;
            this.lblSafety.Text = "Güvenlik sınırı: Bu uygulama yalnızca kendi penceresi aktifken olay yakalar. " +
    "Global hook, arka plan çalışması, otomatik başlatma, başka uygulamalardan veri toplama " +
    "veya ağ üzerinden gönderim yapılmaz. Kayıtlar yalnızca \"Kaydet\" ile, sizin seçtiğiniz dosyaya yazılır.";
            //
            // grpLog
            //
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Location = new System.Drawing.Point(324, 12);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(400, 548);
            this.grpLog.TabIndex = 3;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Olay Kayıtları";
            //
            // lstLog
            //
            this.lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.ItemHeight = 15;
            this.lstLog.Location = new System.Drawing.Point(3, 19);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(394, 526);
            this.lstLog.TabIndex = 0;
            this.lstLog.TabStop = false;
            //
            // grpStats
            //
            this.grpStats.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpStats.Controls.Add(this.lblTotal);
            this.grpStats.Controls.Add(this.lblDownCount);
            this.grpStats.Controls.Add(this.lblUpCount);
            this.grpStats.Controls.Add(this.lblPressCount);
            this.grpStats.Controls.Add(this.lblTopTitle);
            this.grpStats.Controls.Add(this.lstTopKeys);
            this.grpStats.Location = new System.Drawing.Point(736, 12);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(232, 300);
            this.grpStats.TabIndex = 4;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "İstatistik";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 25);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(90, 15);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Toplam kayıt: 0";
            //
            // lblDownCount
            //
            this.lblDownCount.AutoSize = true;
            this.lblDownCount.Location = new System.Drawing.Point(12, 48);
            this.lblDownCount.Name = "lblDownCount";
            this.lblDownCount.Size = new System.Drawing.Size(70, 15);
            this.lblDownCount.TabIndex = 1;
            this.lblDownCount.Text = "KeyDown: 0";
            //
            // lblUpCount
            //
            this.lblUpCount.AutoSize = true;
            this.lblUpCount.Location = new System.Drawing.Point(12, 68);
            this.lblUpCount.Name = "lblUpCount";
            this.lblUpCount.Size = new System.Drawing.Size(55, 15);
            this.lblUpCount.TabIndex = 2;
            this.lblUpCount.Text = "KeyUp: 0";
            //
            // lblPressCount
            //
            this.lblPressCount.AutoSize = true;
            this.lblPressCount.Location = new System.Drawing.Point(12, 88);
            this.lblPressCount.Name = "lblPressCount";
            this.lblPressCount.Size = new System.Drawing.Size(65, 15);
            this.lblPressCount.TabIndex = 3;
            this.lblPressCount.Text = "KeyPress: 0";
            //
            // lblTopTitle
            //
            this.lblTopTitle.AutoSize = true;
            this.lblTopTitle.Location = new System.Drawing.Point(12, 115);
            this.lblTopTitle.Name = "lblTopTitle";
            this.lblTopTitle.Size = new System.Drawing.Size(160, 15);
            this.lblTopTitle.TabIndex = 4;
            this.lblTopTitle.Text = "En sık basılan tuşlar (KeyDown):";
            //
            // lstTopKeys
            //
            this.lstTopKeys.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstTopKeys.IntegralHeight = false;
            this.lstTopKeys.ItemHeight = 15;
            this.lstTopKeys.Location = new System.Drawing.Point(12, 135);
            this.lstTopKeys.Name = "lstTopKeys";
            this.lstTopKeys.Size = new System.Drawing.Size(208, 150);
            this.lstTopKeys.TabIndex = 5;
            this.lstTopKeys.TabStop = false;
            //
            // grpFilter
            //
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.Controls.Add(this.lblFrom);
            this.grpFilter.Controls.Add(this.dtpFrom);
            this.grpFilter.Controls.Add(this.lblTo);
            this.grpFilter.Controls.Add(this.dtpTo);
            this.grpFilter.Controls.Add(this.btnFilter);
            this.grpFilter.Controls.Add(this.btnClearFilter);
            this.grpFilter.Controls.Add(this.lblFilterInfo);
            this.grpFilter.Location = new System.Drawing.Point(736, 320);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(232, 200);
            this.grpFilter.TabIndex = 5;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Tarih/Saat Filtresi";
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(12, 25);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(60, 15);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "Başlangıç:";
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(12, 45);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ShowUpDown = true;
            this.dtpFrom.Size = new System.Drawing.Size(208, 23);
            this.dtpFrom.TabIndex = 1;
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(12, 75);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(30, 15);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "Bitiş:";
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(12, 95);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ShowUpDown = true;
            this.dtpTo.Size = new System.Drawing.Size(208, 23);
            this.dtpTo.TabIndex = 3;
            //
            // btnFilter
            //
            this.btnFilter.Location = new System.Drawing.Point(12, 130);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(100, 30);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);
            //
            // btnClearFilter
            //
            this.btnClearFilter.Location = new System.Drawing.Point(120, 130);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(100, 30);
            this.btnClearFilter.TabIndex = 5;
            this.btnClearFilter.Text = "Filtreyi Kaldır";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Click += new System.EventHandler(this.BtnClearFilter_Click);
            //
            // lblFilterInfo
            //
            this.lblFilterInfo.Location = new System.Drawing.Point(12, 168);
            this.lblFilterInfo.Name = "lblFilterInfo";
            this.lblFilterInfo.Size = new System.Drawing.Size(208, 22);
            this.lblFilterInfo.TabIndex = 6;
            this.lblFilterInfo.Text = "Filtre kapalı (tüm kayıtlar)";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblFocus,
            this.lblStatusBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 568);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(980, 22);
            this.statusStrip.TabIndex = 6;
            //
            // lblFocus
            //
            this.lblFocus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblFocus.Name = "lblFocus";
            this.lblFocus.Size = new System.Drawing.Size(100, 17);
            this.lblFocus.Text = "Pencere odakta";
            //
            // lblStatusBar
            //
            this.lblStatusBar.Name = "lblStatusBar";
            this.lblStatusBar.Size = new System.Drawing.Size(40, 17);
            this.lblStatusBar.Text = "Hazır";
            //
            // saveFileDialog
            //
            this.saveFileDialog.DefaultExt = "txt";
            this.saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            this.saveFileDialog.Title = "Kayıtları Kaydet";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 590);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpTest);
            this.Controls.Add(this.lblSafety);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpStats);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.statusStrip);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(996, 629);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Key Event Logger";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Deactivate += new System.EventHandler(this.MainForm_Deactivate);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MainForm_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyUp);
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.grpTest.ResumeLayout(false);
            this.grpTest.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblRecordState;
        private System.Windows.Forms.CheckBox chkKeyDown;
        private System.Windows.Forms.CheckBox chkKeyUp;
        private System.Windows.Forms.CheckBox chkKeyPress;
        private System.Windows.Forms.GroupBox grpTest;
        private System.Windows.Forms.Label lblTestHint;
        private System.Windows.Forms.TextBox txtTest;
        private System.Windows.Forms.Label lblSafety;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDownCount;
        private System.Windows.Forms.Label lblUpCount;
        private System.Windows.Forms.Label lblPressCount;
        private System.Windows.Forms.Label lblTopTitle;
        private System.Windows.Forms.ListBox lstTopKeys;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Label lblFilterInfo;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblFocus;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusBar;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
