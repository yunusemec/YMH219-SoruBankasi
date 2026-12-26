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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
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
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colKolay = new DevExpress.XtraGrid.Columns.GridColumn();
            colOrta = new DevExpress.XtraGrid.Columns.GridColumn();
            colZor = new DevExpress.XtraGrid.Columns.GridColumn();
            colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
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
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAciklama);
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
            lblBaslik.Text = "Dersler ve konular";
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
            // bolme
            // 
            bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            bolme.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            bolme.Location = new System.Drawing.Point(0, 72);
            bolme.Name = "bolme";
            bolme.Panel1.Controls.Add(gridDersler);
            bolme.Panel1.Controls.Add(pnlDersler);
            bolme.Panel2.Controls.Add(gridKonular);
            bolme.Panel2.Controls.Add(pnlKonular);
            bolme.Size = new System.Drawing.Size(992, 642);
            bolme.SplitterPosition = 396;
            bolme.TabIndex = 1;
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
            pnlDersler.Size = new System.Drawing.Size(396, 50);
            pnlDersler.TabIndex = 0;
            // 
            // btnDersEkle
            // 
            btnDersEkle.Location = new System.Drawing.Point(0, 0);
            btnDersEkle.Name = "btnDersEkle";
            btnDersEkle.Size = new System.Drawing.Size(122, 38);
            btnDersEkle.TabIndex = 0;
            btnDersEkle.Text = "Yeni ders";
            btnDersEkle.Click += btnDersEkle_Click;
            // 
            // btnDersAdi
            // 
            btnDersAdi.Location = new System.Drawing.Point(130, 0);
            btnDersAdi.Name = "btnDersAdi";
            btnDersAdi.Size = new System.Drawing.Size(142, 38);
            btnDersAdi.TabIndex = 1;
            btnDersAdi.Text = "Adını değiştir";
            btnDersAdi.Click += btnDersAdi_Click;
            // 
            // btnDersSil
            // 
            btnDersSil.Location = new System.Drawing.Point(280, 0);
            btnDersSil.Name = "btnDersSil";
            btnDersSil.Size = new System.Drawing.Size(80, 38);
            btnDersSil.TabIndex = 2;
            btnDersSil.Text = "Sil";
            btnDersSil.Click += btnDersSil_Click;
            // 
            // gridDersler
            // 
            gridDersler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridDersler.Location = new System.Drawing.Point(0, 50);
            gridDersler.MainView = viewDersler;
            gridDersler.Name = "gridDersler";
            gridDersler.Size = new System.Drawing.Size(396, 592);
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
            colDersAdi.Width = 286;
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
            colKonuSayisi.Width = 110;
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
            pnlKonular.Size = new System.Drawing.Size(586, 50);
            pnlKonular.TabIndex = 0;
            // 
            // btnKonuEkle
            // 
            btnKonuEkle.Location = new System.Drawing.Point(0, 0);
            btnKonuEkle.Name = "btnKonuEkle";
            btnKonuEkle.Size = new System.Drawing.Size(122, 38);
            btnKonuEkle.TabIndex = 0;
            btnKonuEkle.Text = "Yeni konu";
            btnKonuEkle.Click += btnKonuEkle_Click;
            // 
            // btnKonuAdi
            // 
            btnKonuAdi.Location = new System.Drawing.Point(130, 0);
            btnKonuAdi.Name = "btnKonuAdi";
            btnKonuAdi.Size = new System.Drawing.Size(142, 38);
            btnKonuAdi.TabIndex = 1;
            btnKonuAdi.Text = "Adını değiştir";
            btnKonuAdi.Click += btnKonuAdi_Click;
            // 
            // btnKonuSil
            // 
            btnKonuSil.Location = new System.Drawing.Point(280, 0);
            btnKonuSil.Name = "btnKonuSil";
            btnKonuSil.Size = new System.Drawing.Size(80, 38);
            btnKonuSil.TabIndex = 2;
            btnKonuSil.Text = "Sil";
            btnKonuSil.Click += btnKonuSil_Click;
            // 
            // gridKonular
            // 
            gridKonular.Dock = System.Windows.Forms.DockStyle.Fill;
            gridKonular.Location = new System.Drawing.Point(0, 50);
            gridKonular.MainView = viewKonular;
            gridKonular.Name = "gridKonular";
            gridKonular.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridKonular.Size = new System.Drawing.Size(586, 592);
            gridKonular.TabIndex = 1;
            gridKonular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewKonular });
            // 
            // viewKonular
            // 
            viewKonular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colKonuAdi, colKolay, colOrta, colZor, colToplam });
            viewKonular.GridControl = gridKonular;
            viewKonular.Name = "viewKonular";
            viewKonular.OptionsBehavior.Editable = false;
            viewKonular.OptionsCustomization.AllowFilter = false;
            viewKonular.OptionsMenu.EnableColumnMenu = false;
            viewKonular.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewKonular.OptionsView.RowAutoHeight = true;
            viewKonular.OptionsView.ShowGroupPanel = false;
            viewKonular.OptionsView.ShowIndicator = false;
            viewKonular.CustomDrawCell += viewKonular_CustomDrawCell;
            // 
            // colKonuAdi
            // 
            colKonuAdi.Caption = "Konu";
            colKonuAdi.ColumnEdit = memoMetin;
            colKonuAdi.FieldName = "Ad";
            colKonuAdi.Name = "colKonuAdi";
            colKonuAdi.Visible = true;
            colKonuAdi.VisibleIndex = 0;
            colKonuAdi.Width = 274;
            // 
            // memoMetin
            // 
            memoMetin.Appearance.Options.UseTextOptions = true;
            memoMetin.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            memoMetin.Name = "memoMetin";
            // 
            // colKolay
            // 
            colKolay.Caption = "Kolay";
            colKolay.AppearanceHeader.Options.UseTextOptions = true;
            colKolay.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colKolay.FieldName = "Kolay";
            colKolay.Name = "colKolay";
            colKolay.Visible = true;
            colKolay.VisibleIndex = 1;
            colKolay.Width = 78;
            // 
            // colOrta
            // 
            colOrta.Caption = "Orta";
            colOrta.AppearanceHeader.Options.UseTextOptions = true;
            colOrta.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colOrta.FieldName = "Orta";
            colOrta.Name = "colOrta";
            colOrta.Visible = true;
            colOrta.VisibleIndex = 2;
            colOrta.Width = 78;
            // 
            // colZor
            // 
            colZor.Caption = "Zor";
            colZor.AppearanceHeader.Options.UseTextOptions = true;
            colZor.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colZor.FieldName = "Zor";
            colZor.Name = "colZor";
            colZor.Visible = true;
            colZor.VisibleIndex = 3;
            colZor.Width = 78;
            // 
            // colToplam
            // 
            colToplam.Caption = "Toplam";
            colToplam.AppearanceHeader.Options.UseTextOptions = true;
            colToplam.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colToplam.FieldName = "Toplam";
            colToplam.Name = "colToplam";
            colToplam.Visible = true;
            colToplam.VisibleIndex = 4;
            colToplam.Width = 70;
            // 
            // DerslerSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolme);
            Controls.Add(pnlUst);
            Name = "DerslerSayfasi";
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
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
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
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colKolay;
        private DevExpress.XtraGrid.Columns.GridColumn colOrta;
        private DevExpress.XtraGrid.Columns.GridColumn colZor;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
    }
}
