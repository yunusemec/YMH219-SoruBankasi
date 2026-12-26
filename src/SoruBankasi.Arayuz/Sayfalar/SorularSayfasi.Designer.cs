namespace SoruBankasi.Arayuz.Sayfalar
{
    partial class SorularSayfasi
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
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            lblSayi = new DevExpress.XtraEditors.LabelControl();
            gridSorular = new DevExpress.XtraGrid.GridControl();
            viewSorular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMetin = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colZorluk = new DevExpress.XtraGrid.Columns.GridColumn();
            colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).BeginInit();
            pnlAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            SuspendLayout();
            // 
            // pnlAraclar
            // 
            pnlAraclar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAraclar.Controls.Add(btnYeni);
            pnlAraclar.Controls.Add(btnDuzenle);
            pnlAraclar.Controls.Add(btnSil);
            pnlAraclar.Controls.Add(lblSayi);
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
            btnYeni.Text = "Yeni soru";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new System.Drawing.Point(138, 4);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new System.Drawing.Size(120, 34);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new System.Drawing.Point(266, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(100, 34);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // lblSayi
            // 
            lblSayi.Location = new System.Drawing.Point(382, 13);
            lblSayi.Name = "lblSayi";
            lblSayi.Size = new System.Drawing.Size(60, 17);
            lblSayi.TabIndex = 3;
            lblSayi.Text = "";
            // 
            // gridSorular
            // 
            gridSorular.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSorular.Location = new System.Drawing.Point(0, 48);
            gridSorular.MainView = viewSorular;
            gridSorular.Name = "gridSorular";
            gridSorular.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridSorular.Size = new System.Drawing.Size(920, 576);
            gridSorular.TabIndex = 1;
            gridSorular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSorular });
            // 
            // viewSorular
            // 
            viewSorular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colMetin, colKonu, colTur, colZorluk, colPuan });
            viewSorular.GridControl = gridSorular;
            viewSorular.Name = "viewSorular";
            viewSorular.OptionsBehavior.Editable = false;
            viewSorular.OptionsCustomization.AllowFilter = false;
            viewSorular.OptionsMenu.EnableColumnMenu = false;
            viewSorular.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSorular.OptionsFind.AlwaysVisible = true;
            viewSorular.OptionsView.RowAutoHeight = true;
            viewSorular.OptionsView.ShowGroupPanel = false;
            viewSorular.OptionsView.ShowIndicator = false;
            viewSorular.DoubleClick += viewSorular_DoubleClick;
            // 
            // colMetin
            // 
            colMetin.Caption = "Soru";
            colMetin.ColumnEdit = memoMetin;
            colMetin.FieldName = "Metin";
            colMetin.Name = "colMetin";
            colMetin.Visible = true;
            colMetin.VisibleIndex = 0;
            colMetin.Width = 430;
            // 
            // memoMetin
            // 
            memoMetin.Name = "memoMetin";
            // 
            // colKonu
            // 
            colKonu.Caption = "Konu";
            colKonu.FieldName = "Konu.Ad";
            colKonu.Name = "colKonu";
            colKonu.Visible = true;
            colKonu.VisibleIndex = 1;
            colKonu.Width = 210;
            // 
            // colTur
            // 
            colTur.Caption = "Tür";
            colTur.FieldName = "TurAdi";
            colTur.Name = "colTur";
            colTur.Visible = true;
            colTur.VisibleIndex = 2;
            colTur.Width = 120;
            // 
            // colZorluk
            // 
            colZorluk.Caption = "Zorluk";
            colZorluk.FieldName = "Zorluk";
            colZorluk.Name = "colZorluk";
            colZorluk.Visible = true;
            colZorluk.VisibleIndex = 3;
            colZorluk.Width = 75;
            // 
            // colPuan
            // 
            colPuan.Caption = "Puan";
            colPuan.AppearanceHeader.Options.UseTextOptions = true;
            colPuan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colPuan.FieldName = "Puan";
            colPuan.Name = "colPuan";
            colPuan.Visible = true;
            colPuan.VisibleIndex = 4;
            colPuan.Width = 60;
            // 
            // SorularSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(gridSorular);
            Controls.Add(pnlAraclar);
            Name = "SorularSayfasi";
            Size = new System.Drawing.Size(920, 624);
            ((System.ComponentModel.ISupportInitialize)pnlAraclar).EndInit();
            pnlAraclar.ResumeLayout(false);
            pnlAraclar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.LabelControl lblSayi;
        private DevExpress.XtraGrid.GridControl gridSorular;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSorular;
        private DevExpress.XtraGrid.Columns.GridColumn colMetin;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colZorluk;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
    }
}
