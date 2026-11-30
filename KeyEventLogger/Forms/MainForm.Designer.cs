namespace KeyEventLogger.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.grpControls = new System.Windows.Forms.GroupBox();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.chkIncludeKeyUp = new System.Windows.Forms.CheckBox();
        this.pnlStatusLight = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblInfo = new System.Windows.Forms.Label();
        this.lstLog = new System.Windows.Forms.ListBox();
        this.grpStats = new System.Windows.Forms.GroupBox();
        this.lblTotalKeys = new System.Windows.Forms.Label();
        this.lblMostUsedTitle = new System.Windows.Forms.Label();
        this.lstMostUsed = new System.Windows.Forms.ListBox();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.tsslEntryCount = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslMessage = new System.Windows.Forms.ToolStripStatusLabel();
        this.grpControls.SuspendLayout();
        this.grpStats.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // grpControls
        //
        this.grpControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpControls.Controls.Add(this.btnStart);
        this.grpControls.Controls.Add(this.btnStop);
        this.grpControls.Controls.Add(this.btnClear);
        this.grpControls.Controls.Add(this.btnSave);
        this.grpControls.Controls.Add(this.chkIncludeKeyUp);
        this.grpControls.Controls.Add(this.pnlStatusLight);
        this.grpControls.Controls.Add(this.lblStatus);
        this.grpControls.Location = new System.Drawing.Point(12, 12);
        this.grpControls.Name = "grpControls";
        this.grpControls.Size = new System.Drawing.Size(876, 72);
        this.grpControls.TabIndex = 0;
        this.grpControls.TabStop = false;
        this.grpControls.Text = "Kayıt Kontrolleri";
        //
        // btnStart
        //
        this.btnStart.Location = new System.Drawing.Point(15, 26);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(100, 32);
        this.btnStart.TabIndex = 0;
        this.btnStart.Text = "▶ Başlat";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        //
        // btnStop
        //
        this.btnStop.Location = new System.Drawing.Point(125, 26);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(100, 32);
        this.btnStop.TabIndex = 1;
        this.btnStop.Text = "■ Durdur";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        //
        // btnClear
        //
        this.btnClear.Location = new System.Drawing.Point(235, 26);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(100, 32);
        this.btnClear.TabIndex = 2;
        this.btnClear.Text = "Temizle";
        this.btnClear.UseVisualStyleBackColor = true;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(345, 26);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(120, 32);
        this.btnSave.TabIndex = 3;
        this.btnSave.Text = "Kaydet (.txt)";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // chkIncludeKeyUp
        //
        this.chkIncludeKeyUp.AutoSize = true;
        this.chkIncludeKeyUp.Location = new System.Drawing.Point(480, 33);
        this.chkIncludeKeyUp.Name = "chkIncludeKeyUp";
        this.chkIncludeKeyUp.Size = new System.Drawing.Size(170, 19);
        this.chkIncludeKeyUp.TabIndex = 4;
        this.chkIncludeKeyUp.Text = "KeyUp olaylarını da kaydet";
        this.chkIncludeKeyUp.UseVisualStyleBackColor = true;
        //
        // pnlStatusLight
        //
        this.pnlStatusLight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlStatusLight.BackColor = System.Drawing.Color.Gray;
        this.pnlStatusLight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlStatusLight.Location = new System.Drawing.Point(675, 32);
        this.pnlStatusLight.Name = "pnlStatusLight";
        this.pnlStatusLight.Size = new System.Drawing.Size(20, 20);
        this.pnlStatusLight.TabIndex = 5;
        //
        // lblStatus
        //
        this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(701, 33);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(165, 20);
        this.lblStatus.TabIndex = 6;
        this.lblStatus.Text = "Kayıt durduruldu";
        //
        // lblInfo
        //
        this.lblInfo.AutoSize = true;
        this.lblInfo.ForeColor = System.Drawing.SystemColors.GrayText;
        this.lblInfo.Location = new System.Drawing.Point(12, 92);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(520, 15);
        this.lblInfo.TabIndex = 1;
        this.lblInfo.Text = "Bilgi: Tuşlar yalnızca bu pencere aktifken yakalanır. Uygulama eğitsel amaçlıdır, arka planda çalışmaz.";
        //
        // lstLog
        //
        this.lstLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lstLog.Font = new System.Drawing.Font("Consolas", 10F);
        this.lstLog.FormattingEnabled = true;
        this.lstLog.HorizontalScrollbar = true;
        this.lstLog.IntegralHeight = false;
        this.lstLog.ItemHeight = 15;
        this.lstLog.Location = new System.Drawing.Point(12, 116);
        this.lstLog.Name = "lstLog";
        this.lstLog.Size = new System.Drawing.Size(620, 404);
        this.lstLog.TabIndex = 2;
        //
        // grpStats
        //
        this.grpStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpStats.Controls.Add(this.lblTotalKeys);
        this.grpStats.Controls.Add(this.lblMostUsedTitle);
        this.grpStats.Controls.Add(this.lstMostUsed);
        this.grpStats.Location = new System.Drawing.Point(644, 110);
        this.grpStats.Name = "grpStats";
        this.grpStats.Size = new System.Drawing.Size(244, 410);
        this.grpStats.TabIndex = 3;
        this.grpStats.TabStop = false;
        this.grpStats.Text = "İstatistik";
        //
        // lblTotalKeys
        //
        this.lblTotalKeys.AutoSize = true;
        this.lblTotalKeys.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblTotalKeys.Location = new System.Drawing.Point(12, 28);
        this.lblTotalKeys.Name = "lblTotalKeys";
        this.lblTotalKeys.Size = new System.Drawing.Size(140, 17);
        this.lblTotalKeys.TabIndex = 0;
        this.lblTotalKeys.Text = "Toplam tuş basımı: 0";
        //
        // lblMostUsedTitle
        //
        this.lblMostUsedTitle.AutoSize = true;
        this.lblMostUsedTitle.Location = new System.Drawing.Point(12, 60);
        this.lblMostUsedTitle.Name = "lblMostUsedTitle";
        this.lblMostUsedTitle.Size = new System.Drawing.Size(150, 15);
        this.lblMostUsedTitle.TabIndex = 1;
        this.lblMostUsedTitle.Text = "En sık kullanılan 5 tuş:";
        //
        // lstMostUsed
        //
        this.lstMostUsed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lstMostUsed.Font = new System.Drawing.Font("Consolas", 10F);
        this.lstMostUsed.FormattingEnabled = true;
        this.lstMostUsed.IntegralHeight = false;
        this.lstMostUsed.ItemHeight = 15;
        this.lstMostUsed.Location = new System.Drawing.Point(12, 82);
        this.lstMostUsed.Name = "lstMostUsed";
        this.lstMostUsed.Size = new System.Drawing.Size(220, 316);
        this.lstMostUsed.TabIndex = 2;
        //
        // statusStrip
        //
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsslEntryCount,
        this.tsslMessage});
        this.statusStrip.Location = new System.Drawing.Point(0, 538);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(900, 22);
        this.statusStrip.TabIndex = 4;
        //
        // tsslEntryCount
        //
        this.tsslEntryCount.Name = "tsslEntryCount";
        this.tsslEntryCount.Size = new System.Drawing.Size(90, 17);
        this.tsslEntryCount.Text = "Kayıt sayısı: 0";
        //
        // tsslMessage
        //
        this.tsslMessage.Name = "tsslMessage";
        this.tsslMessage.Size = new System.Drawing.Size(795, 17);
        this.tsslMessage.Spring = true;
        this.tsslMessage.Text = "Hazır";
        this.tsslMessage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 560);
        this.Controls.Add(this.grpControls);
        this.Controls.Add(this.lblInfo);
        this.Controls.Add(this.lstLog);
        this.Controls.Add(this.grpStats);
        this.Controls.Add(this.statusStrip);
        this.KeyPreview = true;
        this.MinimumSize = new System.Drawing.Size(760, 480);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Key Event Logger (Eğitsel)";
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
        this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyUp);
        this.Activated += new System.EventHandler(this.MainForm_Activated);
        this.Deactivate += new System.EventHandler(this.MainForm_Deactivate);
        this.grpControls.ResumeLayout(false);
        this.grpControls.PerformLayout();
        this.grpStats.ResumeLayout(false);
        this.grpStats.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpControls;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.CheckBox chkIncludeKeyUp;
    private System.Windows.Forms.Panel pnlStatusLight;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.ListBox lstLog;
    private System.Windows.Forms.GroupBox grpStats;
    private System.Windows.Forms.Label lblTotalKeys;
    private System.Windows.Forms.Label lblMostUsedTitle;
    private System.Windows.Forms.ListBox lstMostUsed;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel tsslEntryCount;
    private System.Windows.Forms.ToolStripStatusLabel tsslMessage;
}
