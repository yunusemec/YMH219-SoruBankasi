namespace SoruBankasi.Arayuz.Formlar
{
    partial class SoruDuzenleForm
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
            lblTur = new DevExpress.XtraEditors.LabelControl();
            rgTur = new DevExpress.XtraEditors.RadioGroup();
            lblMetin = new DevExpress.XtraEditors.LabelControl();
            txtMetin = new DevExpress.XtraEditors.MemoEdit();
            lblKonu = new DevExpress.XtraEditors.LabelControl();
            cmbKonu = new DevExpress.XtraEditors.LookUpEdit();
            btnOner = new DevExpress.XtraEditors.SimpleButton();
            lblOneri = new DevExpress.XtraEditors.LabelControl();
            rgOneri = new DevExpress.XtraEditors.RadioGroup();
            lblZorluk = new DevExpress.XtraEditors.LabelControl();
            cmbZorluk = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lblPuan = new DevExpress.XtraEditors.LabelControl();
            spnPuan = new DevExpress.XtraEditors.SpinEdit();
            lblCevap = new DevExpress.XtraEditors.LabelControl();
            pnlCoktanSecmeli = new DevExpress.XtraEditors.PanelControl();
            chkA = new DevExpress.XtraEditors.CheckEdit();
            txtA = new DevExpress.XtraEditors.TextEdit();
            chkB = new DevExpress.XtraEditors.CheckEdit();
            txtB = new DevExpress.XtraEditors.TextEdit();
            chkC = new DevExpress.XtraEditors.CheckEdit();
            txtC = new DevExpress.XtraEditors.TextEdit();
            chkD = new DevExpress.XtraEditors.CheckEdit();
            txtD = new DevExpress.XtraEditors.TextEdit();
            chkE = new DevExpress.XtraEditors.CheckEdit();
            txtE = new DevExpress.XtraEditors.TextEdit();
            pnlDogruYanlis = new DevExpress.XtraEditors.PanelControl();
            rgIfade = new DevExpress.XtraEditors.RadioGroup();
            pnlBosluk = new DevExpress.XtraEditors.PanelControl();
            txtCevap = new DevExpress.XtraEditors.TextEdit();
            lblIpucu = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)rgTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMetin.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonu.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rgOneri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnPuan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlCoktanSecmeli).BeginInit();
            pnlCoktanSecmeli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkA.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtA.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkB.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtB.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkC.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtC.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkD.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtD.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkE.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtE.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlDogruYanlis).BeginInit();
            pnlDogruYanlis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rgIfade.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlBosluk).BeginInit();
            pnlBosluk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblTur
            // 
            lblTur.Location = new System.Drawing.Point(24, 27);
            lblTur.Name = "lblTur";
            lblTur.Size = new System.Drawing.Size(60, 17);
            lblTur.TabIndex = 0;
            lblTur.Text = "Soru türü";
            // 
            // rgTur
            // 
            rgTur.EditValue = 0;
            rgTur.Location = new System.Drawing.Point(130, 18);
            rgTur.Name = "rgTur";
            rgTur.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgTur.Properties.Appearance.Options.UseBackColor = true;
            rgTur.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgTur.Properties.Columns = 3;
            rgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Çoktan seçmeli"), new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Doğru / Yanlış"), new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Boşluk doldurma") });
            rgTur.Size = new System.Drawing.Size(590, 36);
            rgTur.TabIndex = 1;
            rgTur.SelectedIndexChanged += rgTur_SelectedIndexChanged;
            // 
            // lblMetin
            // 
            lblMetin.Location = new System.Drawing.Point(24, 66);
            lblMetin.Name = "lblMetin";
            lblMetin.Size = new System.Drawing.Size(60, 17);
            lblMetin.TabIndex = 2;
            lblMetin.Text = "Soru metni";
            // 
            // txtMetin
            // 
            txtMetin.Location = new System.Drawing.Point(130, 62);
            txtMetin.Name = "txtMetin";
            txtMetin.Size = new System.Drawing.Size(590, 110);
            txtMetin.TabIndex = 3;
            // 
            // lblKonu
            // 
            lblKonu.Location = new System.Drawing.Point(24, 191);
            lblKonu.Name = "lblKonu";
            lblKonu.Size = new System.Drawing.Size(60, 17);
            lblKonu.TabIndex = 4;
            lblKonu.Text = "Konu";
            // 
            // cmbKonu
            // 
            cmbKonu.Location = new System.Drawing.Point(130, 186);
            cmbKonu.Name = "cmbKonu";
            cmbKonu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKonu.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Konu"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DersAdi", "Ders") });
            cmbKonu.Properties.DisplayMember = "Ad";
            cmbKonu.Properties.NullText = "";
            cmbKonu.Properties.PopupSizeable = false;
            cmbKonu.Properties.ShowFooter = false;
            cmbKonu.Properties.ValueMember = "Id";
            cmbKonu.Size = new System.Drawing.Size(390, 28);
            cmbKonu.TabIndex = 5;
            // 
            // btnOner
            // 
            btnOner.Location = new System.Drawing.Point(532, 184);
            btnOner.Name = "btnOner";
            btnOner.Size = new System.Drawing.Size(188, 32);
            btnOner.TabIndex = 6;
            btnOner.Text = "Konuyu öner";
            btnOner.Click += btnOner_Click;
            // 
            // lblOneri
            // 
            lblOneri.Appearance.ForeColor = System.Drawing.Color.FromArgb(95, 107, 122);
            lblOneri.Appearance.Options.UseForeColor = true;
            lblOneri.Location = new System.Drawing.Point(130, 226);
            lblOneri.Name = "lblOneri";
            lblOneri.Size = new System.Drawing.Size(590, 17);
            lblOneri.TabIndex = 7;
            lblOneri.Text = "Yapay zeka, soru metnine bakıp en olası üç konuyu önerir.";
            // 
            // rgOneri
            // 
            rgOneri.Location = new System.Drawing.Point(130, 218);
            rgOneri.Name = "rgOneri";
            rgOneri.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgOneri.Properties.Appearance.Options.UseBackColor = true;
            rgOneri.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgOneri.Properties.Columns = 1;
            rgOneri.Size = new System.Drawing.Size(590, 78);
            rgOneri.TabIndex = 8;
            rgOneri.Visible = false;
            rgOneri.SelectedIndexChanged += rgOneri_SelectedIndexChanged;
            // 
            // lblZorluk
            // 
            lblZorluk.Location = new System.Drawing.Point(24, 309);
            lblZorluk.Name = "lblZorluk";
            lblZorluk.Size = new System.Drawing.Size(60, 17);
            lblZorluk.TabIndex = 9;
            lblZorluk.Text = "Zorluk";
            // 
            // cmbZorluk
            // 
            cmbZorluk.Location = new System.Drawing.Point(130, 304);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbZorluk.Size = new System.Drawing.Size(150, 28);
            cmbZorluk.TabIndex = 10;
            // 
            // lblPuan
            // 
            lblPuan.Location = new System.Drawing.Point(312, 309);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new System.Drawing.Size(60, 17);
            lblPuan.TabIndex = 11;
            lblPuan.Text = "Puan";
            // 
            // spnPuan
            // 
            spnPuan.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnPuan.Location = new System.Drawing.Point(360, 304);
            spnPuan.Name = "spnPuan";
            spnPuan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnPuan.Properties.IsFloatValue = false;
            spnPuan.Properties.MaskSettings.Set("mask", "N00");
            spnPuan.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnPuan.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnPuan.Size = new System.Drawing.Size(90, 28);
            spnPuan.TabIndex = 12;
            // 
            // lblCevap
            // 
            lblCevap.Location = new System.Drawing.Point(24, 354);
            lblCevap.Name = "lblCevap";
            lblCevap.Size = new System.Drawing.Size(60, 17);
            lblCevap.TabIndex = 13;
            lblCevap.Text = "Cevap";
            // 
            // pnlCoktanSecmeli
            // 
            pnlCoktanSecmeli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlCoktanSecmeli.Controls.Add(chkA);
            pnlCoktanSecmeli.Controls.Add(txtA);
            pnlCoktanSecmeli.Controls.Add(chkB);
            pnlCoktanSecmeli.Controls.Add(txtB);
            pnlCoktanSecmeli.Controls.Add(chkC);
            pnlCoktanSecmeli.Controls.Add(txtC);
            pnlCoktanSecmeli.Controls.Add(chkD);
            pnlCoktanSecmeli.Controls.Add(txtD);
            pnlCoktanSecmeli.Controls.Add(chkE);
            pnlCoktanSecmeli.Controls.Add(txtE);
            pnlCoktanSecmeli.Location = new System.Drawing.Point(130, 346);
            pnlCoktanSecmeli.Name = "pnlCoktanSecmeli";
            pnlCoktanSecmeli.Size = new System.Drawing.Size(590, 194);
            pnlCoktanSecmeli.TabIndex = 14;
            // 
            // chkA
            // 
            chkA.Location = new System.Drawing.Point(0, 4);
            chkA.Name = "chkA";
            chkA.Properties.Caption = "A)";
            chkA.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
            chkA.Properties.RadioGroupIndex = 1;
            chkA.Size = new System.Drawing.Size(48, 24);
            chkA.TabIndex = 0;
            chkA.TabStop = false;
            // 
            // txtA
            // 
            txtA.Location = new System.Drawing.Point(52, 2);
            txtA.Name = "txtA";
            txtA.Size = new System.Drawing.Size(538, 28);
            txtA.TabIndex = 1;
            // 
            // chkB
            // 
            chkB.Location = new System.Drawing.Point(0, 42);
            chkB.Name = "chkB";
            chkB.Properties.Caption = "B)";
            chkB.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
            chkB.Properties.RadioGroupIndex = 1;
            chkB.Size = new System.Drawing.Size(48, 24);
            chkB.TabIndex = 2;
            chkB.TabStop = false;
            // 
            // txtB
            // 
            txtB.Location = new System.Drawing.Point(52, 40);
            txtB.Name = "txtB";
            txtB.Size = new System.Drawing.Size(538, 28);
            txtB.TabIndex = 3;
            // 
            // chkC
            // 
            chkC.Location = new System.Drawing.Point(0, 80);
            chkC.Name = "chkC";
            chkC.Properties.Caption = "C)";
            chkC.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
            chkC.Properties.RadioGroupIndex = 1;
            chkC.Size = new System.Drawing.Size(48, 24);
            chkC.TabIndex = 4;
            chkC.TabStop = false;
            // 
            // txtC
            // 
            txtC.Location = new System.Drawing.Point(52, 78);
            txtC.Name = "txtC";
            txtC.Size = new System.Drawing.Size(538, 28);
            txtC.TabIndex = 5;
            // 
            // chkD
            // 
            chkD.Location = new System.Drawing.Point(0, 118);
            chkD.Name = "chkD";
            chkD.Properties.Caption = "D)";
            chkD.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
            chkD.Properties.RadioGroupIndex = 1;
            chkD.Size = new System.Drawing.Size(48, 24);
            chkD.TabIndex = 6;
            chkD.TabStop = false;
            // 
            // txtD
            // 
            txtD.Location = new System.Drawing.Point(52, 116);
            txtD.Name = "txtD";
            txtD.Size = new System.Drawing.Size(538, 28);
            txtD.TabIndex = 7;
            // 
            // chkE
            // 
            chkE.Location = new System.Drawing.Point(0, 156);
            chkE.Name = "chkE";
            chkE.Properties.Caption = "E)";
            chkE.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
            chkE.Properties.RadioGroupIndex = 1;
            chkE.Size = new System.Drawing.Size(48, 24);
            chkE.TabIndex = 8;
            chkE.TabStop = false;
            // 
            // txtE
            // 
            txtE.Location = new System.Drawing.Point(52, 154);
            txtE.Name = "txtE";
            txtE.Size = new System.Drawing.Size(538, 28);
            txtE.TabIndex = 9;
            // 
            // pnlDogruYanlis
            // 
            pnlDogruYanlis.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlDogruYanlis.Controls.Add(rgIfade);
            pnlDogruYanlis.Location = new System.Drawing.Point(130, 346);
            pnlDogruYanlis.Name = "pnlDogruYanlis";
            pnlDogruYanlis.Size = new System.Drawing.Size(590, 194);
            pnlDogruYanlis.TabIndex = 15;
            // 
            // rgIfade
            // 
            rgIfade.EditValue = true;
            rgIfade.Location = new System.Drawing.Point(0, 2);
            rgIfade.Name = "rgIfade";
            rgIfade.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgIfade.Properties.Appearance.Options.UseBackColor = true;
            rgIfade.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgIfade.Properties.Columns = 2;
            rgIfade.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "İfade doğru"), new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "İfade yanlış") });
            rgIfade.Size = new System.Drawing.Size(320, 32);
            rgIfade.TabIndex = 0;
            // 
            // pnlBosluk
            // 
            pnlBosluk.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlBosluk.Controls.Add(txtCevap);
            pnlBosluk.Controls.Add(lblIpucu);
            pnlBosluk.Location = new System.Drawing.Point(130, 346);
            pnlBosluk.Name = "pnlBosluk";
            pnlBosluk.Size = new System.Drawing.Size(590, 194);
            pnlBosluk.TabIndex = 16;
            // 
            // txtCevap
            // 
            txtCevap.Location = new System.Drawing.Point(0, 2);
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new System.Drawing.Size(320, 28);
            txtCevap.TabIndex = 0;
            // 
            // lblIpucu
            // 
            lblIpucu.Location = new System.Drawing.Point(0, 40);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new System.Drawing.Size(420, 17);
            lblIpucu.TabIndex = 1;
            lblIpucu.Text = "Büyük küçük harf fark etmez. Tek harflik yazım hatasına yarım puan verilir.";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new System.Drawing.Point(478, 556);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(126, 36);
            btnKaydet.TabIndex = 17;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(614, 556);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(106, 36);
            btnVazgec.TabIndex = 18;
            btnVazgec.Text = "Vazgeç";
            // 
            // SoruDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AcceptButton = btnKaydet;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(744, 608);
            Controls.Add(lblTur);
            Controls.Add(rgTur);
            Controls.Add(lblMetin);
            Controls.Add(txtMetin);
            Controls.Add(lblKonu);
            Controls.Add(cmbKonu);
            Controls.Add(btnOner);
            Controls.Add(lblOneri);
            Controls.Add(rgOneri);
            Controls.Add(lblZorluk);
            Controls.Add(cmbZorluk);
            Controls.Add(lblPuan);
            Controls.Add(spnPuan);
            Controls.Add(lblCevap);
            Controls.Add(pnlCoktanSecmeli);
            Controls.Add(pnlDogruYanlis);
            Controls.Add(pnlBosluk);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            IconOptions.ShowIcon = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SoruDuzenleForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Soru";
            ((System.ComponentModel.ISupportInitialize)rgTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMetin.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonu.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)rgOneri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbZorluk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnPuan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlCoktanSecmeli).EndInit();
            pnlCoktanSecmeli.ResumeLayout(false);
            pnlCoktanSecmeli.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chkA.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtA.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkB.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtB.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkC.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtC.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkD.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtD.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkE.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtE.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlDogruYanlis).EndInit();
            pnlDogruYanlis.ResumeLayout(false);
            pnlDogruYanlis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)rgIfade.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlBosluk).EndInit();
            pnlBosluk.ResumeLayout(false);
            pnlBosluk.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtCevap.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.RadioGroup rgTur;
        private DevExpress.XtraEditors.LabelControl lblMetin;
        private DevExpress.XtraEditors.MemoEdit txtMetin;
        private DevExpress.XtraEditors.LabelControl lblKonu;
        private DevExpress.XtraEditors.LookUpEdit cmbKonu;
        private DevExpress.XtraEditors.SimpleButton btnOner;
        private DevExpress.XtraEditors.LabelControl lblOneri;
        private DevExpress.XtraEditors.RadioGroup rgOneri;
        private DevExpress.XtraEditors.LabelControl lblZorluk;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbZorluk;
        private DevExpress.XtraEditors.LabelControl lblPuan;
        private DevExpress.XtraEditors.SpinEdit spnPuan;
        private DevExpress.XtraEditors.LabelControl lblCevap;
        private DevExpress.XtraEditors.PanelControl pnlCoktanSecmeli;
        private DevExpress.XtraEditors.CheckEdit chkA;
        private DevExpress.XtraEditors.TextEdit txtA;
        private DevExpress.XtraEditors.CheckEdit chkB;
        private DevExpress.XtraEditors.TextEdit txtB;
        private DevExpress.XtraEditors.CheckEdit chkC;
        private DevExpress.XtraEditors.TextEdit txtC;
        private DevExpress.XtraEditors.CheckEdit chkD;
        private DevExpress.XtraEditors.TextEdit txtD;
        private DevExpress.XtraEditors.CheckEdit chkE;
        private DevExpress.XtraEditors.TextEdit txtE;
        private DevExpress.XtraEditors.PanelControl pnlDogruYanlis;
        private DevExpress.XtraEditors.RadioGroup rgIfade;
        private DevExpress.XtraEditors.PanelControl pnlBosluk;
        private DevExpress.XtraEditors.TextEdit txtCevap;
        private DevExpress.XtraEditors.LabelControl lblIpucu;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
