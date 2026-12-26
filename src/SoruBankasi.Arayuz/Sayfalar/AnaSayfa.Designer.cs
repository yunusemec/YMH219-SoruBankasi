namespace SoruBankasi.Arayuz.Sayfalar
{
    partial class AnaSayfa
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            btnYeniSoru = new DevExpress.XtraEditors.SimpleButton();
            btnYeniSinav = new DevExpress.XtraEditors.SimpleButton();
            ozet = new DevExpress.XtraEditors.HtmlContentControl();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ozet).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAciklama);
            pnlUst.Controls.Add(btnYeniSinav);
            pnlUst.Controls.Add(btnYeniSoru);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(992, 72);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new System.Drawing.Font("Bahnschrift SemiBold", 20F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(0, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(200, 33);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ana sayfa";
            // 
            // lblAciklama
            // 
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(1, 38);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new System.Drawing.Size(200, 17);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "";
            // 
            // btnYeniSoru
            // 
            btnYeniSoru.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnYeniSoru.Location = new System.Drawing.Point(862, 8);
            btnYeniSoru.Name = "btnYeniSoru";
            btnYeniSoru.Size = new System.Drawing.Size(130, 38);
            btnYeniSoru.TabIndex = 3;
            btnYeniSoru.Text = "Yeni soru";
            btnYeniSoru.Click += btnYeniSoru_Click;
            // 
            // btnYeniSinav
            // 
            btnYeniSinav.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnYeniSinav.Location = new System.Drawing.Point(724, 8);
            btnYeniSinav.Name = "btnYeniSinav";
            btnYeniSinav.Size = new System.Drawing.Size(130, 38);
            btnYeniSinav.TabIndex = 2;
            btnYeniSinav.Text = "Yeni sınav";
            btnYeniSinav.Click += btnYeniSinav_Click;
            // 
            // ozet
            // 
            ozet.Dock = System.Windows.Forms.DockStyle.Fill;
            ozet.Location = new System.Drawing.Point(0, 72);
            ozet.Name = "ozet";
            ozet.Size = new System.Drawing.Size(992, 642);
            ozet.TabIndex = 1;
            ozet.AutoScroll = true;
            ozet.ElementMouseClick += ozet_ElementMouseClick;
            ozet.SizeChanged += ozet_SizeChanged;
            // 
            // AnaSayfa
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(ozet);
            Controls.Add(pnlUst);
            Name = "AnaSayfa";
            Size = new System.Drawing.Size(992, 714);
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ozet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.SimpleButton btnYeniSoru;
        private DevExpress.XtraEditors.SimpleButton btnYeniSinav;
        private DevExpress.XtraEditors.HtmlContentControl ozet;
    }
}
