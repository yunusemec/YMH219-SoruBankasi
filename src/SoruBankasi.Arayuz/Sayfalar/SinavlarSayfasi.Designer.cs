namespace SoruBankasi.Arayuz.Sayfalar
{
    partial class SinavlarSayfasi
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
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            bolme = new DevExpress.XtraEditors.SplitContainerControl();
            gridSinavlar = new DevExpress.XtraGrid.GridControl();
            viewSinavlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colSoruSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            colSure = new DevExpress.XtraGrid.Columns.GridColumn();
            colCozen = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlIslem = new DevExpress.XtraEditors.PanelControl();
            btnCoz = new DevExpress.XtraEditors.SimpleButton();
            btnKagit = new DevExpress.XtraEditors.SimpleButton();
            btnAnahtar = new DevExpress.XtraEditors.SimpleButton();
            kagit = new DevExpress.XtraEditors.HtmlContentControl();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolme).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).BeginInit();
            bolme.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).BeginInit();
            bolme.Panel2.SuspendLayout();
            bolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSinavlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSinavlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlIslem).BeginInit();
            pnlIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kagit).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAciklama);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnYeni);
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
            lblBaslik.Text = "Sınavlar";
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
            // btnYeni
            // 
            btnYeni.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnYeni.Location = new System.Drawing.Point(857, 8);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(135, 38);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni sınav";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDuzenle.Location = new System.Drawing.Point(734, 8);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new System.Drawing.Size(115, 38);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSil.Location = new System.Drawing.Point(636, 8);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 38);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // bolme
            // 
            bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            bolme.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            bolme.Location = new System.Drawing.Point(0, 72);
            bolme.Name = "bolme";
            bolme.Panel1.Controls.Add(gridSinavlar);
            bolme.Panel2.Controls.Add(kagit);
            bolme.Panel2.Controls.Add(pnlIslem);
            bolme.Size = new System.Drawing.Size(992, 642);
            bolme.SplitterPosition = 404;
            bolme.TabIndex = 1;
            // 
            // gridSinavlar
            // 
            gridSinavlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSinavlar.Location = new System.Drawing.Point(0, 0);
            gridSinavlar.MainView = viewSinavlar;
            gridSinavlar.Name = "gridSinavlar";
            gridSinavlar.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridSinavlar.Size = new System.Drawing.Size(404, 642);
            gridSinavlar.TabIndex = 0;
            gridSinavlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSinavlar });
            // 
            // viewSinavlar
            // 
            viewSinavlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBaslik, colSoruSayisi, colSure, colCozen });
            viewSinavlar.GridControl = gridSinavlar;
            viewSinavlar.Name = "viewSinavlar";
            viewSinavlar.OptionsBehavior.Editable = false;
            viewSinavlar.OptionsCustomization.AllowFilter = false;
            viewSinavlar.OptionsMenu.EnableColumnMenu = false;
            viewSinavlar.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSinavlar.OptionsView.RowAutoHeight = true;
            viewSinavlar.OptionsView.ShowGroupPanel = false;
            viewSinavlar.OptionsView.ShowIndicator = false;
            viewSinavlar.FocusedRowChanged += viewSinavlar_FocusedRowChanged;
            // 
            // colBaslik
            // 
            colBaslik.Caption = "Sınav";
            colBaslik.ColumnEdit = memoMetin;
            colBaslik.FieldName = "Baslik";
            colBaslik.Name = "colBaslik";
            colBaslik.Visible = true;
            colBaslik.VisibleIndex = 0;
            colBaslik.Width = 190;
            // 
            // memoMetin
            // 
            memoMetin.Appearance.Options.UseTextOptions = true;
            memoMetin.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            memoMetin.Name = "memoMetin";
            // 
            // colSoruSayisi
            // 
            colSoruSayisi.Caption = "Soru";
            colSoruSayisi.AppearanceHeader.Options.UseTextOptions = true;
            colSoruSayisi.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colSoruSayisi.FieldName = "SoruSayisi";
            colSoruSayisi.Name = "colSoruSayisi";
            colSoruSayisi.Visible = true;
            colSoruSayisi.VisibleIndex = 1;
            colSoruSayisi.Width = 58;
            // 
            // colSure
            // 
            colSure.Caption = "Süre (dk)";
            colSure.AppearanceHeader.Options.UseTextOptions = true;
            colSure.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colSure.FieldName = "SureDakika";
            colSure.Name = "colSure";
            colSure.Visible = true;
            colSure.VisibleIndex = 2;
            colSure.Width = 82;
            // 
            // colCozen
            // 
            colCozen.Caption = "Çözen";
            colCozen.AppearanceHeader.Options.UseTextOptions = true;
            colCozen.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colCozen.FieldName = "CozenSayisi";
            colCozen.Name = "colCozen";
            colCozen.Visible = true;
            colCozen.VisibleIndex = 3;
            colCozen.Width = 66;
            // 
            // pnlIslem
            // 
            pnlIslem.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIslem.Controls.Add(btnCoz);
            pnlIslem.Controls.Add(btnKagit);
            pnlIslem.Controls.Add(btnAnahtar);
            pnlIslem.Dock = System.Windows.Forms.DockStyle.Top;
            pnlIslem.Location = new System.Drawing.Point(0, 0);
            pnlIslem.Name = "pnlIslem";
            pnlIslem.Size = new System.Drawing.Size(576, 50);
            pnlIslem.TabIndex = 0;
            // 
            // btnCoz
            // 
            btnCoz.Location = new System.Drawing.Point(0, 0);
            btnCoz.Name = "btnCoz";
            btnCoz.Size = new System.Drawing.Size(130, 38);
            btnCoz.TabIndex = 0;
            btnCoz.Text = "Sınavı çöz";
            btnCoz.Click += btnCoz_Click;
            // 
            // btnKagit
            // 
            btnKagit.Location = new System.Drawing.Point(138, 0);
            btnKagit.Name = "btnKagit";
            btnKagit.Size = new System.Drawing.Size(170, 38);
            btnKagit.TabIndex = 1;
            btnKagit.Text = "Sınav kağıdı (PDF)";
            btnKagit.Click += btnKagit_Click;
            // 
            // btnAnahtar
            // 
            btnAnahtar.Location = new System.Drawing.Point(316, 0);
            btnAnahtar.Name = "btnAnahtar";
            btnAnahtar.Size = new System.Drawing.Size(182, 38);
            btnAnahtar.TabIndex = 2;
            btnAnahtar.Text = "Cevap anahtarı (PDF)";
            btnAnahtar.Click += btnAnahtar_Click;
            // 
            // kagit
            // 
            kagit.Dock = System.Windows.Forms.DockStyle.Fill;
            kagit.Location = new System.Drawing.Point(0, 50);
            kagit.Name = "kagit";
            kagit.Size = new System.Drawing.Size(576, 592);
            kagit.TabIndex = 1;
            kagit.AutoScroll = true;
            // 
            // SinavlarSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolme);
            Controls.Add(pnlUst);
            Name = "SinavlarSayfasi";
            Size = new System.Drawing.Size(992, 714);
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).EndInit();
            bolme.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).EndInit();
            bolme.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme).EndInit();
            bolme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSinavlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSinavlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlIslem).EndInit();
            pnlIslem.ResumeLayout(false);
            pnlIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kagit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SplitContainerControl bolme;
        private DevExpress.XtraGrid.GridControl gridSinavlar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSinavlar;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslik;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colSoruSayisi;
        private DevExpress.XtraGrid.Columns.GridColumn colSure;
        private DevExpress.XtraGrid.Columns.GridColumn colCozen;
        private DevExpress.XtraEditors.PanelControl pnlIslem;
        private DevExpress.XtraEditors.SimpleButton btnCoz;
        private DevExpress.XtraEditors.SimpleButton btnKagit;
        private DevExpress.XtraEditors.SimpleButton btnAnahtar;
        private DevExpress.XtraEditors.HtmlContentControl kagit;
    }
}
