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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            pnlSuzgec = new DevExpress.XtraEditors.PanelControl();
            txtAra = new DevExpress.XtraEditors.SearchControl();
            cmbKonu = new DevExpress.XtraEditors.ImageComboBoxEdit();
            cmbZorluk = new DevExpress.XtraEditors.ImageComboBoxEdit();
            bolme = new DevExpress.XtraEditors.SplitContainerControl();
            gridSorular = new DevExpress.XtraGrid.GridControl();
            viewSorular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMetin = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colZorluk = new DevExpress.XtraGrid.Columns.GridColumn();
            colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            kart = new DevExpress.XtraEditors.HtmlContentControl();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSuzgec).BeginInit();
            pnlSuzgec.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonu.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolme).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).BeginInit();
            bolme.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).BeginInit();
            bolme.Panel2.SuspendLayout();
            bolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kart).BeginInit();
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
            lblBaslik.Text = "Sorular";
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
            btnYeni.Location = new System.Drawing.Point(862, 8);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(130, 38);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni soru";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDuzenle.Location = new System.Drawing.Point(739, 8);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new System.Drawing.Size(115, 38);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSil.Location = new System.Drawing.Point(641, 8);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 38);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // pnlSuzgec
            // 
            pnlSuzgec.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSuzgec.Controls.Add(txtAra);
            pnlSuzgec.Controls.Add(cmbKonu);
            pnlSuzgec.Controls.Add(cmbZorluk);
            pnlSuzgec.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSuzgec.Location = new System.Drawing.Point(0, 72);
            pnlSuzgec.Name = "pnlSuzgec";
            pnlSuzgec.Size = new System.Drawing.Size(992, 44);
            pnlSuzgec.TabIndex = 1;
            // 
            // txtAra
            // 
            txtAra.Client = gridSorular;
            txtAra.Location = new System.Drawing.Point(0, 0);
            txtAra.Name = "txtAra";
            txtAra.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            txtAra.Properties.Client = gridSorular;
            txtAra.Properties.NullValuePrompt = "Sorularda ara";
            txtAra.Size = new System.Drawing.Size(280, 30);
            txtAra.TabIndex = 0;
            // 
            // cmbKonu
            // 
            cmbKonu.Location = new System.Drawing.Point(290, 0);
            cmbKonu.Name = "cmbKonu";
            cmbKonu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKonu.Properties.DropDownRows = 14;
            cmbKonu.Size = new System.Drawing.Size(210, 30);
            cmbKonu.TabIndex = 1;
            cmbKonu.SelectedIndexChanged += cmbSuzgec_SelectedIndexChanged;
            // 
            // cmbZorluk
            // 
            cmbZorluk.Location = new System.Drawing.Point(510, 0);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbZorluk.Size = new System.Drawing.Size(140, 30);
            cmbZorluk.TabIndex = 2;
            cmbZorluk.SelectedIndexChanged += cmbSuzgec_SelectedIndexChanged;
            // 
            // bolme
            // 
            bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            bolme.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
            bolme.Location = new System.Drawing.Point(0, 116);
            bolme.Name = "bolme";
            bolme.Panel1.Controls.Add(gridSorular);
            bolme.Panel2.Controls.Add(kart);
            bolme.Size = new System.Drawing.Size(992, 598);
            bolme.SplitterPosition = 612;
            bolme.TabIndex = 2;
            // 
            // gridSorular
            // 
            gridSorular.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSorular.Location = new System.Drawing.Point(0, 0);
            gridSorular.MainView = viewSorular;
            gridSorular.Name = "gridSorular";
            gridSorular.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridSorular.Size = new System.Drawing.Size(612, 598);
            gridSorular.TabIndex = 0;
            gridSorular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSorular });
            // 
            // viewSorular
            // 
            viewSorular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colMetin, colKonu, colZorluk, colPuan });
            viewSorular.GridControl = gridSorular;
            viewSorular.Name = "viewSorular";
            viewSorular.OptionsBehavior.Editable = false;
            viewSorular.OptionsCustomization.AllowFilter = false;
            viewSorular.OptionsMenu.EnableColumnMenu = false;
            viewSorular.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewSorular.OptionsView.RowAutoHeight = true;
            viewSorular.OptionsView.ShowGroupPanel = false;
            viewSorular.OptionsView.ShowIndicator = false;
            viewSorular.CustomDrawCell += viewSorular_CustomDrawCell;
            viewSorular.FocusedRowChanged += viewSorular_FocusedRowChanged;
            viewSorular.ColumnFilterChanged += viewSorular_ColumnFilterChanged;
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
            colMetin.Width = 328;
            // 
            // memoMetin
            // 
            memoMetin.Appearance.Options.UseTextOptions = true;
            memoMetin.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            memoMetin.Name = "memoMetin";
            // 
            // colKonu
            // 
            colKonu.Caption = "Konu";
            colKonu.ColumnEdit = memoMetin;
            colKonu.FieldName = "Konu.Ad";
            colKonu.Name = "colKonu";
            colKonu.Visible = true;
            colKonu.VisibleIndex = 1;
            colKonu.Width = 148;
            // 
            // colZorluk
            // 
            colZorluk.Caption = "Zorluk";
            colZorluk.AppearanceHeader.Options.UseTextOptions = true;
            colZorluk.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colZorluk.FieldName = "Zorluk";
            colZorluk.Name = "colZorluk";
            colZorluk.Visible = true;
            colZorluk.VisibleIndex = 2;
            colZorluk.Width = 84;
            // 
            // colPuan
            // 
            colPuan.Caption = "Puan";
            colPuan.AppearanceHeader.Options.UseTextOptions = true;
            colPuan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colPuan.FieldName = "Puan";
            colPuan.Name = "colPuan";
            colPuan.Visible = true;
            colPuan.VisibleIndex = 3;
            colPuan.Width = 48;
            // 
            // kart
            // 
            kart.Dock = System.Windows.Forms.DockStyle.Fill;
            kart.Location = new System.Drawing.Point(0, 0);
            kart.Name = "kart";
            kart.Size = new System.Drawing.Size(370, 598);
            kart.TabIndex = 0;
            kart.AutoScroll = true;
            // 
            // SorularSayfasi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(bolme);
            Controls.Add(pnlSuzgec);
            Controls.Add(pnlUst);
            Name = "SorularSayfasi";
            Size = new System.Drawing.Size(992, 714);
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSuzgec).EndInit();
            pnlSuzgec.ResumeLayout(false);
            pnlSuzgec.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonu.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)bolme.Panel1).EndInit();
            bolme.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme.Panel2).EndInit();
            bolme.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bolme).EndInit();
            bolme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ((System.ComponentModel.ISupportInitialize)kart).EndInit();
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
        private DevExpress.XtraEditors.PanelControl pnlSuzgec;
        private DevExpress.XtraEditors.SearchControl txtAra;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbKonu;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbZorluk;
        private DevExpress.XtraEditors.SplitContainerControl bolme;
        private DevExpress.XtraGrid.GridControl gridSorular;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSorular;
        private DevExpress.XtraGrid.Columns.GridColumn colMetin;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colZorluk;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
        private DevExpress.XtraEditors.HtmlContentControl kart;
    }
}
