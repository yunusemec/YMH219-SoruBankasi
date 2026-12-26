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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblOgrenci = new DevExpress.XtraEditors.LabelControl();
            lblKalan = new DevExpress.XtraEditors.LabelControl();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            btnGeri = new DevExpress.XtraEditors.SimpleButton();
            btnIleri = new DevExpress.XtraEditors.SimpleButton();
            lblKlavye = new DevExpress.XtraEditors.LabelControl();
            btnBitir = new DevExpress.XtraEditors.SimpleButton();
            pnlSag = new DevExpress.XtraEditors.PanelControl();
            cevapKagidi = new DevExpress.XtraEditors.HtmlContentControl();
            pnlOrta = new DevExpress.XtraEditors.XtraScrollableControl();
            soruKagidi = new DevExpress.XtraEditors.HtmlContentControl();
            pnlCevap = new DevExpress.XtraEditors.PanelControl();
            lblCevap = new DevExpress.XtraEditors.LabelControl();
            txtCevap = new DevExpress.XtraEditors.TextEdit();
            zamanlayici = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSag).BeginInit();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cevapKagidi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)soruKagidi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlCevap).BeginInit();
            pnlCevap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblOgrenci);
            pnlUst.Controls.Add(lblKalan);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1120, 92);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(28, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(300, 28);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sınav";
            // 
            // lblOgrenci
            // 
            lblOgrenci.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblOgrenci.Appearance.Options.UseForeColor = true;
            lblOgrenci.Location = new System.Drawing.Point(29, 54);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new System.Drawing.Size(300, 17);
            lblOgrenci.TabIndex = 1;
            lblOgrenci.Text = "Öğrenci";
            // 
            // lblKalan
            // 
            lblKalan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblKalan.Appearance.Font = new System.Drawing.Font("Bahnschrift SemiBold", 28F);
            lblKalan.Appearance.ForeColor = System.Drawing.Color.FromArgb(27, 58, 176);
            lblKalan.Appearance.Options.UseFont = true;
            lblKalan.Appearance.Options.UseForeColor = true;
            lblKalan.Appearance.Options.UseTextOptions = true;
            lblKalan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblKalan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKalan.Location = new System.Drawing.Point(912, 20);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new System.Drawing.Size(180, 46);
            lblKalan.TabIndex = 2;
            lblKalan.Text = "00:00";
            // 
            // pnlAlt
            // 
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(btnGeri);
            pnlAlt.Controls.Add(btnIleri);
            pnlAlt.Controls.Add(lblKlavye);
            pnlAlt.Controls.Add(btnBitir);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(0, 652);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(1120, 68);
            pnlAlt.TabIndex = 1;
            // 
            // btnGeri
            // 
            btnGeri.Location = new System.Drawing.Point(28, 12);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new System.Drawing.Size(115, 38);
            btnGeri.TabIndex = 0;
            btnGeri.Text = "Önceki";
            btnGeri.Click += btnGeri_Click;
            // 
            // btnIleri
            // 
            btnIleri.Location = new System.Drawing.Point(151, 12);
            btnIleri.Name = "btnIleri";
            btnIleri.Size = new System.Drawing.Size(125, 38);
            btnIleri.TabIndex = 1;
            btnIleri.Text = "Sonraki";
            btnIleri.Click += btnIleri_Click;
            // 
            // lblKlavye
            // 
            lblKlavye.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblKlavye.Appearance.Options.UseForeColor = true;
            lblKlavye.Location = new System.Drawing.Point(294, 23);
            lblKlavye.Name = "lblKlavye";
            lblKlavye.Size = new System.Drawing.Size(380, 17);
            lblKlavye.TabIndex = 2;
            lblKlavye.Text = "Klavye: harf tuşu şıkkı işaretler, ok tuşları soru değiştirir.";
            // 
            // btnBitir
            // 
            btnBitir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnBitir.Location = new System.Drawing.Point(777, 12);
            btnBitir.Name = "btnBitir";
            btnBitir.Size = new System.Drawing.Size(315, 38);
            btnBitir.TabIndex = 3;
            btnBitir.Text = "Sınavı bitir";
            btnBitir.Click += btnBitir_Click;
            // 
            // pnlSag
            // 
            pnlSag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSag.Controls.Add(cevapKagidi);
            pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            pnlSag.Location = new System.Drawing.Point(777, 92);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new System.Drawing.Size(343, 560);
            pnlSag.TabIndex = 2;
            pnlSag.Padding = new System.Windows.Forms.Padding(0, 0, 28, 8);
            // 
            // cevapKagidi
            // 
            cevapKagidi.Dock = System.Windows.Forms.DockStyle.Fill;
            cevapKagidi.Location = new System.Drawing.Point(0, 0);
            cevapKagidi.Name = "cevapKagidi";
            cevapKagidi.Size = new System.Drawing.Size(315, 552);
            cevapKagidi.TabIndex = 0;
            cevapKagidi.AutoScroll = true;
            cevapKagidi.ElementMouseClick += kagit_ElementMouseClick;
            // 
            // pnlOrta
            // 
            pnlOrta.Controls.Add(pnlCevap);
            pnlOrta.Controls.Add(soruKagidi);
            pnlOrta.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlOrta.Location = new System.Drawing.Point(0, 92);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Size = new System.Drawing.Size(777, 560);
            pnlOrta.TabIndex = 3;
            pnlOrta.Padding = new System.Windows.Forms.Padding(28, 0, 18, 0);
            pnlOrta.SizeChanged += pnlOrta_SizeChanged;
            // 
            // soruKagidi
            // 
            soruKagidi.Dock = System.Windows.Forms.DockStyle.Top;
            soruKagidi.Location = new System.Drawing.Point(28, 0);
            soruKagidi.Name = "soruKagidi";
            soruKagidi.Size = new System.Drawing.Size(731, 400);
            soruKagidi.TabIndex = 0;
            soruKagidi.ElementMouseClick += kagit_ElementMouseClick;
            // 
            // pnlCevap
            // 
            pnlCevap.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlCevap.Controls.Add(lblCevap);
            pnlCevap.Controls.Add(txtCevap);
            pnlCevap.Dock = System.Windows.Forms.DockStyle.Top;
            pnlCevap.Location = new System.Drawing.Point(28, 400);
            pnlCevap.Name = "pnlCevap";
            pnlCevap.Size = new System.Drawing.Size(731, 96);
            pnlCevap.TabIndex = 1;
            pnlCevap.Visible = false;
            // 
            // lblCevap
            // 
            lblCevap.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblCevap.Appearance.Options.UseForeColor = true;
            lblCevap.Location = new System.Drawing.Point(2, 14);
            lblCevap.Name = "lblCevap";
            lblCevap.Size = new System.Drawing.Size(300, 17);
            lblCevap.TabIndex = 0;
            lblCevap.Text = "Cevabını yaz (büyük küçük harf fark etmez)";
            // 
            // txtCevap
            // 
            txtCevap.Location = new System.Drawing.Point(0, 40);
            txtCevap.Name = "txtCevap";
            txtCevap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F);
            txtCevap.Properties.Appearance.Options.UseFont = true;
            txtCevap.Size = new System.Drawing.Size(460, 40);
            txtCevap.TabIndex = 1;
            txtCevap.EditValueChanged += txtCevap_EditValueChanged;
            txtCevap.KeyDown += txtCevap_KeyDown;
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
            ClientSize = new System.Drawing.Size(1120, 720);
            Controls.Add(pnlOrta);
            Controls.Add(pnlSag);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            IconOptions.ShowIcon = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(900, 600);
            Name = "SinavCozForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sınav";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSag).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cevapKagidi).EndInit();
            ((System.ComponentModel.ISupportInitialize)soruKagidi).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlCevap).EndInit();
            pnlCevap.ResumeLayout(false);
            pnlCevap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblOgrenci;
        private DevExpress.XtraEditors.LabelControl lblKalan;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnGeri;
        private DevExpress.XtraEditors.SimpleButton btnIleri;
        private DevExpress.XtraEditors.LabelControl lblKlavye;
        private DevExpress.XtraEditors.SimpleButton btnBitir;
        private DevExpress.XtraEditors.PanelControl pnlSag;
        private DevExpress.XtraEditors.HtmlContentControl cevapKagidi;
        private DevExpress.XtraEditors.XtraScrollableControl pnlOrta;
        private DevExpress.XtraEditors.HtmlContentControl soruKagidi;
        private DevExpress.XtraEditors.PanelControl pnlCevap;
        private DevExpress.XtraEditors.LabelControl lblCevap;
        private DevExpress.XtraEditors.TextEdit txtCevap;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
