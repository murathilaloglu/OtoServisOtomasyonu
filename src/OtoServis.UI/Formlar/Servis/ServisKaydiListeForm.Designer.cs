namespace OtoServis.UI.Formlar.Servis;

partial class ServisKaydiListeForm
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
        panelUst = new DevExpress.XtraEditors.PanelControl();
        btnYenile = new DevExpress.XtraEditors.SimpleButton();
        btnSil = new DevExpress.XtraEditors.SimpleButton();
        btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnYeni = new DevExpress.XtraEditors.SimpleButton();
        gridControl = new DevExpress.XtraGrid.GridControl();
        gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)panelUst).BeginInit();
        panelUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
        SuspendLayout();
        // 
        // panelUst
        // 
        panelUst.Controls.Add(btnYenile);
        panelUst.Controls.Add(btnSil);
        panelUst.Controls.Add(btnDuzenle);
        panelUst.Controls.Add(btnYeni);
        panelUst.Dock = System.Windows.Forms.DockStyle.Top;
        panelUst.Location = new System.Drawing.Point(0, 0);
        panelUst.Name = "panelUst";
        panelUst.Size = new System.Drawing.Size(900, 52);
        panelUst.TabIndex = 0;
        // 
        // btnYeni
        // 
        btnYeni.Location = new System.Drawing.Point(12, 12);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new System.Drawing.Size(120, 28);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "Yeni Kayıt";
        btnYeni.Click += btnYeni_Click;
        // 
        // btnDuzenle
        // 
        btnDuzenle.Location = new System.Drawing.Point(140, 12);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new System.Drawing.Size(100, 28);
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Aç";
        btnDuzenle.Click += btnDuzenle_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new System.Drawing.Point(248, 12);
        btnSil.Name = "btnSil";
        btnSil.Size = new System.Drawing.Size(100, 28);
        btnSil.TabIndex = 2;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        // 
        // btnYenile
        // 
        btnYenile.Location = new System.Drawing.Point(356, 12);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new System.Drawing.Size(100, 28);
        btnYenile.TabIndex = 3;
        btnYenile.Text = "Yenile";
        btnYenile.Click += btnYenile_Click;
        // 
        // gridControl
        // 
        gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
        gridControl.Location = new System.Drawing.Point(0, 52);
        gridControl.MainView = gridView;
        gridControl.Name = "gridControl";
        gridControl.Size = new System.Drawing.Size(900, 448);
        gridControl.TabIndex = 1;
        gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
        // 
        // gridView
        // 
        gridView.GridControl = gridControl;
        gridView.Name = "gridView";
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsDetail.EnableMasterViewMode = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Plaka, müşteri, şikâyet veya personele göre ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsView.ShowAutoFilterRow = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.DoubleClick += gridView_DoubleClick;
        // 
        // ServisKaydiListeForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(900, 500);
        Controls.Add(gridControl);
        Controls.Add(panelUst);
        Name = "ServisKaydiListeForm";
        Text = "Servis Kayıtları";
        ((System.ComponentModel.ISupportInitialize)panelUst).EndInit();
        panelUst.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl panelUst;
    private DevExpress.XtraEditors.SimpleButton btnYeni;
    private DevExpress.XtraEditors.SimpleButton btnDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnSil;
    private DevExpress.XtraEditors.SimpleButton btnYenile;
    private DevExpress.XtraGrid.GridControl gridControl;
    private DevExpress.XtraGrid.Views.Grid.GridView gridView;
}
