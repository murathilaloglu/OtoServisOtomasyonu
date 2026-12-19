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
        fluentDesignFormContainer = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
        accordionControl = new DevExpress.XtraBars.Navigation.AccordionControl();
        elmAnaSayfa = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmServis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmMusteriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmAraclar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmParcalar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmPersonel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        fluentDesignFormControl = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
        skinPaletteItem = new DevExpress.XtraBars.SkinPaletteDropDownButtonItem();
        ((System.ComponentModel.ISupportInitialize)accordionControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl).BeginInit();
        SuspendLayout();
        // 
        // fluentDesignFormContainer
        // 
        fluentDesignFormContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        fluentDesignFormContainer.Location = new System.Drawing.Point(240, 31);
        fluentDesignFormContainer.Name = "fluentDesignFormContainer";
        fluentDesignFormContainer.Size = new System.Drawing.Size(1060, 739);
        fluentDesignFormContainer.TabIndex = 0;
        // 
        // accordionControl
        // 
        accordionControl.AllowItemSelection = true;
        accordionControl.Dock = System.Windows.Forms.DockStyle.Left;
        accordionControl.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            elmAnaSayfa,
            elmServis,
            elmMusteriler,
            elmAraclar,
            elmParcalar,
            elmPersonel});
        accordionControl.Location = new System.Drawing.Point(0, 31);
        accordionControl.Name = "accordionControl";
        accordionControl.Size = new System.Drawing.Size(240, 739);
        accordionControl.TabIndex = 1;
        accordionControl.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
        // 
        // elmAnaSayfa
        // 
        elmAnaSayfa.Name = "elmAnaSayfa";
        elmAnaSayfa.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmAnaSayfa.Text = "Ana Sayfa";
        elmAnaSayfa.Click += elmAnaSayfa_Click;
        // 
        // elmServis
        // 
        elmServis.Name = "elmServis";
        elmServis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmServis.Text = "Servis Kayıtları";
        elmServis.Click += elmServis_Click;
        // 
        // elmMusteriler
        // 
        elmMusteriler.Name = "elmMusteriler";
        elmMusteriler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmMusteriler.Text = "Müşteriler";
        elmMusteriler.Click += elmMusteriler_Click;
        // 
        // elmAraclar
        // 
        elmAraclar.Name = "elmAraclar";
        elmAraclar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmAraclar.Text = "Araçlar";
        elmAraclar.Click += elmAraclar_Click;
        // 
        // elmParcalar
        // 
        elmParcalar.Name = "elmParcalar";
        elmParcalar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmParcalar.Text = "Parçalar";
        elmParcalar.Click += elmParcalar_Click;
        // 
        // elmPersonel
        // 
        elmPersonel.Name = "elmPersonel";
        elmPersonel.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmPersonel.Text = "Personel";
        elmPersonel.Click += elmPersonel_Click;
        // 
        // fluentDesignFormControl
        // 
        fluentDesignFormControl.FluentDesignForm = this;
        fluentDesignFormControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { skinPaletteItem });
        fluentDesignFormControl.Location = new System.Drawing.Point(0, 0);
        fluentDesignFormControl.Name = "fluentDesignFormControl";
        fluentDesignFormControl.Size = new System.Drawing.Size(1300, 31);
        fluentDesignFormControl.TabIndex = 2;
        fluentDesignFormControl.TabStop = false;
        fluentDesignFormControl.TitleItemLinks.Add(skinPaletteItem);
        // 
        // skinPaletteItem
        // 
        skinPaletteItem.Id = 0;
        skinPaletteItem.Name = "skinPaletteItem";
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1300, 770);
        ControlContainer = fluentDesignFormContainer;
        Controls.Add(fluentDesignFormContainer);
        Controls.Add(accordionControl);
        Controls.Add(fluentDesignFormControl);
        FluentDesignFormControl = fluentDesignFormControl;
        Name = "AnaForm";
        NavigationControl = accordionControl;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "OtoSis • Oto Servis Sistemi";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)accordionControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer;
    private DevExpress.XtraBars.Navigation.AccordionControl accordionControl;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmAnaSayfa;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmServis;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmMusteriler;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmAraclar;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmParcalar;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmPersonel;
    private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl;
    private DevExpress.XtraBars.SkinPaletteDropDownButtonItem skinPaletteItem;
}
