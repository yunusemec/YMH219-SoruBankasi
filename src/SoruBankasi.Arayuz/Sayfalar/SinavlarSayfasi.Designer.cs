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
            pnlAraclar = new DevExpress.XtraEditors.PanelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnCoz = new DevExpress.XtraEditors.SimpleButton();
            btnKagit = new DevExpress.XtraEditors.SimpleButton();
            btnAnahtar = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            gridSinavlar = new DevExpress.XtraGrid.GridControl();
            viewSinavlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
            colSoruSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            colSure = new DevExpress.XtraGrid.Columns.GridColumn();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).BeginInit();
            pnlAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSinavlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSinavlar).BeginInit();
            SuspendLayout();
            // 
            // pnlAraclar
            // 
            pnlAraclar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAraclar.Controls.Add(btnYeni);
            pnlAraclar.Controls.Add(btnCoz);
            pnlAraclar.Controls.Add(btnKagit);
            pnlAraclar.Controls.Add(btnAnahtar);
            pnlAraclar.Controls.Add(btnSil);
            pnlAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlAraclar.Location = new System.Drawing.Point(0, 0);
            pnlAraclar.Name = "pnlAraclar";
            pnlAraclar.Size = new System.Drawing.Size(920, 48);
            pnlAraclar.TabIndex = 0;
            // 
            // btnYeni
            // 
            btnYeni.Location = new System.Drawing.Point(0, 4);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(130, 34);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni sınav";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnCoz
            // 
            btnCoz.Location = new System.Drawing.Point(138, 4);
            btnCoz.Name = "btnCoz";
            btnCoz.Size = new System.Drawing.Size(125, 34);
            btnCoz.TabIndex = 1;
            btnCoz.Text = "Sınavı çöz";
            btnCoz.Click += btnCoz_Click;
            // 
            // btnKagit
            // 
            btnKagit.Location = new System.Drawing.Point(271, 4);
            btnKagit.Name = "btnKagit";
            btnKagit.Size = new System.Drawing.Size(140, 34);
            btnKagit.TabIndex = 2;
            btnKagit.Text = "Sınav kağıdı";
            btnKagit.Click += btnKagit_Click;
            // 
            // btnAnahtar
            // 
            btnAnahtar.Location = new System.Drawing.Point(419, 4);
            btnAnahtar.Name = "btnAnahtar";
            btnAnahtar.Size = new System.Drawing.Size(150, 34);
            btnAnahtar.TabIndex = 3;
            btnAnahtar.Text = "Cevap anahtarı";
            btnAnahtar.Click += btnAnahtar_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new System.Drawing.Point(577, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 34);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // gridSinavlar
            // 
            gridSinavlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSinavlar.Location = new System.Drawing.Point(0, 48);
            gridSinavlar.MainView = viewSinavlar;
            gridSinavlar.Name = "gridSinavlar";
            gridSinavlar.Size = new System.Drawing.Size(920, 576);
            gridSinavlar.TabIndex = 1;
            gridSinavlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSinavlar });
            // 
            // viewSinavlar
            // 
            viewSinavlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBaslik, colSoruSayisi, colPuan, colSure, colTarih });
            viewSinavlar.GridControl = gridSinavlar;
            viewSinavlar.Name = "viewSinavlar";
            viewSinavlar.OptionsBehavior.Editable = false;
            viewSinavlar.OptionsCustomization.AllowFilter = false;
            viewSinavlar.OptionsMenu.EnableColumnMenu = false;
            viewSinavlar.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSinavlar.OptionsView.ShowGroupPanel = false;
            viewSinavlar.OptionsView.ShowIndicator = false;
            // 
            // colBaslik
            // 
            colBaslik.Caption = "Sınav";
            colBaslik.FieldName = "Baslik";
            colBaslik.Name = "colBaslik";
            colBaslik.Visible = true;
            colBaslik.VisibleIndex = 0;
            colBaslik.Width = 400;
            // 
            // colSoruSayisi
            // 
            colSoruSayisi.Caption = "Soru sayısı";
            colSoruSayisi.AppearanceHeader.Options.UseTextOptions = true;
            colSoruSayisi.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colSoruSayisi.FieldName = "SoruSayisi";
            colSoruSayisi.Name = "colSoruSayisi";
            colSoruSayisi.Visible = true;
            colSoruSayisi.VisibleIndex = 1;
            colSoruSayisi.Width = 110;
            // 
            // colPuan
            // 
            colPuan.Caption = "Toplam puan";
            colPuan.AppearanceHeader.Options.UseTextOptions = true;
            colPuan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colPuan.FieldName = "ToplamPuan";
            colPuan.Name = "colPuan";
            colPuan.Visible = true;
            colPuan.VisibleIndex = 2;
            colPuan.Width = 110;
            // 
            // colSure
            // 
            colSure.Caption = "Süre (dk)";
            colSure.AppearanceHeader.Options.UseTextOptions = true;
            colSure.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colSure.FieldName = "SureDakika";
            colSure.Name = "colSure";
            colSure.Visible = true;
            colSure.VisibleIndex = 3;
            colSure.Width = 90;
            // 
            // colTarih
            // 
            colTarih.Caption = "Oluşturma tarihi";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "OlusturmaTarihi";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 4;
            colTarih.Width = 170;
            // 
            // SinavlarSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(gridSinavlar);
            Controls.Add(pnlAraclar);
            Name = "SinavlarSayfasi";
            Size = new System.Drawing.Size(920, 624);
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).EndInit();
            pnlAraclar.ResumeLayout(false);
            pnlAraclar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridSinavlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSinavlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnCoz;
        private DevExpress.XtraEditors.SimpleButton btnKagit;
        private DevExpress.XtraEditors.SimpleButton btnAnahtar;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl gridSinavlar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSinavlar;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslik;
        private DevExpress.XtraGrid.Columns.GridColumn colSoruSayisi;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
        private DevExpress.XtraGrid.Columns.GridColumn colSure;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
    }
}
