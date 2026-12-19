namespace OtoServis.UI.Formlar.Personeller;

partial class PersonelDuzenleForm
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
        rdgTur = new DevExpress.XtraEditors.RadioGroup();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        lblUzmanlik = new DevExpress.XtraEditors.LabelControl();
        txtUzmanlik = new DevExpress.XtraEditors.TextEdit();
        lblIseBaslama = new DevExpress.XtraEditors.LabelControl();
        dtIseBaslama = new DevExpress.XtraEditors.DateEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)rdgTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtUzmanlik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtIseBaslama.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtIseBaslama.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblTur
        // 
        lblTur.Location = new System.Drawing.Point(20, 27);
        lblTur.Name = "lblTur";
        lblTur.Text = "Personel Türü";
        // 
        // rdgTur
        // 
        rdgTur.Location = new System.Drawing.Point(130, 18);
        rdgTur.Name = "rdgTur";
        rdgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Usta"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Servis Danışmanı")});
        rdgTur.Size = new System.Drawing.Size(260, 32);
        rdgTur.TabIndex = 0;
        rdgTur.SelectedIndexChanged += rdgTur_SelectedIndexChanged;
        // 
        // lblAd
        // 
        lblAd.Location = new System.Drawing.Point(20, 67);
        lblAd.Name = "lblAd";
        lblAd.Text = "Ad *";
        // 
        // txtAd
        // 
        txtAd.Location = new System.Drawing.Point(130, 64);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 50;
        txtAd.Size = new System.Drawing.Size(260, 24);
        txtAd.TabIndex = 1;
        // 
        // lblSoyad
        // 
        lblSoyad.Location = new System.Drawing.Point(20, 103);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Text = "Soyad *";
        // 
        // txtSoyad
        // 
        txtSoyad.Location = new System.Drawing.Point(130, 100);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Properties.MaxLength = 50;
        txtSoyad.Size = new System.Drawing.Size(260, 24);
        txtSoyad.TabIndex = 2;
        // 
        // lblTelefon
        // 
        lblTelefon.Location = new System.Drawing.Point(20, 139);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Text = "Telefon *";
        // 
        // txtTelefon
        // 
        txtTelefon.Location = new System.Drawing.Point(130, 136);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Properties.NullValuePrompt = "05321234567";
        txtTelefon.Size = new System.Drawing.Size(260, 24);
        txtTelefon.TabIndex = 3;
        // 
        // lblUzmanlik
        // 
        lblUzmanlik.Location = new System.Drawing.Point(20, 175);
        lblUzmanlik.Name = "lblUzmanlik";
        lblUzmanlik.Text = "Uzmanlık Alanı *";
        // 
        // txtUzmanlik
        // 
        txtUzmanlik.Location = new System.Drawing.Point(130, 172);
        txtUzmanlik.Name = "txtUzmanlik";
        txtUzmanlik.Properties.MaxLength = 50;
        txtUzmanlik.Properties.NullValuePrompt = "Motor, Fren, Elektrik...";
        txtUzmanlik.Size = new System.Drawing.Size(260, 24);
        txtUzmanlik.TabIndex = 4;
        // 
        // lblIseBaslama
        // 
        lblIseBaslama.Location = new System.Drawing.Point(20, 211);
        lblIseBaslama.Name = "lblIseBaslama";
        lblIseBaslama.Text = "İşe Başlama";
        // 
        // dtIseBaslama
        // 
        dtIseBaslama.EditValue = null;
        dtIseBaslama.Location = new System.Drawing.Point(130, 208);
        dtIseBaslama.Name = "dtIseBaslama";
        dtIseBaslama.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        dtIseBaslama.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        dtIseBaslama.Size = new System.Drawing.Size(150, 24);
        dtIseBaslama.TabIndex = 5;
        // 
        // chkAktif
        // 
        chkAktif.Location = new System.Drawing.Point(128, 244);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif çalışıyor";
        chkAktif.Size = new System.Drawing.Size(160, 22);
        chkAktif.TabIndex = 6;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new System.Drawing.Point(184, 284);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(100, 30);
        btnKaydet.TabIndex = 7;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnIptal.Location = new System.Drawing.Point(290, 284);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new System.Drawing.Size(100, 30);
        btnIptal.TabIndex = 8;
        btnIptal.Text = "İptal";
        // 
        // PersonelDuzenleForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new System.Drawing.Size(412, 332);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(chkAktif);
        Controls.Add(dtIseBaslama);
        Controls.Add(lblIseBaslama);
        Controls.Add(txtUzmanlik);
        Controls.Add(lblUzmanlik);
        Controls.Add(txtTelefon);
        Controls.Add(lblTelefon);
        Controls.Add(txtSoyad);
        Controls.Add(lblSoyad);
        Controls.Add(txtAd);
        Controls.Add(lblAd);
        Controls.Add(rdgTur);
        Controls.Add(lblTur);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PersonelDuzenleForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Personel";
        ((System.ComponentModel.ISupportInitialize)rdgTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtUzmanlik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtIseBaslama.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtIseBaslama.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblTur;
    private DevExpress.XtraEditors.RadioGroup rdgTur;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.LabelControl lblUzmanlik;
    private DevExpress.XtraEditors.TextEdit txtUzmanlik;
    private DevExpress.XtraEditors.LabelControl lblIseBaslama;
    private DevExpress.XtraEditors.DateEdit dtIseBaslama;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
