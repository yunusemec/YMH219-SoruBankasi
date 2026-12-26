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
            menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            ogeSorular = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeDersler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeSinavlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ogeSonuclar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).BeginInit();
            SuspendLayout();
            // 
            // menu
            // 
            menu.AllowItemSelection = true;
            menu.Dock = System.Windows.Forms.DockStyle.Left;
            menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { ogeSorular, ogeDersler, ogeSinavlar, ogeSonuclar });
            menu.Location = new System.Drawing.Point(0, 0);
            menu.Name = "menu";
            menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            menu.ShowFilterControl = DevExpress.XtraBars.Navigation.ShowFilterControl.Never;
            menu.Size = new System.Drawing.Size(220, 700);
            menu.TabIndex = 0;
            menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            menu.ElementClick += menu_ElementClick;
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
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(220, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(960, 56);
            pnlUst.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(70, 28);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sorular";
            // 
            // pnlIcerik
            // 
            pnlIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlIcerik.Location = new System.Drawing.Point(220, 56);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);
            pnlIcerik.Size = new System.Drawing.Size(960, 644);
            pnlIcerik.TabIndex = 2;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1180, 700);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(menu);
            MinimumSize = new System.Drawing.Size(1000, 600);
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Soru Bankası";
            ((System.ComponentModel.ISupportInitialize)menu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSorular;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeDersler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSinavlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ogeSonuclar;
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.PanelControl pnlIcerik;
    }
}
