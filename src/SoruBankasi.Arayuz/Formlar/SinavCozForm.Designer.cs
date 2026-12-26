namespace SoruBankasi.Arayuz.Formlar
{
    partial class SinavCozForm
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
            components = new System.ComponentModel.Container();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblKalan = new DevExpress.XtraEditors.LabelControl();
            prgCevaplanan = new DevExpress.XtraEditors.ProgressBarControl();
            lblSoruNo = new DevExpress.XtraEditors.LabelControl();
            txtSoru = new DevExpress.XtraEditors.MemoEdit();
            rgSecenekler = new DevExpress.XtraEditors.RadioGroup();
            txtCevap = new DevExpress.XtraEditors.TextEdit();
            btnGeri = new DevExpress.XtraEditors.SimpleButton();
            btnIleri = new DevExpress.XtraEditors.SimpleButton();
            btnBitir = new DevExpress.XtraEditors.SimpleButton();
            zamanlayici = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)prgCevaplanan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rgSecenekler.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(24, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(300, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sınav";
            // 
            // lblKalan
            // 
            lblKalan.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            lblKalan.Appearance.Options.UseFont = true;
            lblKalan.Appearance.Options.UseTextOptions = true;
            lblKalan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblKalan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKalan.Location = new System.Drawing.Point(716, 18);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new System.Drawing.Size(100, 25);
            lblKalan.TabIndex = 1;
            lblKalan.Text = "00:00";
            // 
            // prgCevaplanan
            // 
            prgCevaplanan.Location = new System.Drawing.Point(24, 52);
            prgCevaplanan.Name = "prgCevaplanan";
            prgCevaplanan.Properties.DisplayFormat.FormatString = "{0} soru cevaplandı";
            prgCevaplanan.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            prgCevaplanan.Properties.PercentView = false;
            prgCevaplanan.Properties.ShowTitle = true;
            prgCevaplanan.Size = new System.Drawing.Size(792, 24);
            prgCevaplanan.TabIndex = 2;
            // 
            // lblSoruNo
            // 
            lblSoruNo.Appearance.ForeColor = System.Drawing.Color.FromArgb(95, 107, 122);
            lblSoruNo.Appearance.Options.UseForeColor = true;
            lblSoruNo.Location = new System.Drawing.Point(24, 90);
            lblSoruNo.Name = "lblSoruNo";
            lblSoruNo.Size = new System.Drawing.Size(300, 17);
            lblSoruNo.TabIndex = 3;
            lblSoruNo.Text = "Soru 1";
            // 
            // txtSoru
            // 
            txtSoru.Location = new System.Drawing.Point(24, 114);
            txtSoru.Name = "txtSoru";
            txtSoru.Properties.AllowFocused = false;
            txtSoru.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            txtSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            txtSoru.Properties.Appearance.Options.UseBackColor = true;
            txtSoru.Properties.Appearance.Options.UseFont = true;
            txtSoru.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            txtSoru.Properties.ReadOnly = true;
            txtSoru.Properties.ScrollBars = System.Windows.Forms.ScrollBars.None;
            txtSoru.Size = new System.Drawing.Size(792, 120);
            txtSoru.TabIndex = 4;
            txtSoru.TabStop = false;
            // 
            // rgSecenekler
            // 
            rgSecenekler.Location = new System.Drawing.Point(24, 244);
            rgSecenekler.Name = "rgSecenekler";
            rgSecenekler.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgSecenekler.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            rgSecenekler.Properties.Appearance.Options.UseBackColor = true;
            rgSecenekler.Properties.Appearance.Options.UseFont = true;
            rgSecenekler.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgSecenekler.Properties.Columns = 1;
            rgSecenekler.Size = new System.Drawing.Size(792, 190);
            rgSecenekler.TabIndex = 5;
            rgSecenekler.SelectedIndexChanged += rgSecenekler_SelectedIndexChanged;
            // 
            // txtCevap
            // 
            txtCevap.Location = new System.Drawing.Point(24, 250);
            txtCevap.Name = "txtCevap";
            txtCevap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtCevap.Properties.Appearance.Options.UseFont = true;
            txtCevap.Properties.NullValuePrompt = "Cevabınızı yazın";
            txtCevap.Size = new System.Drawing.Size(420, 34);
            txtCevap.TabIndex = 6;
            txtCevap.EditValueChanged += txtCevap_EditValueChanged;
            // 
            // btnGeri
            // 
            btnGeri.Location = new System.Drawing.Point(24, 452);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new System.Drawing.Size(124, 36);
            btnGeri.TabIndex = 7;
            btnGeri.Text = "Önceki";
            btnGeri.Click += btnGeri_Click;
            // 
            // btnIleri
            // 
            btnIleri.Location = new System.Drawing.Point(156, 452);
            btnIleri.Name = "btnIleri";
            btnIleri.Size = new System.Drawing.Size(124, 36);
            btnIleri.TabIndex = 8;
            btnIleri.Text = "Sonraki";
            btnIleri.Click += btnIleri_Click;
            // 
            // btnBitir
            // 
            btnBitir.Location = new System.Drawing.Point(672, 452);
            btnBitir.Name = "btnBitir";
            btnBitir.Size = new System.Drawing.Size(144, 36);
            btnBitir.TabIndex = 9;
            btnBitir.Text = "Sınavı bitir";
            btnBitir.Click += btnBitir_Click;
            // 
            // zamanlayici
            // 
            zamanlayici.Interval = 500;
            zamanlayici.Tick += zamanlayici_Tick;
            // 
            // SinavCozForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AcceptButton = btnIleri;
            ClientSize = new System.Drawing.Size(840, 506);
            Controls.Add(lblBaslik);
            Controls.Add(lblKalan);
            Controls.Add(prgCevaplanan);
            Controls.Add(lblSoruNo);
            Controls.Add(txtSoru);
            Controls.Add(rgSecenekler);
            Controls.Add(txtCevap);
            Controls.Add(btnGeri);
            Controls.Add(btnIleri);
            Controls.Add(btnBitir);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            IconOptions.ShowIcon = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SinavCozForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sınav";
            ((System.ComponentModel.ISupportInitialize)prgCevaplanan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)rgSecenekler.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblKalan;
        private DevExpress.XtraEditors.ProgressBarControl prgCevaplanan;
        private DevExpress.XtraEditors.LabelControl lblSoruNo;
        private DevExpress.XtraEditors.MemoEdit txtSoru;
        private DevExpress.XtraEditors.RadioGroup rgSecenekler;
        private DevExpress.XtraEditors.TextEdit txtCevap;
        private DevExpress.XtraEditors.SimpleButton btnGeri;
        private DevExpress.XtraEditors.SimpleButton btnIleri;
        private DevExpress.XtraEditors.SimpleButton btnBitir;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
