namespace OtoServis.UI.Formlar.Servis;

partial class ServisKaydiYeniForm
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
        lblArac = new DevExpress.XtraEditors.LabelControl();
        lkpArac = new DevExpress.XtraEditors.LookUpEdit();
        lblDanisman = new DevExpress.XtraEditors.LabelControl();
        lkpDanisman = new DevExpress.XtraEditors.LookUpEdit();
        lblKilometre = new DevExpress.XtraEditors.LabelControl();
        spnKilometre = new DevExpress.XtraEditors.SpinEdit();
        lblSikayet = new DevExpress.XtraEditors.LabelControl();
        memoSikayet = new DevExpress.XtraEditors.MemoEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)lkpArac.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpDanisman.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnKilometre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoSikayet.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblArac
        // 
        lblArac.Location = new System.Drawing.Point(20, 23);
        lblArac.Name = "lblArac";
        lblArac.Text = "Araç *";
        // 
        // lkpArac
        // 
        lkpArac.Location = new System.Drawing.Point(130, 20);
        lkpArac.Name = "lkpArac";
        lkpArac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        lkpArac.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Plaka", "Plaka"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Arac", "Araç"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Sahibi", "Sahibi")});
        lkpArac.Properties.DisplayMember = "Plaka";
        lkpArac.Properties.ValueMember = "Id";
        lkpArac.Properties.NullText = "Plaka seçin...";
        lkpArac.Size = new System.Drawing.Size(330, 24);
        lkpArac.TabIndex = 0;
        // 
        // lblDanisman
        // 
        lblDanisman.Location = new System.Drawing.Point(20, 59);
        lblDanisman.Name = "lblDanisman";
        lblDanisman.Text = "Danışman *";
        // 
        // lkpDanisman
        // 
        lkpDanisman.Location = new System.Drawing.Point(130, 56);
        lkpDanisman.Name = "lkpDanisman";
        lkpDanisman.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        lkpDanisman.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Danışman")});
        lkpDanisman.Properties.DisplayMember = "AdSoyad";
        lkpDanisman.Properties.ValueMember = "Id";
        lkpDanisman.Properties.NullText = "Danışman seçin...";
        lkpDanisman.Size = new System.Drawing.Size(330, 24);
        lkpDanisman.TabIndex = 1;
        // 
        // lblKilometre
        // 
        lblKilometre.Location = new System.Drawing.Point(20, 95);
        lblKilometre.Name = "lblKilometre";
        lblKilometre.Text = "Kilometre";
        // 
        // spnKilometre
        // 
        spnKilometre.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnKilometre.Location = new System.Drawing.Point(130, 92);
        spnKilometre.Name = "spnKilometre";
        spnKilometre.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnKilometre.Properties.DisplayFormat.FormatString = "n0";
        spnKilometre.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnKilometre.Properties.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        spnKilometre.Properties.IsFloatValue = false;
        spnKilometre.Properties.MaxValue = new decimal(new int[] { 2000000, 0, 0, 0 });
        spnKilometre.Size = new System.Drawing.Size(150, 24);
        spnKilometre.TabIndex = 2;
        // 
        // lblSikayet
        // 
        lblSikayet.Location = new System.Drawing.Point(20, 131);
        lblSikayet.Name = "lblSikayet";
        lblSikayet.Text = "Müşteri Şikâyeti *";
        // 
        // memoSikayet
        // 
        memoSikayet.Location = new System.Drawing.Point(130, 128);
        memoSikayet.Name = "memoSikayet";
        memoSikayet.Properties.MaxLength = 1000;
        memoSikayet.Properties.NullValuePrompt = "Örn: Frene basınca sesli titreme var, araç sağa çekiyor.";
        memoSikayet.Size = new System.Drawing.Size(330, 110);
        memoSikayet.TabIndex = 3;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new System.Drawing.Point(244, 256);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(105, 30);
        btnKaydet.TabIndex = 4;
        btnKaydet.Text = "Kaydı Aç";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnIptal.Location = new System.Drawing.Point(355, 256);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new System.Drawing.Size(105, 30);
        btnIptal.TabIndex = 5;
        btnIptal.Text = "İptal";
        // 
        // ServisKaydiYeniForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new System.Drawing.Size(482, 304);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(memoSikayet);
        Controls.Add(lblSikayet);
        Controls.Add(spnKilometre);
        Controls.Add(lblKilometre);
        Controls.Add(lkpDanisman);
        Controls.Add(lblDanisman);
        Controls.Add(lkpArac);
        Controls.Add(lblArac);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ServisKaydiYeniForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Yeni Servis Kaydı";
        ((System.ComponentModel.ISupportInitialize)lkpArac.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpDanisman.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnKilometre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoSikayet.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblArac;
    private DevExpress.XtraEditors.LookUpEdit lkpArac;
    private DevExpress.XtraEditors.LabelControl lblDanisman;
    private DevExpress.XtraEditors.LookUpEdit lkpDanisman;
    private DevExpress.XtraEditors.LabelControl lblKilometre;
    private DevExpress.XtraEditors.SpinEdit spnKilometre;
    private DevExpress.XtraEditors.LabelControl lblSikayet;
    private DevExpress.XtraEditors.MemoEdit memoSikayet;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
