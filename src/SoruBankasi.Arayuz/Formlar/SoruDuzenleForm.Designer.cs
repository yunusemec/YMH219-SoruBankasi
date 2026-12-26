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
            lblForm = new DevExpress.XtraEditors.LabelControl();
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
            lblOnizleme = new DevExpress.XtraEditors.LabelControl();
            kart = new DevExpress.XtraEditors.HtmlContentControl();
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
            ((System.ComponentModel.ISupportInitialize)kart).BeginInit();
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
            lblForm.Text = "Yeni soru";
            // 
            // rgTur
            // 
            rgTur.EditValue = 0;
            rgTur.Location = new System.Drawing.Point(22, 56);
            rgTur.Name = "rgTur";
            rgTur.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgTur.Properties.Appearance.Options.UseBackColor = true;
            rgTur.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgTur.Properties.Columns = 3;
            rgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Çoktan seçmeli"), new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Doğru / Yanlış"), new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Boşluk doldurma") });
            rgTur.Size = new System.Drawing.Size(590, 34);
            rgTur.TabIndex = 1;
            rgTur.SelectedIndexChanged += rgTur_SelectedIndexChanged;
            // 
            // lblMetin
            // 
            lblMetin.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblMetin.Appearance.Options.UseForeColor = true;
            lblMetin.Location = new System.Drawing.Point(28, 98);
            lblMetin.Name = "lblMetin";
            lblMetin.Size = new System.Drawing.Size(60, 17);
            lblMetin.TabIndex = 2;
            lblMetin.Text = "Soru metni";
            // 
            // txtMetin
            // 
            txtMetin.Location = new System.Drawing.Point(28, 118);
            txtMetin.Name = "txtMetin";
            txtMetin.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtMetin.Properties.Appearance.Options.UseFont = true;
            txtMetin.Properties.ScrollBars = System.Windows.Forms.ScrollBars.None;
            txtMetin.Size = new System.Drawing.Size(580, 88);
            txtMetin.TabIndex = 3;
            txtMetin.EditValueChanged += alan_EditValueChanged;
            // 
            // lblKonu
            // 
            lblKonu.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblKonu.Appearance.Options.UseForeColor = true;
            lblKonu.Location = new System.Drawing.Point(28, 216);
            lblKonu.Name = "lblKonu";
            lblKonu.Size = new System.Drawing.Size(60, 17);
            lblKonu.TabIndex = 4;
            lblKonu.Text = "Konu";
            // 
            // cmbKonu
            // 
            cmbKonu.Location = new System.Drawing.Point(28, 236);
            cmbKonu.Name = "cmbKonu";
            cmbKonu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKonu.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Konu"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DersAdi", "Ders") });
            cmbKonu.Properties.DisplayMember = "Ad";
            cmbKonu.Properties.NullText = "";
            cmbKonu.Properties.PopupSizeable = false;
            cmbKonu.Properties.ShowFooter = false;
            cmbKonu.Properties.ValueMember = "Id";
            cmbKonu.Size = new System.Drawing.Size(400, 30);
            cmbKonu.TabIndex = 5;
            cmbKonu.EditValueChanged += alan_EditValueChanged;
            // 
            // btnOner
            // 
            btnOner.Location = new System.Drawing.Point(440, 234);
            btnOner.Name = "btnOner";
            btnOner.Size = new System.Drawing.Size(168, 34);
            btnOner.TabIndex = 6;
            btnOner.Text = "Konuyu öner";
            btnOner.Click += btnOner_Click;
            // 
            // lblOneri
            // 
            lblOneri.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblOneri.Appearance.Options.UseForeColor = true;
            lblOneri.Location = new System.Drawing.Point(28, 276);
            lblOneri.Name = "lblOneri";
            lblOneri.Size = new System.Drawing.Size(580, 17);
            lblOneri.TabIndex = 7;
            lblOneri.Text = "Yapay zeka, soru metnine bakıp en olası üç konuyu önerir.";
            // 
            // rgOneri
            // 
            rgOneri.Location = new System.Drawing.Point(22, 270);
            rgOneri.Name = "rgOneri";
            rgOneri.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgOneri.Properties.Appearance.Options.UseBackColor = true;
            rgOneri.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgOneri.Properties.Columns = 1;
            rgOneri.Size = new System.Drawing.Size(590, 74);
            rgOneri.TabIndex = 8;
            rgOneri.Visible = false;
            rgOneri.SelectedIndexChanged += rgOneri_SelectedIndexChanged;
            // 
            // lblZorluk
            // 
            lblZorluk.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblZorluk.Appearance.Options.UseForeColor = true;
            lblZorluk.Location = new System.Drawing.Point(28, 350);
            lblZorluk.Name = "lblZorluk";
            lblZorluk.Size = new System.Drawing.Size(60, 17);
            lblZorluk.TabIndex = 9;
            lblZorluk.Text = "Zorluk";
            // 
            // cmbZorluk
            // 
            cmbZorluk.Location = new System.Drawing.Point(28, 370);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbZorluk.Size = new System.Drawing.Size(190, 30);
            cmbZorluk.TabIndex = 10;
            cmbZorluk.EditValueChanged += alan_EditValueChanged;
            // 
            // lblPuan
            // 
            lblPuan.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblPuan.Appearance.Options.UseForeColor = true;
            lblPuan.Location = new System.Drawing.Point(232, 350);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new System.Drawing.Size(60, 17);
            lblPuan.TabIndex = 11;
            lblPuan.Text = "Puan";
            // 
            // spnPuan
            // 
            spnPuan.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnPuan.Location = new System.Drawing.Point(232, 370);
            spnPuan.Name = "spnPuan";
            spnPuan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnPuan.Properties.IsFloatValue = false;
            spnPuan.Properties.MaskSettings.Set("mask", "N00");
            spnPuan.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnPuan.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnPuan.Size = new System.Drawing.Size(100, 30);
            spnPuan.TabIndex = 12;
            spnPuan.EditValueChanged += alan_EditValueChanged;
            // 
            // lblCevap
            // 
            lblCevap.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblCevap.Appearance.Options.UseForeColor = true;
            lblCevap.Location = new System.Drawing.Point(28, 412);
            lblCevap.Name = "lblCevap";
            lblCevap.Size = new System.Drawing.Size(60, 17);
            lblCevap.TabIndex = 13;
            lblCevap.Text = "Seçenekler (doğru olanı işaretle)";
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
            pnlCoktanSecmeli.Location = new System.Drawing.Point(28, 432);
            pnlCoktanSecmeli.Name = "pnlCoktanSecmeli";
            pnlCoktanSecmeli.Size = new System.Drawing.Size(580, 194);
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
            chkA.EditValueChanged += alan_EditValueChanged;
            // 
            // txtA
            // 
            txtA.Location = new System.Drawing.Point(52, 1);
            txtA.Name = "txtA";
            txtA.Size = new System.Drawing.Size(528, 30);
            txtA.TabIndex = 1;
            txtA.EditValueChanged += alan_EditValueChanged;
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
            chkB.EditValueChanged += alan_EditValueChanged;
            // 
            // txtB
            // 
            txtB.Location = new System.Drawing.Point(52, 39);
            txtB.Name = "txtB";
            txtB.Size = new System.Drawing.Size(528, 30);
            txtB.TabIndex = 3;
            txtB.EditValueChanged += alan_EditValueChanged;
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
            chkC.EditValueChanged += alan_EditValueChanged;
            // 
            // txtC
            // 
            txtC.Location = new System.Drawing.Point(52, 77);
            txtC.Name = "txtC";
            txtC.Size = new System.Drawing.Size(528, 30);
            txtC.TabIndex = 5;
            txtC.EditValueChanged += alan_EditValueChanged;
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
            chkD.EditValueChanged += alan_EditValueChanged;
            // 
            // txtD
            // 
            txtD.Location = new System.Drawing.Point(52, 115);
            txtD.Name = "txtD";
            txtD.Size = new System.Drawing.Size(528, 30);
            txtD.TabIndex = 7;
            txtD.EditValueChanged += alan_EditValueChanged;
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
            chkE.EditValueChanged += alan_EditValueChanged;
            // 
            // txtE
            // 
            txtE.Location = new System.Drawing.Point(52, 153);
            txtE.Name = "txtE";
            txtE.Size = new System.Drawing.Size(528, 30);
            txtE.TabIndex = 9;
            txtE.EditValueChanged += alan_EditValueChanged;
            // 
            // pnlDogruYanlis
            // 
            pnlDogruYanlis.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlDogruYanlis.Controls.Add(rgIfade);
            pnlDogruYanlis.Location = new System.Drawing.Point(28, 432);
            pnlDogruYanlis.Name = "pnlDogruYanlis";
            pnlDogruYanlis.Size = new System.Drawing.Size(580, 194);
            pnlDogruYanlis.TabIndex = 15;
            // 
            // rgIfade
            // 
            rgIfade.EditValue = true;
            rgIfade.Location = new System.Drawing.Point(-6, 2);
            rgIfade.Name = "rgIfade";
            rgIfade.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgIfade.Properties.Appearance.Options.UseBackColor = true;
            rgIfade.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgIfade.Properties.Columns = 2;
            rgIfade.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "İfade doğru"), new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "İfade yanlış") });
            rgIfade.Size = new System.Drawing.Size(320, 32);
            rgIfade.TabIndex = 0;
            rgIfade.EditValueChanged += alan_EditValueChanged;
            // 
            // pnlBosluk
            // 
            pnlBosluk.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlBosluk.Controls.Add(txtCevap);
            pnlBosluk.Controls.Add(lblIpucu);
            pnlBosluk.Location = new System.Drawing.Point(28, 432);
            pnlBosluk.Name = "pnlBosluk";
            pnlBosluk.Size = new System.Drawing.Size(580, 194);
            pnlBosluk.TabIndex = 16;
            // 
            // txtCevap
            // 
            txtCevap.Location = new System.Drawing.Point(0, 2);
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new System.Drawing.Size(320, 30);
            txtCevap.TabIndex = 0;
            txtCevap.EditValueChanged += alan_EditValueChanged;
            // 
            // lblIpucu
            // 
            lblIpucu.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblIpucu.Appearance.Options.UseForeColor = true;
            lblIpucu.Location = new System.Drawing.Point(0, 42);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new System.Drawing.Size(420, 17);
            lblIpucu.TabIndex = 1;
            lblIpucu.Text = "Büyük küçük harf fark etmez. Tek harflik yazım hatasına yarım puan verilir.";
            // 
            // lblOnizleme
            // 
            lblOnizleme.Appearance.ForeColor = System.Drawing.Color.FromArgb(92, 100, 122);
            lblOnizleme.Appearance.Options.UseForeColor = true;
            lblOnizleme.Location = new System.Drawing.Point(636, 62);
            lblOnizleme.Name = "lblOnizleme";
            lblOnizleme.Size = new System.Drawing.Size(60, 17);
            lblOnizleme.TabIndex = 17;
            lblOnizleme.Text = "Sorunun kartı (yazdıkça değişir)";
            // 
            // kart
            // 
            kart.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            kart.Location = new System.Drawing.Point(636, 86);
            kart.Name = "kart";
            kart.Size = new System.Drawing.Size(336, 488);
            kart.TabIndex = 18;
            kart.AutoScroll = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnKaydet.Location = new System.Drawing.Point(712, 588);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(142, 38);
            btnKaydet.TabIndex = 19;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(862, 588);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(110, 38);
            btnVazgec.TabIndex = 20;
            btnVazgec.Text = "Vazgeç";
            // 
            // SoruDuzenleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AcceptButton = btnKaydet;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(1000, 650);
            Controls.Add(lblForm);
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
            Controls.Add(lblOnizleme);
            Controls.Add(kart);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            IconOptions.ShowIcon = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SoruDuzenleForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni soru";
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
            ((System.ComponentModel.ISupportInitialize)kart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblForm;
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
        private DevExpress.XtraEditors.LabelControl lblOnizleme;
        private DevExpress.XtraEditors.HtmlContentControl kart;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
