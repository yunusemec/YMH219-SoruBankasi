namespace SoruBankasi.Arayuz.Formlar
{
    partial class SinavOlusturForm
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtBaslik = new DevExpress.XtraEditors.TextEdit();
            lblSure = new DevExpress.XtraEditors.LabelControl();
            spnSure = new DevExpress.XtraEditors.SpinEdit();
            grpRastgele = new DevExpress.XtraEditors.GroupControl();
            lblKonular = new DevExpress.XtraEditors.LabelControl();
            cmbKonular = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            lblZorluk = new DevExpress.XtraEditors.LabelControl();
            cmbZorluk = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lblAdet = new DevExpress.XtraEditors.LabelControl();
            spnAdet = new DevExpress.XtraEditors.SpinEdit();
            btnSec = new DevExpress.XtraEditors.SimpleButton();
            gridSorular = new DevExpress.XtraGrid.GridControl();
            viewSorular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMetin = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colZorluk = new DevExpress.XtraGrid.Columns.GridColumn();
            colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            lblSecim = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnSure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRastgele).BeginInit();
            grpRastgele.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKonular.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new System.Drawing.Point(20, 25);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(60, 17);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sınav başlığı";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new System.Drawing.Point(120, 20);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new System.Drawing.Size(480, 28);
            txtBaslik.TabIndex = 1;
            // 
            // lblSure
            // 
            lblSure.Location = new System.Drawing.Point(640, 25);
            lblSure.Name = "lblSure";
            lblSure.Size = new System.Drawing.Size(60, 17);
            lblSure.TabIndex = 2;
            lblSure.Text = "Süre (dk)";
            // 
            // spnSure
            // 
            spnSure.EditValue = new decimal(new int[] { 30, 0, 0, 0 });
            spnSure.Location = new System.Drawing.Point(710, 20);
            spnSure.Name = "spnSure";
            spnSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnSure.Properties.IsFloatValue = false;
            spnSure.Properties.MaskSettings.Set("mask", "N00");
            spnSure.Properties.MaxValue = new decimal(new int[] { 300, 0, 0, 0 });
            spnSure.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnSure.Size = new System.Drawing.Size(90, 28);
            spnSure.TabIndex = 3;
            // 
            // grpRastgele
            // 
            grpRastgele.Controls.Add(lblKonular);
            grpRastgele.Controls.Add(cmbKonular);
            grpRastgele.Controls.Add(lblZorluk);
            grpRastgele.Controls.Add(cmbZorluk);
            grpRastgele.Controls.Add(lblAdet);
            grpRastgele.Controls.Add(spnAdet);
            grpRastgele.Controls.Add(btnSec);
            grpRastgele.Location = new System.Drawing.Point(20, 62);
            grpRastgele.Name = "grpRastgele";
            grpRastgele.Size = new System.Drawing.Size(900, 92);
            grpRastgele.TabIndex = 4;
            grpRastgele.Text = "Rastgele soru seç";
            // 
            // lblKonular
            // 
            lblKonular.Location = new System.Drawing.Point(14, 49);
            lblKonular.Name = "lblKonular";
            lblKonular.Size = new System.Drawing.Size(60, 17);
            lblKonular.TabIndex = 0;
            lblKonular.Text = "Konular";
            // 
            // cmbKonular
            // 
            cmbKonular.Location = new System.Drawing.Point(72, 44);
            cmbKonular.Name = "cmbKonular";
            cmbKonular.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKonular.Properties.DisplayMember = "Ad";
            cmbKonular.Properties.PopupFormMinSize = new System.Drawing.Size(340, 360);
            cmbKonular.Properties.SelectAllItemCaption = "(Hepsi)";
            cmbKonular.Properties.ValueMember = "Id";
            cmbKonular.Size = new System.Drawing.Size(300, 28);
            cmbKonular.TabIndex = 1;
            // 
            // lblZorluk
            // 
            lblZorluk.Location = new System.Drawing.Point(392, 49);
            lblZorluk.Name = "lblZorluk";
            lblZorluk.Size = new System.Drawing.Size(60, 17);
            lblZorluk.TabIndex = 2;
            lblZorluk.Text = "Zorluk";
            // 
            // cmbZorluk
            // 
            cmbZorluk.Location = new System.Drawing.Point(442, 44);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbZorluk.Size = new System.Drawing.Size(120, 28);
            cmbZorluk.TabIndex = 3;
            // 
            // lblAdet
            // 
            lblAdet.Location = new System.Drawing.Point(582, 49);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new System.Drawing.Size(60, 17);
            lblAdet.TabIndex = 4;
            lblAdet.Text = "Soru sayısı";
            // 
            // spnAdet
            // 
            spnAdet.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnAdet.Location = new System.Drawing.Point(660, 44);
            spnAdet.Name = "spnAdet";
            spnAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnAdet.Properties.IsFloatValue = false;
            spnAdet.Properties.MaskSettings.Set("mask", "N00");
            spnAdet.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnAdet.Size = new System.Drawing.Size(76, 28);
            spnAdet.TabIndex = 5;
            // 
            // btnSec
            // 
            btnSec.Location = new System.Drawing.Point(752, 42);
            btnSec.Name = "btnSec";
            btnSec.Size = new System.Drawing.Size(134, 32);
            btnSec.TabIndex = 6;
            btnSec.Text = "Rastgele seç";
            btnSec.Click += btnSec_Click;
            // 
            // gridSorular
            // 
            gridSorular.Location = new System.Drawing.Point(20, 166);
            gridSorular.MainView = viewSorular;
            gridSorular.Name = "gridSorular";
            gridSorular.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridSorular.Size = new System.Drawing.Size(900, 414);
            gridSorular.TabIndex = 5;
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
            viewSorular.OptionsSelection.CheckBoxSelectorField = "Secili";
            viewSorular.OptionsSelection.MultiSelect = true;
            viewSorular.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            viewSorular.OptionsView.RowAutoHeight = true;
            viewSorular.OptionsView.ShowGroupPanel = false;
            viewSorular.OptionsView.ShowIndicator = false;
            viewSorular.SelectionChanged += viewSorular_SelectionChanged;
            // 
            // colMetin
            // 
            colMetin.Caption = "Soru";
            colMetin.ColumnEdit = memoMetin;
            colMetin.FieldName = "Metin";
            colMetin.Name = "colMetin";
            colMetin.Visible = true;
            colMetin.VisibleIndex = 0;
            colMetin.Width = 415;
            // 
            // memoMetin
            // 
            memoMetin.Name = "memoMetin";
            // 
            // colKonu
            // 
            colKonu.Caption = "Konu";
            colKonu.FieldName = "Konu";
            colKonu.Name = "colKonu";
            colKonu.Visible = true;
            colKonu.VisibleIndex = 1;
            colKonu.Width = 195;
            // 
            // colTur
            // 
            colTur.Caption = "Tür";
            colTur.FieldName = "Tur";
            colTur.Name = "colTur";
            colTur.Visible = true;
            colTur.VisibleIndex = 2;
            colTur.Width = 135;
            // 
            // colZorluk
            // 
            colZorluk.Caption = "Zorluk";
            colZorluk.FieldName = "Zorluk";
            colZorluk.Name = "colZorluk";
            colZorluk.Visible = true;
            colZorluk.VisibleIndex = 3;
            colZorluk.Width = 70;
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
            colPuan.Width = 55;
            // 
            // lblSecim
            // 
            lblSecim.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            lblSecim.Appearance.Options.UseFont = true;
            lblSecim.Location = new System.Drawing.Point(20, 603);
            lblSecim.Name = "lblSecim";
            lblSecim.Size = new System.Drawing.Size(300, 20);
            lblSecim.TabIndex = 6;
            lblSecim.Text = "Seçilen: 0 soru, 0 puan";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new System.Drawing.Point(668, 594);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(136, 36);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Sınavı kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(814, 594);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(106, 36);
            btnVazgec.TabIndex = 8;
            btnVazgec.Text = "Vazgeç";
            // 
            // SinavOlusturForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(940, 646);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblSure);
            Controls.Add(spnSure);
            Controls.Add(grpRastgele);
            Controls.Add(gridSorular);
            Controls.Add(lblSecim);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            IconOptions.ShowIcon = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SinavOlusturForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni sınav";
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnSure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpRastgele).EndInit();
            grpRastgele.ResumeLayout(false);
            grpRastgele.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbKonular.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtBaslik;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.SpinEdit spnSure;
        private DevExpress.XtraEditors.GroupControl grpRastgele;
        private DevExpress.XtraEditors.LabelControl lblKonular;
        private DevExpress.XtraEditors.CheckedComboBoxEdit cmbKonular;
        private DevExpress.XtraEditors.LabelControl lblZorluk;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbZorluk;
        private DevExpress.XtraEditors.LabelControl lblAdet;
        private DevExpress.XtraEditors.SpinEdit spnAdet;
        private DevExpress.XtraEditors.SimpleButton btnSec;
        private DevExpress.XtraGrid.GridControl gridSorular;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSorular;
        private DevExpress.XtraGrid.Columns.GridColumn colMetin;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colZorluk;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
        private DevExpress.XtraEditors.LabelControl lblSecim;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
