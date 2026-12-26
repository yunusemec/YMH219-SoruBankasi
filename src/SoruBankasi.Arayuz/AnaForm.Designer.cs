namespace SoruBankasi.Arayuz
{
    partial class AnaForm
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
            pnlSol = new DevExpress.XtraEditors.PanelControl();
            menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            ogeAna = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeSorular = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeDersler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeSinavlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeSonuclar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            lblMarka = new DevExpress.XtraEditors.LabelControl();
            pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)pnlSol).BeginInit();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).BeginInit();
            pnlIcerik.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.Appearance.BackColor = System.Drawing.Color.FromArgb(27, 58, 176);
            pnlSol.Appearance.Options.UseBackColor = true;
            pnlSol.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSol.Controls.Add(menu);
            pnlSol.Controls.Add(lblMarka);
            pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSol.Location = new System.Drawing.Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new System.Drawing.Size(236, 760);
            pnlSol.TabIndex = 0;
            // 
            // menu
            // 
            menu.AllowItemSelection = true;
            menu.Appearance.AccordionControl.BackColor = System.Drawing.Color.FromArgb(27, 58, 176);
            menu.Appearance.AccordionControl.Options.UseBackColor = true;
            menu.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            menu.Appearance.Item.Hovered.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            menu.Appearance.Item.Hovered.Options.UseFont = true;
            menu.Appearance.Item.Normal.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            menu.Appearance.Item.Normal.Options.UseFont = true;
            menu.Appearance.Item.Pressed.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            menu.Appearance.Item.Pressed.Options.UseFont = true;
            menu.Dock = System.Windows.Forms.DockStyle.Fill;
            menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { ogeAna, ogeSorular, ogeDersler, ogeSinavlar, ogeSonuclar });
            menu.ItemHeight = 46;
            menu.Location = new System.Drawing.Point(0, 92);
            menu.Name = "menu";
            menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            menu.ShowFilterControl = DevExpress.XtraBars.Navigation.ShowFilterControl.Never;
            menu.Size = new System.Drawing.Size(236, 668);
            menu.TabIndex = 1;
            menu.CustomDrawElement += menu_CustomDrawElement;
            menu.ElementClick += menu_ElementClick;
            // 
            // ogeAna
            // 
            ogeAna.Name = "ogeAna";
            ogeAna.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ogeAna.Text = "Ana sayfa";
            // 
            // ogeSorular
            // 
            ogeSorular.Name = "ogeSorular";
            ogeSorular.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ogeSorular.Text = "Sorular";
            // 
            // ogeDersler
            // 
            ogeDersler.Name = "ogeDersler";
            ogeDersler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ogeDersler.Text = "Dersler ve konular";
            // 
            // ogeSinavlar
            // 
            ogeSinavlar.Name = "ogeSinavlar";
            ogeSinavlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ogeSinavlar.Text = "Sınavlar";
            // 
            // ogeSonuclar
            // 
            ogeSonuclar.Name = "ogeSonuclar";
            ogeSonuclar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ogeSonuclar.Text = "Sonuçlar";
            // 
            // lblMarka
            // 
            lblMarka.Appearance.BackColor = System.Drawing.Color.FromArgb(27, 58, 176);
            lblMarka.Appearance.Font = new System.Drawing.Font("Bahnschrift SemiBold", 15F);
            lblMarka.Appearance.ForeColor = System.Drawing.Color.White;
            lblMarka.Appearance.Options.UseBackColor = true;
            lblMarka.Appearance.Options.UseFont = true;
            lblMarka.Appearance.Options.UseForeColor = true;
            lblMarka.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMarka.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            lblMarka.IndentBetweenImageAndText = 12;
            lblMarka.Dock = System.Windows.Forms.DockStyle.Top;
            lblMarka.Location = new System.Drawing.Point(0, 0);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new System.Drawing.Size(236, 92);
            lblMarka.TabIndex = 0;
            lblMarka.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            lblMarka.Text = "Soru Bankası";
            // 
            // pnlIcerik
            // 
            pnlIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlIcerik.Location = new System.Drawing.Point(236, 0);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new System.Drawing.Size(1044, 760);
            pnlIcerik.TabIndex = 1;
            pnlIcerik.Padding = new System.Windows.Forms.Padding(26, 22, 26, 24);
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1280, 760);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlSol);
            MinimumSize = new System.Drawing.Size(1000, 600);
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Soru Bankası";
            SizeChanged += AnaForm_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)pnlSol).EndInit();
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)menu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).EndInit();
            pnlIcerik.ResumeLayout(false);
            pnlIcerik.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlSol;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeAna;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSorular;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeDersler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSinavlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSonuclar;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private DevExpress.XtraEditors.PanelControl pnlIcerik;
    }
}
