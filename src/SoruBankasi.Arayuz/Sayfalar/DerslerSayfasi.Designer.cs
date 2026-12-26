namespace SoruBankasi.Arayuz.Sayfalar
{
    partial class DerslerSayfasi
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
            bolme = new DevExpress.XtraEditors.SplitContainerControl();
            pnlDersler = new DevExpress.XtraEditors.PanelControl();
            btnDersEkle = new DevExpress.XtraEditors.SimpleButton();
            btnDersAdi = new DevExpress.XtraEditors.SimpleButton();
            btnDersSil = new DevExpress.XtraEditors.SimpleButton();
            gridDersler = new DevExpress.XtraGrid.GridControl();
            viewDersler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDersAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            colKonuSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlKonular = new DevExpress.XtraEditors.PanelControl();
            btnKonuEkle = new DevExpress.XtraEditors.SimpleButton();
            btnKonuAdi = new DevExpress.XtraEditors.SimpleButton();
            btnKonuSil = new DevExpress.XtraEditors.SimpleButton();
            gridKonular = new DevExpress.XtraGrid.GridControl();
            viewKonular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colKonuAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            colSoruSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)bolme).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).BeginInit();
            bolme.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).BeginInit();
            bolme.Panel2.SuspendLayout();
            bolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlDersler).BeginInit();
            pnlDersler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDersler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewDersler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlKonular).BeginInit();
            pnlKonular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridKonular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewKonular).BeginInit();
            SuspendLayout();
            // 
            // bolme
            // 
            bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            bolme.Location = new System.Drawing.Point(0, 0);
            bolme.Name = "bolme";
            bolme.Panel1.Controls.Add(gridDersler);
            bolme.Panel1.Controls.Add(pnlDersler);
            bolme.Panel2.Controls.Add(gridKonular);
            bolme.Panel2.Controls.Add(pnlKonular);
            bolme.Size = new System.Drawing.Size(920, 624);
            bolme.SplitterPosition = 400;
            bolme.TabIndex = 0;
            // 
            // pnlDersler
            // 
            pnlDersler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlDersler.Controls.Add(btnDersEkle);
            pnlDersler.Controls.Add(btnDersAdi);
            pnlDersler.Controls.Add(btnDersSil);
            pnlDersler.Dock = System.Windows.Forms.DockStyle.Top;
            pnlDersler.Location = new System.Drawing.Point(0, 0);
            pnlDersler.Name = "pnlDersler";
            pnlDersler.Size = new System.Drawing.Size(400, 48);
            pnlDersler.TabIndex = 0;
            // 
            // btnDersEkle
            // 
            btnDersEkle.Location = new System.Drawing.Point(0, 4);
            btnDersEkle.Name = "btnDersEkle";
            btnDersEkle.Size = new System.Drawing.Size(120, 34);
            btnDersEkle.TabIndex = 0;
            btnDersEkle.Text = "Yeni ders";
            btnDersEkle.Click += btnDersEkle_Click;
            // 
            // btnDersAdi
            // 
            btnDersAdi.Location = new System.Drawing.Point(128, 4);
            btnDersAdi.Name = "btnDersAdi";
            btnDersAdi.Size = new System.Drawing.Size(145, 34);
            btnDersAdi.TabIndex = 1;
            btnDersAdi.Text = "Adını değiştir";
            btnDersAdi.Click += btnDersAdi_Click;
            // 
            // btnDersSil
            // 
            btnDersSil.Location = new System.Drawing.Point(281, 4);
            btnDersSil.Name = "btnDersSil";
            btnDersSil.Size = new System.Drawing.Size(85, 34);
            btnDersSil.TabIndex = 2;
            btnDersSil.Text = "Sil";
            btnDersSil.Click += btnDersSil_Click;
            // 
            // gridDersler
            // 
            gridDersler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridDersler.Location = new System.Drawing.Point(0, 48);
            gridDersler.MainView = viewDersler;
            gridDersler.Name = "gridDersler";
            gridDersler.Size = new System.Drawing.Size(400, 576);
            gridDersler.TabIndex = 1;
            gridDersler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDersler });
            // 
            // viewDersler
            // 
            viewDersler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDersAdi, colKonuSayisi });
            viewDersler.GridControl = gridDersler;
            viewDersler.Name = "viewDersler";
            viewDersler.OptionsBehavior.Editable = false;
            viewDersler.OptionsCustomization.AllowFilter = false;
            viewDersler.OptionsMenu.EnableColumnMenu = false;
            viewDersler.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewDersler.OptionsView.ShowGroupPanel = false;
            viewDersler.OptionsView.ShowIndicator = false;
            viewDersler.FocusedRowChanged += viewDersler_FocusedRowChanged;
            // 
            // colDersAdi
            // 
            colDersAdi.Caption = "Ders";
            colDersAdi.FieldName = "Ad";
            colDersAdi.Name = "colDersAdi";
            colDersAdi.Visible = true;
            colDersAdi.VisibleIndex = 0;
            colDersAdi.Width = 290;
            // 
            // colKonuSayisi
            // 
            colKonuSayisi.Caption = "Konu sayısı";
            colKonuSayisi.AppearanceHeader.Options.UseTextOptions = true;
            colKonuSayisi.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKonuSayisi.FieldName = "KonuSayisi";
            colKonuSayisi.Name = "colKonuSayisi";
            colKonuSayisi.Visible = true;
            colKonuSayisi.VisibleIndex = 1;
            colKonuSayisi.Width = 100;
            // 
            // pnlKonular
            // 
            pnlKonular.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlKonular.Controls.Add(btnKonuEkle);
            pnlKonular.Controls.Add(btnKonuAdi);
            pnlKonular.Controls.Add(btnKonuSil);
            pnlKonular.Dock = System.Windows.Forms.DockStyle.Top;
            pnlKonular.Location = new System.Drawing.Point(0, 0);
            pnlKonular.Name = "pnlKonular";
            pnlKonular.Size = new System.Drawing.Size(510, 48);
            pnlKonular.TabIndex = 0;
            // 
            // btnKonuEkle
            // 
            btnKonuEkle.Location = new System.Drawing.Point(0, 4);
            btnKonuEkle.Name = "btnKonuEkle";
            btnKonuEkle.Size = new System.Drawing.Size(120, 34);
            btnKonuEkle.TabIndex = 0;
            btnKonuEkle.Text = "Yeni konu";
            btnKonuEkle.Click += btnKonuEkle_Click;
            // 
            // btnKonuAdi
            // 
            btnKonuAdi.Location = new System.Drawing.Point(128, 4);
            btnKonuAdi.Name = "btnKonuAdi";
            btnKonuAdi.Size = new System.Drawing.Size(145, 34);
            btnKonuAdi.TabIndex = 1;
            btnKonuAdi.Text = "Adını değiştir";
            btnKonuAdi.Click += btnKonuAdi_Click;
            // 
            // btnKonuSil
            // 
            btnKonuSil.Location = new System.Drawing.Point(281, 4);
            btnKonuSil.Name = "btnKonuSil";
            btnKonuSil.Size = new System.Drawing.Size(85, 34);
            btnKonuSil.TabIndex = 2;
            btnKonuSil.Text = "Sil";
            btnKonuSil.Click += btnKonuSil_Click;
            // 
            // gridKonular
            // 
            gridKonular.Dock = System.Windows.Forms.DockStyle.Fill;
            gridKonular.Location = new System.Drawing.Point(0, 48);
            gridKonular.MainView = viewKonular;
            gridKonular.Name = "gridKonular";
            gridKonular.Size = new System.Drawing.Size(510, 576);
            gridKonular.TabIndex = 1;
            gridKonular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewKonular });
            // 
            // viewKonular
            // 
            viewKonular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colKonuAdi, colSoruSayisi });
            viewKonular.GridControl = gridKonular;
            viewKonular.Name = "viewKonular";
            viewKonular.OptionsBehavior.Editable = false;
            viewKonular.OptionsCustomization.AllowFilter = false;
            viewKonular.OptionsMenu.EnableColumnMenu = false;
            viewKonular.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewKonular.OptionsView.ShowGroupPanel = false;
            viewKonular.OptionsView.ShowIndicator = false;
            // 
            // colKonuAdi
            // 
            colKonuAdi.Caption = "Konu";
            colKonuAdi.FieldName = "Ad";
            colKonuAdi.Name = "colKonuAdi";
            colKonuAdi.Visible = true;
            colKonuAdi.VisibleIndex = 0;
            colKonuAdi.Width = 390;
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
            colSoruSayisi.Width = 100;
            // 
            // DerslerSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolme);
            Name = "DerslerSayfasi";
            Size = new System.Drawing.Size(920, 624);
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).EndInit();
            bolme.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).EndInit();
            bolme.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme).EndInit();
            bolme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlDersler).EndInit();
            pnlDersler.ResumeLayout(false);
            pnlDersler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridDersler).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewDersler).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlKonular).EndInit();
            pnlKonular.ResumeLayout(false);
            pnlKonular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridKonular).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewKonular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl bolme;
        private DevExpress.XtraEditors.PanelControl pnlDersler;
        private DevExpress.XtraEditors.SimpleButton btnDersEkle;
        private DevExpress.XtraEditors.SimpleButton btnDersAdi;
        private DevExpress.XtraEditors.SimpleButton btnDersSil;
        private DevExpress.XtraGrid.GridControl gridDersler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDersler;
        private DevExpress.XtraGrid.Columns.GridColumn colDersAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colKonuSayisi;
        private DevExpress.XtraEditors.PanelControl pnlKonular;
        private DevExpress.XtraEditors.SimpleButton btnKonuEkle;
        private DevExpress.XtraEditors.SimpleButton btnKonuAdi;
        private DevExpress.XtraEditors.SimpleButton btnKonuSil;
        private DevExpress.XtraGrid.GridControl gridKonular;
        private DevExpress.XtraGrid.Views.Grid.GridView viewKonular;
        private DevExpress.XtraGrid.Columns.GridColumn colKonuAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colSoruSayisi;
    }
}
