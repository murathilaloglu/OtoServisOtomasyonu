namespace OtoServis.UI.Formlar.Musteriler;

partial class MusteriDuzenleForm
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
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        lblEposta = new DevExpress.XtraEditors.LabelControl();
        txtEposta = new DevExpress.XtraEditors.TextEdit();
        lblAdres = new DevExpress.XtraEditors.LabelControl();
        memoAdres = new DevExpress.XtraEditors.MemoEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoAdres.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblAd
        // 
        lblAd.Location = new System.Drawing.Point(20, 23);
        lblAd.Name = "lblAd";
        lblAd.Text = "Ad *";
        // 
        // txtAd
        // 
        txtAd.Location = new System.Drawing.Point(110, 20);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 50;
        txtAd.Size = new System.Drawing.Size(280, 24);
        txtAd.TabIndex = 0;
        // 
        // lblSoyad
        // 
        lblSoyad.Location = new System.Drawing.Point(20, 59);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Text = "Soyad *";
        // 
        // txtSoyad
        // 
        txtSoyad.Location = new System.Drawing.Point(110, 56);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Properties.MaxLength = 50;
        txtSoyad.Size = new System.Drawing.Size(280, 24);
        txtSoyad.TabIndex = 1;
        // 
        // lblTelefon
        // 
        lblTelefon.Location = new System.Drawing.Point(20, 95);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Text = "Telefon *";
        // 
        // txtTelefon
        // 
        txtTelefon.Location = new System.Drawing.Point(110, 92);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Properties.NullValuePrompt = "05321234567";
        txtTelefon.Size = new System.Drawing.Size(280, 24);
        txtTelefon.TabIndex = 2;
        // 
        // lblEposta
        // 
        lblEposta.Location = new System.Drawing.Point(20, 131);
        lblEposta.Name = "lblEposta";
        lblEposta.Text = "E-posta";
        // 
        // txtEposta
        // 
        txtEposta.Location = new System.Drawing.Point(110, 128);
        txtEposta.Name = "txtEposta";
        txtEposta.Properties.MaxLength = 100;
        txtEposta.Size = new System.Drawing.Size(280, 24);
        txtEposta.TabIndex = 3;
        // 
        // lblAdres
        // 
        lblAdres.Location = new System.Drawing.Point(20, 167);
        lblAdres.Name = "lblAdres";
        lblAdres.Text = "Adres";
        // 
        // memoAdres
        // 
        memoAdres.Location = new System.Drawing.Point(110, 164);
        memoAdres.Name = "memoAdres";
        memoAdres.Properties.MaxLength = 250;
        memoAdres.Size = new System.Drawing.Size(280, 70);
        memoAdres.TabIndex = 4;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new System.Drawing.Point(184, 252);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(100, 30);
        btnKaydet.TabIndex = 5;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnIptal.Location = new System.Drawing.Point(290, 252);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new System.Drawing.Size(100, 30);
        btnIptal.TabIndex = 6;
        btnIptal.Text = "İptal";
        // 
        // MusteriDuzenleForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new System.Drawing.Size(412, 300);
        Controls.Add(btnIptal);
        Controls.Add(btnKaydet);
        Controls.Add(memoAdres);
        Controls.Add(lblAdres);
        Controls.Add(txtEposta);
        Controls.Add(lblEposta);
        Controls.Add(txtTelefon);
        Controls.Add(lblTelefon);
        Controls.Add(txtSoyad);
        Controls.Add(lblSoyad);
        Controls.Add(txtAd);
        Controls.Add(lblAd);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MusteriDuzenleForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Müşteri";
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoAdres.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.LabelControl lblEposta;
    private DevExpress.XtraEditors.TextEdit txtEposta;
    private DevExpress.XtraEditors.LabelControl lblAdres;
    private DevExpress.XtraEditors.MemoEdit memoAdres;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
}
