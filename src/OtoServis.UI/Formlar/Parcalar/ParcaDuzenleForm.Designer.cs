namespace OtoServis.UI.Formlar.Parcalar;

partial class ParcaDuzenleForm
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
        lblKod = new DevExpress.XtraEditors.LabelControl();
        txtKod = new DevExpress.XtraEditors.TextEdit();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblStok = new DevExpress.XtraEditors.LabelControl();
        spnStok = new DevExpress.XtraEditors.SpinEdit();
        lblFiyat = new DevExpress.XtraEditors.LabelControl();
        spnFiyat = new DevExpress.XtraEditors.SpinEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnStok.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblKod
        // 
        lblKod.Location = new System.Drawing.Point(20, 23);
        lblKod.Name = "lblKod";
        lblKod.Text = "Parça Kodu *";
        // 
        // txtKod
        // 
        txtKod.Location = new System.Drawing.Point(120, 20);
        txtKod.Name = "txtKod";
        txtKod.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        txtKod.Properties.MaxLength = 30;
        txtKod.Properties.NullValuePrompt = "FRN-BLT-001";
        txtKod.Size = new System.Drawing.Size(270, 24);
        txtKod.TabIndex = 0;
        // 
        // lblAd
        // 
        lblAd.Location = new System.Drawing.Point(20, 59);
        lblAd.Name = "lblAd";
        lblAd.Text = "Parça Adı *";
        // 
        // txtAd
        // 
        txtAd.Location = new System.Drawing.Point(120, 56);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 100;
        txtAd.Size = new System.Drawing.Size(270, 24);
        txtAd.TabIndex = 1;
        // 
        // lblStok
        // 
        lblStok.Location = new System.Drawing.Point(20, 95);
        lblStok.Name = "lblStok";
        lblStok.Text = "Stok Miktarı";
        // 
        // spnStok
        // 
        spnStok.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnStok.Location = new System.Drawing.Point(120, 92);
        spnStok.Name = "spnStok";
        spnStok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnStok.Properties.IsFloatValue = false;
        spnStok.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnStok.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        spnStok.Size = new System.Drawing.Size(120, 24);
        spnStok.TabIndex = 2;
        // 
        // lblFiyat
        // 
        lblFiyat.Location = new System.Drawing.Point(20, 131);
        lblFiyat.Name = "lblFiyat";
        lblFiyat.Text = "Birim Fiyat (₺) *";
        // 
        // spnFiyat
        // 
        spnFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnFiyat.Location = new System.Drawing.Point(120, 128);
        spnFiyat.Name = "spnFiyat";
        spnFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnFiyat.Properties.DisplayFormat.FormatString = "n2";
        spnFiyat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnFiyat.Properties.EditFormat.FormatString = "n2";
        spnFiyat.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnFiyat.Properties.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        spnFiyat.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnFiyat.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
        spnFiyat.Size = new System.Drawing.Size(150, 24);
        spnFiyat.TabIndex = 3;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new System.Drawing.Point(184, 176);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(100, 30);
        btnKaydet.TabIndex = 4;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnIptal.Location = new System.Drawing.Point(290, 176);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new System.Drawing.Size(100, 30);
        btnIptal.TabIndex = 5;
        btnIptal.Text = "İptal";
        // 
        // ParcaDuzenleForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new System.Drawing.Size(412, 224);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(spnFiyat);
        Controls.Add(lblFiyat);
        Controls.Add(spnStok);
        Controls.Add(lblStok);
        Controls.Add(txtAd);
        Controls.Add(lblAd);
        Controls.Add(txtKod);
        Controls.Add(lblKod);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ParcaDuzenleForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Parça";
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnStok.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKod;
    private DevExpress.XtraEditors.TextEdit txtKod;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblStok;
    private DevExpress.XtraEditors.SpinEdit spnStok;
    private DevExpress.XtraEditors.LabelControl lblFiyat;
    private DevExpress.XtraEditors.SpinEdit spnFiyat;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
