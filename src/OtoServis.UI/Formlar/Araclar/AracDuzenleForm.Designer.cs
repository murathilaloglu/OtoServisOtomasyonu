namespace OtoServis.UI.Formlar.Araclar;

partial class AracDuzenleForm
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
        lblPlaka = new DevExpress.XtraEditors.LabelControl();
        txtPlaka = new DevExpress.XtraEditors.TextEdit();
        lblMusteri = new DevExpress.XtraEditors.LabelControl();
        lkpMusteri = new DevExpress.XtraEditors.LookUpEdit();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        txtMarka = new DevExpress.XtraEditors.TextEdit();
        lblModel = new DevExpress.XtraEditors.LabelControl();
        txtModel = new DevExpress.XtraEditors.TextEdit();
        lblYil = new DevExpress.XtraEditors.LabelControl();
        spnYil = new DevExpress.XtraEditors.SpinEdit();
        lblSasiNo = new DevExpress.XtraEditors.LabelControl();
        txtSasiNo = new DevExpress.XtraEditors.TextEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtPlaka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtModel.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnYil.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSasiNo.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblPlaka
        // 
        lblPlaka.Location = new System.Drawing.Point(20, 23);
        lblPlaka.Name = "lblPlaka";
        lblPlaka.Text = "Plaka *";
        // 
        // txtPlaka
        // 
        txtPlaka.Location = new System.Drawing.Point(120, 20);
        txtPlaka.Name = "txtPlaka";
        txtPlaka.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        txtPlaka.Properties.MaxLength = 15;
        txtPlaka.Properties.NullValuePrompt = "23 ABC 123";
        txtPlaka.Size = new System.Drawing.Size(290, 24);
        txtPlaka.TabIndex = 0;
        // 
        // lblMusteri
        // 
        lblMusteri.Location = new System.Drawing.Point(20, 59);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Text = "Araç Sahibi *";
        // 
        // lkpMusteri
        // 
        lkpMusteri.Location = new System.Drawing.Point(120, 56);
        lkpMusteri.Name = "lkpMusteri";
        lkpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        lkpMusteri.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Müşteri"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Telefon", "Telefon")});
        lkpMusteri.Properties.DisplayMember = "AdSoyad";
        lkpMusteri.Properties.ValueMember = "Id";
        lkpMusteri.Properties.NullText = "Müşteri seçin...";
        lkpMusteri.Size = new System.Drawing.Size(290, 24);
        lkpMusteri.TabIndex = 1;
        // 
        // lblMarka
        // 
        lblMarka.Location = new System.Drawing.Point(20, 95);
        lblMarka.Name = "lblMarka";
        lblMarka.Text = "Marka *";
        // 
        // txtMarka
        // 
        txtMarka.Location = new System.Drawing.Point(120, 92);
        txtMarka.Name = "txtMarka";
        txtMarka.Properties.MaxLength = 50;
        txtMarka.Size = new System.Drawing.Size(290, 24);
        txtMarka.TabIndex = 2;
        // 
        // lblModel
        // 
        lblModel.Location = new System.Drawing.Point(20, 131);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model *";
        // 
        // txtModel
        // 
        txtModel.Location = new System.Drawing.Point(120, 128);
        txtModel.Name = "txtModel";
        txtModel.Properties.MaxLength = 50;
        txtModel.Size = new System.Drawing.Size(290, 24);
        txtModel.TabIndex = 3;
        // 
        // lblYil
        // 
        lblYil.Location = new System.Drawing.Point(20, 167);
        lblYil.Name = "lblYil";
        lblYil.Text = "Model Yılı *";
        // 
        // spnYil
        // 
        spnYil.EditValue = new decimal(new int[] { 2020, 0, 0, 0 });
        spnYil.Location = new System.Drawing.Point(120, 164);
        spnYil.Name = "spnYil";
        spnYil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnYil.Properties.IsFloatValue = false;
        spnYil.Properties.MinValue = new decimal(new int[] { 1950, 0, 0, 0 });
        spnYil.Properties.MaxValue = new decimal(new int[] { 2100, 0, 0, 0 });
        spnYil.Size = new System.Drawing.Size(120, 24);
        spnYil.TabIndex = 4;
        // 
        // lblSasiNo
        // 
        lblSasiNo.Location = new System.Drawing.Point(20, 203);
        lblSasiNo.Name = "lblSasiNo";
        lblSasiNo.Text = "Şasi No";
        // 
        // txtSasiNo
        // 
        txtSasiNo.Location = new System.Drawing.Point(120, 200);
        txtSasiNo.Name = "txtSasiNo";
        txtSasiNo.Properties.MaxLength = 17;
        txtSasiNo.Size = new System.Drawing.Size(290, 24);
        txtSasiNo.TabIndex = 5;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new System.Drawing.Point(204, 244);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(100, 30);
        btnKaydet.TabIndex = 6;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnIptal.Location = new System.Drawing.Point(310, 244);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new System.Drawing.Size(100, 30);
        btnIptal.TabIndex = 7;
        btnIptal.Text = "İptal";
        // 
        // AracDuzenleForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new System.Drawing.Size(432, 292);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(txtSasiNo);
        Controls.Add(lblSasiNo);
        Controls.Add(spnYil);
        Controls.Add(lblYil);
        Controls.Add(txtModel);
        Controls.Add(lblModel);
        Controls.Add(txtMarka);
        Controls.Add(lblMarka);
        Controls.Add(lkpMusteri);
        Controls.Add(lblMusteri);
        Controls.Add(txtPlaka);
        Controls.Add(lblPlaka);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AracDuzenleForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Araç";
        ((System.ComponentModel.ISupportInitialize)txtPlaka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtModel.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnYil.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSasiNo.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblPlaka;
    private DevExpress.XtraEditors.TextEdit txtPlaka;
    private DevExpress.XtraEditors.LabelControl lblMusteri;
    private DevExpress.XtraEditors.LookUpEdit lkpMusteri;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.TextEdit txtMarka;
    private DevExpress.XtraEditors.LabelControl lblModel;
    private DevExpress.XtraEditors.TextEdit txtModel;
    private DevExpress.XtraEditors.LabelControl lblYil;
    private DevExpress.XtraEditors.SpinEdit spnYil;
    private DevExpress.XtraEditors.LabelControl lblSasiNo;
    private DevExpress.XtraEditors.TextEdit txtSasiNo;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
