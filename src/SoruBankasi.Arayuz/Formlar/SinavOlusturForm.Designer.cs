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
            lblForm = new DevExpress.XtraEditors.LabelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtBaslik = new DevExpress.XtraEditors.TextEdit();
            lblSure = new DevExpress.XtraEditors.LabelControl();
            spnSure = new DevExpress.XtraEditors.SpinEdit();
            lblKonular = new DevExpress.XtraEditors.LabelControl();
            cmbKonular = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            lblZorluk = new DevExpress.XtraEditors.LabelControl();
            cmbZorluk = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lblAdet = new DevExpress.XtraEditors.LabelControl();
            spnAdet = new DevExpress.XtraEditors.SpinEdit();
            btnSec = new DevExpress.XtraEditors.SimpleButton();
            lblSorular = new DevExpress.XtraEditors.LabelControl();
            txtAra = new DevExpress.XtraEditors.SearchControl();
            gridSorular = new DevExpress.XtraGrid.GridControl();
            viewSorular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMetin = new DevExpress.XtraGrid.Columns.GridColumn();
            memoMetin = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colZorluk = new DevExpress.XtraGrid.Columns.GridColumn();
            colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            ozet = new DevExpress.XtraEditors.HtmlContentControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnSure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonular.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ozet).BeginInit();
            SuspendLayout();
            // 
            // lblForm
            // 
            lblForm.Appearance.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F);
            lblForm.Appearance.Options.UseFont = true;
            lblForm.Location = new System.Drawing.Point(28, 18);
            lblForm.Name = "lblForm";
            lblForm.Size = new System.Drawing.Size(300, 28);
            lblForm.TabIndex = 0;
            lblForm.Text = "Yeni sınav";
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Location = new System.Drawing.Point(28, 62);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(60, 17);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Sınav başlığı";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new System.Drawing.Point(28, 82);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new System.Drawing.Size(520, 30);
            txtBaslik.TabIndex = 2;
            // 
            // lblSure
            // 
            lblSure.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblSure.Appearance.Options.UseForeColor = true;
            lblSure.Location = new System.Drawing.Point(560, 62);
            lblSure.Name = "lblSure";
            lblSure.Size = new System.Drawing.Size(60, 17);
            lblSure.TabIndex = 3;
            lblSure.Text = "Süre (dakika)";
            // 
            // spnSure
            // 
            spnSure.EditValue = new decimal(new int[] { 30, 0, 0, 0 });
            spnSure.Location = new System.Drawing.Point(560, 82);
            spnSure.Name = "spnSure";
            spnSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnSure.Properties.IsFloatValue = false;
            spnSure.Properties.MaskSettings.Set("mask", "N00");
            spnSure.Properties.MaxValue = new decimal(new int[] { 300, 0, 0, 0 });
            spnSure.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnSure.Size = new System.Drawing.Size(110, 30);
            spnSure.TabIndex = 4;
            // 
            // lblKonular
            // 
            lblKonular.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblKonular.Appearance.Options.UseForeColor = true;
            lblKonular.Location = new System.Drawing.Point(28, 126);
            lblKonular.Name = "lblKonular";
            lblKonular.Size = new System.Drawing.Size(60, 17);
            lblKonular.TabIndex = 5;
            lblKonular.Text = "Rastgele seçilecek konular";
            // 
            // cmbKonular
            // 
            cmbKonular.Location = new System.Drawing.Point(28, 146);
            cmbKonular.Name = "cmbKonular";
            cmbKonular.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKonular.Properties.DisplayMember = "Ad";
            cmbKonular.Properties.PopupFormMinSize = new System.Drawing.Size(340, 360);
            cmbKonular.Properties.SelectAllItemCaption = "(Hepsi)";
            cmbKonular.Properties.ValueMember = "Id";
            cmbKonular.Size = new System.Drawing.Size(240, 30);
            cmbKonular.TabIndex = 6;
            // 
            // lblZorluk
            // 
            lblZorluk.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblZorluk.Appearance.Options.UseForeColor = true;
            lblZorluk.Location = new System.Drawing.Point(280, 126);
            lblZorluk.Name = "lblZorluk";
            lblZorluk.Size = new System.Drawing.Size(60, 17);
            lblZorluk.TabIndex = 7;
            lblZorluk.Text = "Zorluk";
            // 
            // cmbZorluk
            // 
            cmbZorluk.Location = new System.Drawing.Point(280, 146);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbZorluk.Size = new System.Drawing.Size(140, 30);
            cmbZorluk.TabIndex = 8;
            // 
            // lblAdet
            // 
            lblAdet.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblAdet.Appearance.Options.UseForeColor = true;
            lblAdet.Location = new System.Drawing.Point(432, 126);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new System.Drawing.Size(60, 17);
            lblAdet.TabIndex = 9;
            lblAdet.Text = "Soru sayısı";
            // 
            // spnAdet
            // 
            spnAdet.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnAdet.Location = new System.Drawing.Point(432, 146);
            spnAdet.Name = "spnAdet";
            spnAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnAdet.Properties.IsFloatValue = false;
            spnAdet.Properties.MaskSettings.Set("mask", "N00");
            spnAdet.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnAdet.Size = new System.Drawing.Size(80, 30);
            spnAdet.TabIndex = 10;
            // 
            // btnSec
            // 
            btnSec.Location = new System.Drawing.Point(524, 144);
            btnSec.Name = "btnSec";
            btnSec.Size = new System.Drawing.Size(146, 34);
            btnSec.TabIndex = 11;
            btnSec.Text = "Rastgele seç";
            btnSec.Click += btnSec_Click;
            // 
            // lblSorular
            // 
            lblSorular.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblSorular.Appearance.Options.UseForeColor = true;
            lblSorular.Location = new System.Drawing.Point(28, 190);
            lblSorular.Name = "lblSorular";
            lblSorular.Size = new System.Drawing.Size(60, 17);
            lblSorular.TabIndex = 12;
            lblSorular.Text = "Sınava girecek soruları işaretle";
            // 
            // txtAra
            // 
            txtAra.Client = gridSorular;
            txtAra.Location = new System.Drawing.Point(390, 186);
            txtAra.Name = "txtAra";
            txtAra.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            txtAra.Properties.Client = gridSorular;
            txtAra.Properties.NullValuePrompt = "Sorularda ara";
            txtAra.Size = new System.Drawing.Size(280, 30);
            txtAra.TabIndex = 13;
            // 
            // gridSorular
            // 
            gridSorular.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            gridSorular.Location = new System.Drawing.Point(28, 222);
            gridSorular.MainView = viewSorular;
            gridSorular.Name = "gridSorular";
            gridSorular.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoMetin });
            gridSorular.Size = new System.Drawing.Size(642, 426);
            gridSorular.TabIndex = 14;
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
            viewSorular.OptionsSelection.CheckBoxSelectorColumnWidth = 44;
            viewSorular.OptionsSelection.CheckBoxSelectorField = "Secili";
            viewSorular.OptionsSelection.MultiSelect = true;
            viewSorular.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            viewSorular.OptionsView.RowAutoHeight = true;
            viewSorular.OptionsView.ShowGroupPanel = false;
            viewSorular.OptionsView.ShowIndicator = false;
            viewSorular.CustomDrawCell += viewSorular_CustomDrawCell;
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
            colMetin.Width = 310;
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
            colKonu.FieldName = "Konu";
            colKonu.Name = "colKonu";
            colKonu.Visible = true;
            colKonu.VisibleIndex = 1;
            colKonu.Width = 150;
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
            colPuan.Width = 54;
            // 
            // ozet
            // 
            ozet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            ozet.Location = new System.Drawing.Point(690, 62);
            ozet.Name = "ozet";
            ozet.Size = new System.Drawing.Size(282, 528);
            ozet.TabIndex = 15;
            ozet.AutoScroll = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnKaydet.Location = new System.Drawing.Point(690, 610);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(166, 38);
            btnKaydet.TabIndex = 16;
            btnKaydet.Text = "Sınavı kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(864, 610);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(108, 38);
            btnVazgec.TabIndex = 17;
            btnVazgec.Text = "Vazgeç";
            // 
            // SinavOlusturForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(1000, 672);
            Controls.Add(lblForm);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblSure);
            Controls.Add(spnSure);
            Controls.Add(lblKonular);
            Controls.Add(cmbKonular);
            Controls.Add(lblZorluk);
            Controls.Add(cmbZorluk);
            Controls.Add(lblAdet);
            Controls.Add(spnAdet);
            Controls.Add(btnSec);
            Controls.Add(lblSorular);
            Controls.Add(txtAra);
            Controls.Add(gridSorular);
            Controls.Add(ozet);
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
            ((System.ComponentModel.ISupportInitialize)cmbKonular.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewSorular).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoMetin).EndInit();
            ((System.ComponentModel.ISupportInitialize)ozet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblForm;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtBaslik;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.SpinEdit spnSure;
        private DevExpress.XtraEditors.LabelControl lblKonular;
        private DevExpress.XtraEditors.CheckedComboBoxEdit cmbKonular;
        private DevExpress.XtraEditors.LabelControl lblZorluk;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbZorluk;
        private DevExpress.XtraEditors.LabelControl lblAdet;
        private DevExpress.XtraEditors.SpinEdit spnAdet;
        private DevExpress.XtraEditors.SimpleButton btnSec;
        private DevExpress.XtraEditors.LabelControl lblSorular;
        private DevExpress.XtraEditors.SearchControl txtAra;
        private DevExpress.XtraGrid.GridControl gridSorular;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSorular;
        private DevExpress.XtraGrid.Columns.GridColumn colMetin;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoMetin;
        private DevExpress.XtraGrid.Columns.GridColumn colKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colZorluk;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
        private DevExpress.XtraEditors.HtmlContentControl ozet;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
