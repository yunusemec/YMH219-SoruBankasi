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
            pnlAraclar = new DevExpress.XtraEditors.PanelControl();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            lblSayi = new DevExpress.XtraEditors.LabelControl();
            bolmeDikey = new DevExpress.XtraEditors.SplitContainerControl();
            bolmeYatay = new DevExpress.XtraEditors.SplitContainerControl();
            gridSonuclar = new DevExpress.XtraGrid.GridControl();
            viewSonuclar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colOgrenci = new DevExpress.XtraGrid.Columns.GridColumn();
            colSinav = new DevExpress.XtraGrid.Columns.GridColumn();
            colNot = new DevExpress.XtraGrid.Columns.GridColumn();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            gridCevaplar = new DevExpress.XtraGrid.GridControl();
            viewCevaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colSoru = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colCevap = new DevExpress.XtraGrid.Columns.GridColumn();
            colDogru = new DevExpress.XtraGrid.Columns.GridColumn();
            colAlinan = new DevExpress.XtraGrid.Columns.GridColumn();
            grafik = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).BeginInit();
            pnlAraclar.SuspendLayout();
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
            ((System.ComponentModel.ISupportInitialize)gridCevaplar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewCevaplar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grafik).BeginInit();
            SuspendLayout();
            // 
            // pnlAraclar
            // 
            pnlAraclar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAraclar.Controls.Add(btnSil);
            pnlAraclar.Controls.Add(lblSayi);
            pnlAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlAraclar.Location = new System.Drawing.Point(0, 0);
            pnlAraclar.Name = "pnlAraclar";
            pnlAraclar.Size = new System.Drawing.Size(920, 48);
            pnlAraclar.TabIndex = 0;
            // 
            // btnSil
            // 
            btnSil.Location = new System.Drawing.Point(0, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(125, 34);
            btnSil.TabIndex = 0;
            btnSil.Text = "Sonucu sil";
            btnSil.Click += btnSil_Click;
            // 
            // lblSayi
            // 
            lblSayi.Location = new System.Drawing.Point(141, 13);
            lblSayi.Name = "lblSayi";
            lblSayi.Size = new System.Drawing.Size(60, 17);
            lblSayi.TabIndex = 1;
            lblSayi.Text = "";
            // 
            // bolmeDikey
            // 
            bolmeDikey.Dock = System.Windows.Forms.DockStyle.Fill;
            bolmeDikey.Location = new System.Drawing.Point(0, 48);
            bolmeDikey.Name = "bolmeDikey";
            bolmeDikey.Panel1.Controls.Add(bolmeYatay);
            bolmeDikey.Panel2.Controls.Add(grafik);
            bolmeDikey.Size = new System.Drawing.Size(920, 576);
            bolmeDikey.SplitterPosition = 530;
            bolmeDikey.TabIndex = 1;
            // 
            // bolmeYatay
            // 
            bolmeYatay.Dock = System.Windows.Forms.DockStyle.Fill;
            bolmeYatay.Horizontal = false;
            bolmeYatay.Location = new System.Drawing.Point(0, 0);
            bolmeYatay.Name = "bolmeYatay";
            bolmeYatay.Panel1.Controls.Add(gridSonuclar);
            bolmeYatay.Panel2.Controls.Add(gridCevaplar);
            bolmeYatay.Size = new System.Drawing.Size(560, 576);
            bolmeYatay.SplitterPosition = 230;
            bolmeYatay.TabIndex = 0;
            // 
            // gridSonuclar
            // 
            gridSonuclar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSonuclar.Location = new System.Drawing.Point(0, 0);
            gridSonuclar.MainView = viewSonuclar;
            gridSonuclar.Name = "gridSonuclar";
            gridSonuclar.Size = new System.Drawing.Size(560, 230);
            gridSonuclar.TabIndex = 0;
            gridSonuclar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSonuclar });
            // 
            // viewSonuclar
            // 
            viewSonuclar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colOgrenci, colSinav, colNot, colTarih });
            viewSonuclar.GridControl = gridSonuclar;
            viewSonuclar.Name = "viewSonuclar";
            viewSonuclar.OptionsBehavior.Editable = false;
            viewSonuclar.OptionsCustomization.AllowFilter = false;
            viewSonuclar.OptionsMenu.EnableColumnMenu = false;
            viewSonuclar.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSonuclar.OptionsView.ShowGroupPanel = false;
            viewSonuclar.OptionsView.ShowIndicator = false;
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
            colSinav.Width = 180;
            // 
            // colNot
            // 
            colNot.Caption = "Not";
            colNot.AppearanceHeader.Options.UseTextOptions = true;
            colNot.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colNot.DisplayFormat.FormatString = "0.#";
            colNot.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colNot.FieldName = "Not";
            colNot.Name = "colNot";
            colNot.Visible = true;
            colNot.VisibleIndex = 2;
            colNot.Width = 60;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 3;
            colTarih.Width = 130;
            // 
            // gridCevaplar
            // 
            gridCevaplar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridCevaplar.Location = new System.Drawing.Point(0, 0);
            gridCevaplar.MainView = viewCevaplar;
            gridCevaplar.Name = "gridCevaplar";
            gridCevaplar.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridCevaplar.Size = new System.Drawing.Size(560, 336);
            gridCevaplar.TabIndex = 0;
            gridCevaplar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewCevaplar });
            // 
            // viewCevaplar
            // 
            viewCevaplar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSoru, colCevap, colDogru, colAlinan });
            viewCevaplar.GridControl = gridCevaplar;
            viewCevaplar.Name = "viewCevaplar";
            viewCevaplar.OptionsBehavior.Editable = false;
            viewCevaplar.OptionsCustomization.AllowFilter = false;
            viewCevaplar.OptionsMenu.EnableColumnMenu = false;
            viewCevaplar.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewCevaplar.OptionsView.RowAutoHeight = true;
            viewCevaplar.OptionsView.ShowGroupPanel = false;
            viewCevaplar.OptionsView.ShowIndicator = false;
            viewCevaplar.RowCellStyle += viewCevaplar_RowCellStyle;
            // 
            // colSoru
            // 
            colSoru.Caption = "Soru";
            colSoru.ColumnEdit = memoMetin;
            colSoru.FieldName = "Soru.Metin";
            colSoru.Name = "colSoru";
            colSoru.Visible = true;
            colSoru.VisibleIndex = 0;
            colSoru.Width = 220;
            // 
            // memoMetin
            // 
            memoMetin.Name = "memoMetin";
            // 
            // colCevap
            // 
            colCevap.Caption = "Verilen cevap";
            colCevap.ColumnEdit = memoMetin;
            colCevap.FieldName = "CevapMetni";
            colCevap.Name = "colCevap";
            colCevap.Visible = true;
            colCevap.VisibleIndex = 1;
            colCevap.Width = 120;
            // 
            // colDogru
            // 
            colDogru.Caption = "Doğru cevap";
            colDogru.ColumnEdit = memoMetin;
            colDogru.FieldName = "DogruCevap";
            colDogru.Name = "colDogru";
            colDogru.Visible = true;
            colDogru.VisibleIndex = 2;
            colDogru.Width = 120;
            // 
            // colAlinan
            // 
            colAlinan.Caption = "Puan";
            colAlinan.AppearanceHeader.Options.UseTextOptions = true;
            colAlinan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colAlinan.DisplayFormat.FormatString = "0.#";
            colAlinan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colAlinan.FieldName = "AlinanPuan";
            colAlinan.Name = "colAlinan";
            colAlinan.Visible = true;
            colAlinan.VisibleIndex = 3;
            colAlinan.Width = 55;
            // 
            // grafik
            // 
            grafik.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            grafik.Dock = System.Windows.Forms.DockStyle.Fill;
            grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            grafik.Location = new System.Drawing.Point(0, 0);
            grafik.Name = "grafik";
            grafik.Size = new System.Drawing.Size(350, 576);
            grafik.TabIndex = 0;
            // 
            // SonuclarSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolmeDikey);
            Controls.Add(pnlAraclar);
            Name = "SonuclarSayfasi";
            Size = new System.Drawing.Size(920, 624);
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).EndInit();
            pnlAraclar.ResumeLayout(false);
            pnlAraclar.PerformLayout();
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
            ((System.ComponentModel.ISupportInitialize)gridCevaplar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewCevaplar).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ((System.ComponentModel.ISupportInitialize)grafik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlAraclar;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.LabelControl lblSayi;
        private DevExpress.XtraEditors.SplitContainerControl bolmeDikey;
        private DevExpress.XtraEditors.SplitContainerControl bolmeYatay;
        private DevExpress.XtraGrid.GridControl gridSonuclar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSonuclar;
        private DevExpress.XtraGrid.Columns.GridColumn colOgrenci;
        private DevExpress.XtraGrid.Columns.GridColumn colSinav;
        private DevExpress.XtraGrid.Columns.GridColumn colNot;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.GridControl gridCevaplar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewCevaplar;
        private DevExpress.XtraGrid.Columns.GridColumn colSoru;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colCevap;
        private DevExpress.XtraGrid.Columns.GridColumn colDogru;
        private DevExpress.XtraGrid.Columns.GridColumn colAlinan;
        private DevExpress.XtraCharts.ChartControl grafik;
    }
}
