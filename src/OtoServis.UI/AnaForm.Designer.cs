namespace OtoServis.UI;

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
        components = new System.ComponentModel.Container();
        ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
        btnMusteriler = new DevExpress.XtraBars.BarButtonItem();
        btnAraclar = new DevExpress.XtraBars.BarButtonItem();
        btnServisKayitlari = new DevExpress.XtraBars.BarButtonItem();
        btnParcalar = new DevExpress.XtraBars.BarButtonItem();
        btnPersonel = new DevExpress.XtraBars.BarButtonItem();
        ribbonPageServis = new DevExpress.XtraBars.Ribbon.RibbonPage();
        grpKayitlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        grpStokPersonel = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        tabbedMdiManager = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tabbedMdiManager).BeginInit();
        SuspendLayout();
        // 
        // ribbonControl
        // 
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            ribbonControl.ExpandCollapseItem,
            btnMusteriler,
            btnAraclar,
            btnServisKayitlari,
            btnParcalar,
            btnPersonel});
        ribbonControl.Location = new System.Drawing.Point(0, 0);
        ribbonControl.MaxItemId = 6;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageServis });
        ribbonControl.Size = new System.Drawing.Size(1100, 160);
        // 
        // btnMusteriler
        // 
        btnMusteriler.Caption = "Müşteriler";
        btnMusteriler.Id = 1;
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnMusteriler.ItemClick += btnMusteriler_ItemClick;
        // 
        // btnAraclar
        // 
        btnAraclar.Caption = "Araçlar";
        btnAraclar.Id = 2;
        btnAraclar.Name = "btnAraclar";
        btnAraclar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnAraclar.ItemClick += btnAraclar_ItemClick;
        // 
        // btnServisKayitlari
        // 
        btnServisKayitlari.Caption = "Servis Kayıtları";
        btnServisKayitlari.Id = 3;
        btnServisKayitlari.Name = "btnServisKayitlari";
        btnServisKayitlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnServisKayitlari.ItemClick += btnServisKayitlari_ItemClick;
        // 
        // btnParcalar
        // 
        btnParcalar.Caption = "Parçalar";
        btnParcalar.Id = 4;
        btnParcalar.Name = "btnParcalar";
        btnParcalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnParcalar.ItemClick += btnParcalar_ItemClick;
        // 
        // btnPersonel
        // 
        btnPersonel.Caption = "Personel";
        btnPersonel.Id = 5;
        btnPersonel.Name = "btnPersonel";
        btnPersonel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnPersonel.ItemClick += btnPersonel_ItemClick;
        // 
        // ribbonPageServis
        // 
        ribbonPageServis.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpKayitlar, grpStokPersonel });
        ribbonPageServis.Name = "ribbonPageServis";
        ribbonPageServis.Text = "Servis";
        // 
        // grpKayitlar
        // 
        grpKayitlar.ItemLinks.Add(btnMusteriler);
        grpKayitlar.ItemLinks.Add(btnAraclar);
        grpKayitlar.ItemLinks.Add(btnServisKayitlari);
        grpKayitlar.Name = "grpKayitlar";
        grpKayitlar.Text = "Kayıtlar";
        // 
        // grpStokPersonel
        // 
        grpStokPersonel.ItemLinks.Add(btnParcalar);
        grpStokPersonel.ItemLinks.Add(btnPersonel);
        grpStokPersonel.Name = "grpStokPersonel";
        grpStokPersonel.Text = "Stok ve Personel";
        // 
        // tabbedMdiManager
        // 
        tabbedMdiManager.MdiParent = this;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1100, 700);
        Controls.Add(ribbonControl);
        IsMdiContainer = true;
        Name = "AnaForm";
        Ribbon = ribbonControl;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Oto Servis Otomasyonu";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)tabbedMdiManager).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.BarButtonItem btnMusteriler;
    private DevExpress.XtraBars.BarButtonItem btnAraclar;
    private DevExpress.XtraBars.BarButtonItem btnServisKayitlari;
    private DevExpress.XtraBars.BarButtonItem btnParcalar;
    private DevExpress.XtraBars.BarButtonItem btnPersonel;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageServis;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpKayitlar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpStokPersonel;
    private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager tabbedMdiManager;
}
