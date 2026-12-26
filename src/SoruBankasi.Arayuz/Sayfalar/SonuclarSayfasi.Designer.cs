namespace SoruBankasi.Arayuz.Sayfalar
{
    partial class SonuclarSayfasi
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
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            bolmeDikey = new DevExpress.XtraEditors.SplitContainerControl();
            bolmeYatay = new DevExpress.XtraEditors.SplitContainerControl();
            gridSonuclar = new DevExpress.XtraGrid.GridControl();
            viewSonuclar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colOgrenci = new DevExpress.XtraGrid.Columns.GridColumn();
            colSinav = new DevExpress.XtraGrid.Columns.GridColumn();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colNot = new DevExpress.XtraGrid.Columns.GridColumn();
            grafik = new DevExpress.XtraCharts.ChartControl();
            kagit = new DevExpress.XtraEditors.HtmlContentControl();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolmeDikey).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolmeDikey.Panel1).BeginInit();
            bolmeDikey.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolmeDikey.Panel2).BeginInit();
            bolmeDikey.Panel2.SuspendLayout();
            bolmeDikey.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolmeYatay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolmeYatay.Panel1).BeginInit();
            bolmeYatay.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolmeYatay.Panel2).BeginInit();
            bolmeYatay.Panel2.SuspendLayout();
            bolmeYatay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSonuclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSonuclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grafik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kagit).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAciklama);
            pnlUst.Controls.Add(btnSil);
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
            lblBaslik.Text = "Sonuçlar";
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
            // btnSil
            // 
            btnSil.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSil.Location = new System.Drawing.Point(867, 8);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(125, 38);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sonucu sil";
            btnSil.Click += btnSil_Click;
            // 
            // bolmeDikey
            // 
            bolmeDikey.Dock = System.Windows.Forms.DockStyle.Fill;
            bolmeDikey.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            bolmeDikey.Location = new System.Drawing.Point(0, 72);
            bolmeDikey.Name = "bolmeDikey";
            bolmeDikey.Panel1.Controls.Add(bolmeYatay);
            bolmeDikey.Panel2.Controls.Add(kagit);
            bolmeDikey.Size = new System.Drawing.Size(992, 642);
            bolmeDikey.SplitterPosition = 540;
            bolmeDikey.TabIndex = 1;
            // 
            // bolmeYatay
            // 
            bolmeYatay.Dock = System.Windows.Forms.DockStyle.Fill;
            bolmeYatay.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            bolmeYatay.Horizontal = false;
            bolmeYatay.Location = new System.Drawing.Point(0, 0);
            bolmeYatay.Name = "bolmeYatay";
            bolmeYatay.Panel1.Controls.Add(gridSonuclar);
            bolmeYatay.Panel2.Controls.Add(grafik);
            bolmeYatay.Size = new System.Drawing.Size(540, 642);
            bolmeYatay.SplitterPosition = 236;
            bolmeYatay.TabIndex = 0;
            // 
            // gridSonuclar
            // 
            gridSonuclar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSonuclar.Location = new System.Drawing.Point(0, 0);
            gridSonuclar.MainView = viewSonuclar;
            gridSonuclar.Name = "gridSonuclar";
            gridSonuclar.Size = new System.Drawing.Size(540, 236);
            gridSonuclar.TabIndex = 0;
            gridSonuclar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSonuclar });
            // 
            // viewSonuclar
            // 
            viewSonuclar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colOgrenci, colSinav, colTarih, colNot });
            viewSonuclar.GridControl = gridSonuclar;
            viewSonuclar.Name = "viewSonuclar";
            viewSonuclar.OptionsBehavior.Editable = false;
            viewSonuclar.OptionsCustomization.AllowFilter = false;
            viewSonuclar.OptionsMenu.EnableColumnMenu = false;
            viewSonuclar.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSonuclar.OptionsView.ShowGroupPanel = false;
            viewSonuclar.OptionsView.ShowIndicator = false;
            viewSonuclar.CustomDrawCell += viewSonuclar_CustomDrawCell;
            viewSonuclar.FocusedRowChanged += viewSonuclar_FocusedRowChanged;
            // 
            // colOgrenci
            // 
            colOgrenci.Caption = "Öğrenci";
            colOgrenci.FieldName = "OgrenciAdi";
            colOgrenci.Name = "colOgrenci";
            colOgrenci.Visible = true;
            colOgrenci.VisibleIndex = 0;
            colOgrenci.Width = 150;
            // 
            // colSinav
            // 
            colSinav.Caption = "Sınav";
            colSinav.FieldName = "Sinav.Baslik";
            colSinav.Name = "colSinav";
            colSinav.Visible = true;
            colSinav.VisibleIndex = 1;
            colSinav.Width = 170;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 2;
            colTarih.Width = 120;
            // 
            // colNot
            // 
            colNot.Caption = "Not";
            colNot.AppearanceHeader.Options.UseTextOptions = true;
            colNot.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colNot.FieldName = "Not";
            colNot.Name = "colNot";
            colNot.Visible = true;
            colNot.VisibleIndex = 3;
            colNot.Width = 80;
            // 
            // grafik
            // 
            grafik.BorderOptions.Color = System.Drawing.Color.FromArgb(221, 227, 239);
            grafik.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.True;
            grafik.Dock = System.Windows.Forms.DockStyle.Fill;
            grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            grafik.Location = new System.Drawing.Point(0, 0);
            grafik.Name = "grafik";
            grafik.Padding.Bottom = 8;
            grafik.Padding.Left = 14;
            grafik.Padding.Right = 14;
            grafik.Padding.Top = 12;
            grafik.Size = new System.Drawing.Size(540, 396);
            grafik.TabIndex = 0;
            // 
            // kagit
            // 
            kagit.Dock = System.Windows.Forms.DockStyle.Fill;
            kagit.Location = new System.Drawing.Point(0, 0);
            kagit.Name = "kagit";
            kagit.Size = new System.Drawing.Size(442, 642);
            kagit.TabIndex = 0;
            kagit.AutoScroll = true;
            // 
            // SonuclarSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolmeDikey);
            Controls.Add(pnlUst);
            Name = "SonuclarSayfasi";
            Size = new System.Drawing.Size(992, 714);
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bolmeDikey.Panel1).EndInit();
            bolmeDikey.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolmeDikey.Panel2).EndInit();
            bolmeDikey.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolmeDikey).EndInit();
            bolmeDikey.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolmeYatay.Panel1).EndInit();
            bolmeYatay.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolmeYatay.Panel2).EndInit();
            bolmeYatay.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolmeYatay).EndInit();
            bolmeYatay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSonuclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSonuclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grafik).EndInit();
            ((System.ComponentModel.ISupportInitialize)kagit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SplitContainerControl bolmeDikey;
        private DevExpress.XtraEditors.SplitContainerControl bolmeYatay;
        private DevExpress.XtraGrid.GridControl gridSonuclar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSonuclar;
        private DevExpress.XtraGrid.Columns.GridColumn colOgrenci;
        private DevExpress.XtraGrid.Columns.GridColumn colSinav;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colNot;
        private DevExpress.XtraCharts.ChartControl grafik;
        private DevExpress.XtraEditors.HtmlContentControl kagit;
    }
}
