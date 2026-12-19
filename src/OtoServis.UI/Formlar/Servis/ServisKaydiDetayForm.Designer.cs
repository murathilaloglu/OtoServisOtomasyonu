namespace OtoServis.UI.Formlar.Servis;

partial class ServisKaydiDetayForm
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
        grpBilgi = new DevExpress.XtraEditors.GroupControl();
        lblDurum = new DevExpress.XtraEditors.LabelControl();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        grpIslemler = new DevExpress.XtraEditors.GroupControl();
        gridIslemler = new DevExpress.XtraGrid.GridControl();
        viewIslemler = new DevExpress.XtraGrid.Views.Grid.GridView();
        btnIslemEkle = new DevExpress.XtraEditors.SimpleButton();
        spnUcret = new DevExpress.XtraEditors.SpinEdit();
        txtIslem = new DevExpress.XtraEditors.TextEdit();
        grpParcalar = new DevExpress.XtraEditors.GroupControl();
        gridParcalar = new DevExpress.XtraGrid.GridControl();
        viewParcalar = new DevExpress.XtraGrid.Views.Grid.GridView();
        btnParcaEkle = new DevExpress.XtraEditors.SimpleButton();
        spnAdet = new DevExpress.XtraEditors.SpinEdit();
        lkpParca = new DevExpress.XtraEditors.LookUpEdit();
        grpAkis = new DevExpress.XtraEditors.GroupControl();
        btnIptalEt = new DevExpress.XtraEditors.SimpleButton();
        btnTeslimEt = new DevExpress.XtraEditors.SimpleButton();
        btnTamamla = new DevExpress.XtraEditors.SimpleButton();
        btnIslemeAl = new DevExpress.XtraEditors.SimpleButton();
        btnUstaAta = new DevExpress.XtraEditors.SimpleButton();
        lkpUsta = new DevExpress.XtraEditors.LookUpEdit();
        lblUsta = new DevExpress.XtraEditors.LabelControl();
        grpTutar = new DevExpress.XtraEditors.GroupControl();
        lblTutar = new DevExpress.XtraEditors.LabelControl();
        grpAi = new DevExpress.XtraEditors.GroupControl();
        memoAi = new DevExpress.XtraEditors.MemoEdit();
        btnAiTeshis = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)grpBilgi).BeginInit();
        grpBilgi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpIslemler).BeginInit();
        grpIslemler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridIslemler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewIslemler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnUcret.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtIslem.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpParcalar).BeginInit();
        grpParcalar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridParcalar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewParcalar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpParca.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpAkis).BeginInit();
        grpAkis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lkpUsta.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpTutar).BeginInit();
        grpTutar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpAi).BeginInit();
        grpAi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)memoAi.Properties).BeginInit();
        SuspendLayout();
        // 
        // grpBilgi
        // 
        grpBilgi.Controls.Add(lblDurum);
        grpBilgi.Controls.Add(lblBilgi);
        grpBilgi.Location = new System.Drawing.Point(12, 12);
        grpBilgi.Name = "grpBilgi";
        grpBilgi.Size = new System.Drawing.Size(976, 150);
        grpBilgi.TabIndex = 0;
        grpBilgi.Text = "Servis Bilgileri";
        // 
        // lblBilgi
        // 
        lblBilgi.AllowHtmlString = true;
        lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBilgi.Location = new System.Drawing.Point(14, 36);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new System.Drawing.Size(760, 104);
        lblBilgi.TabIndex = 0;
        // 
        // lblDurum
        // 
        lblDurum.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        lblDurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblDurum.Location = new System.Drawing.Point(780, 40);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new System.Drawing.Size(180, 36);
        lblDurum.TabIndex = 1;
        // 
        // grpIslemler
        // 
        grpIslemler.Controls.Add(gridIslemler);
        grpIslemler.Controls.Add(btnIslemEkle);
        grpIslemler.Controls.Add(spnUcret);
        grpIslemler.Controls.Add(txtIslem);
        grpIslemler.Location = new System.Drawing.Point(12, 170);
        grpIslemler.Name = "grpIslemler";
        grpIslemler.Size = new System.Drawing.Size(480, 300);
        grpIslemler.TabIndex = 1;
        grpIslemler.Text = "İşçilik";
        // 
        // txtIslem
        // 
        txtIslem.Location = new System.Drawing.Point(10, 34);
        txtIslem.Name = "txtIslem";
        txtIslem.Properties.MaxLength = 200;
        txtIslem.Properties.NullValuePrompt = "Örn: Ön balata değişimi";
        txtIslem.Size = new System.Drawing.Size(240, 24);
        txtIslem.TabIndex = 0;
        // 
        // spnUcret
        // 
        spnUcret.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spnUcret.Location = new System.Drawing.Point(256, 34);
        spnUcret.Name = "spnUcret";
        spnUcret.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnUcret.Properties.DisplayFormat.FormatString = "n2";
        spnUcret.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnUcret.Properties.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        spnUcret.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
        spnUcret.Size = new System.Drawing.Size(110, 24);
        spnUcret.TabIndex = 1;
        // 
        // btnIslemEkle
        // 
        btnIslemEkle.Location = new System.Drawing.Point(372, 33);
        btnIslemEkle.Name = "btnIslemEkle";
        btnIslemEkle.Size = new System.Drawing.Size(98, 26);
        btnIslemEkle.TabIndex = 2;
        btnIslemEkle.Text = "İşlem Ekle";
        btnIslemEkle.Click += btnIslemEkle_Click;
        // 
        // gridIslemler
        // 
        gridIslemler.Location = new System.Drawing.Point(10, 66);
        gridIslemler.MainView = viewIslemler;
        gridIslemler.Name = "gridIslemler";
        gridIslemler.Size = new System.Drawing.Size(460, 224);
        gridIslemler.TabIndex = 3;
        gridIslemler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewIslemler });
        // 
        // viewIslemler
        // 
        viewIslemler.GridControl = gridIslemler;
        viewIslemler.Name = "viewIslemler";
        viewIslemler.OptionsBehavior.Editable = false;
        viewIslemler.OptionsView.ShowGroupPanel = false;
        // 
        // grpParcalar
        // 
        grpParcalar.Controls.Add(gridParcalar);
        grpParcalar.Controls.Add(btnParcaEkle);
        grpParcalar.Controls.Add(spnAdet);
        grpParcalar.Controls.Add(lkpParca);
        grpParcalar.Location = new System.Drawing.Point(508, 170);
        grpParcalar.Name = "grpParcalar";
        grpParcalar.Size = new System.Drawing.Size(480, 300);
        grpParcalar.TabIndex = 2;
        grpParcalar.Text = "Kullanılan Parçalar";
        // 
        // lkpParca
        // 
        lkpParca.Location = new System.Drawing.Point(10, 34);
        lkpParca.Name = "lkpParca";
        lkpParca.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        lkpParca.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ParcaKodu", "Kod"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Parça"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Stok", "Stok"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Fiyat", "Fiyat", 70, DevExpress.Utils.FormatType.Numeric, "c2", true, DevExpress.Utils.HorzAlignment.Far)});
        lkpParca.Properties.DisplayMember = "Ad";
        lkpParca.Properties.ValueMember = "Id";
        lkpParca.Properties.NullText = "Parça seçin...";
        lkpParca.Properties.PopupWidth = 420;
        lkpParca.Size = new System.Drawing.Size(240, 24);
        lkpParca.TabIndex = 0;
        // 
        // spnAdet
        // 
        spnAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spnAdet.Location = new System.Drawing.Point(256, 34);
        spnAdet.Name = "spnAdet";
        spnAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        spnAdet.Properties.IsFloatValue = false;
        spnAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spnAdet.Properties.MaxValue = new decimal(new int[] { 1000, 0, 0, 0 });
        spnAdet.Size = new System.Drawing.Size(70, 24);
        spnAdet.TabIndex = 1;
        // 
        // btnParcaEkle
        // 
        btnParcaEkle.Location = new System.Drawing.Point(332, 33);
        btnParcaEkle.Name = "btnParcaEkle";
        btnParcaEkle.Size = new System.Drawing.Size(138, 26);
        btnParcaEkle.TabIndex = 2;
        btnParcaEkle.Text = "Parça Ekle";
        btnParcaEkle.Click += btnParcaEkle_Click;
        // 
        // gridParcalar
        // 
        gridParcalar.Location = new System.Drawing.Point(10, 66);
        gridParcalar.MainView = viewParcalar;
        gridParcalar.Name = "gridParcalar";
        gridParcalar.Size = new System.Drawing.Size(460, 224);
        gridParcalar.TabIndex = 3;
        gridParcalar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewParcalar });
        // 
        // viewParcalar
        // 
        viewParcalar.GridControl = gridParcalar;
        viewParcalar.Name = "viewParcalar";
        viewParcalar.OptionsBehavior.Editable = false;
        viewParcalar.OptionsView.ShowGroupPanel = false;
        // 
        // grpAkis
        // 
        grpAkis.Controls.Add(btnIptalEt);
        grpAkis.Controls.Add(btnTeslimEt);
        grpAkis.Controls.Add(btnTamamla);
        grpAkis.Controls.Add(btnIslemeAl);
        grpAkis.Controls.Add(btnUstaAta);
        grpAkis.Controls.Add(lkpUsta);
        grpAkis.Controls.Add(lblUsta);
        grpAkis.Location = new System.Drawing.Point(12, 478);
        grpAkis.Name = "grpAkis";
        grpAkis.Size = new System.Drawing.Size(480, 120);
        grpAkis.TabIndex = 3;
        grpAkis.Text = "İş Akışı";
        // 
        // lblUsta
        // 
        lblUsta.Location = new System.Drawing.Point(12, 39);
        lblUsta.Name = "lblUsta";
        lblUsta.Text = "Usta";
        // 
        // lkpUsta
        // 
        lkpUsta.Location = new System.Drawing.Point(56, 36);
        lkpUsta.Name = "lkpUsta";
        lkpUsta.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
        lkpUsta.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Usta"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UzmanlikAlani", "Uzmanlık")});
        lkpUsta.Properties.DisplayMember = "AdSoyad";
        lkpUsta.Properties.ValueMember = "Id";
        lkpUsta.Properties.NullText = "Usta seçin...";
        lkpUsta.Size = new System.Drawing.Size(290, 24);
        lkpUsta.TabIndex = 0;
        // 
        // btnUstaAta
        // 
        btnUstaAta.Location = new System.Drawing.Point(352, 35);
        btnUstaAta.Name = "btnUstaAta";
        btnUstaAta.Size = new System.Drawing.Size(118, 26);
        btnUstaAta.TabIndex = 1;
        btnUstaAta.Text = "Ustayı Ata";
        btnUstaAta.Click += btnUstaAta_Click;
        // 
        // btnIslemeAl
        // 
        btnIslemeAl.Location = new System.Drawing.Point(10, 76);
        btnIslemeAl.Name = "btnIslemeAl";
        btnIslemeAl.Size = new System.Drawing.Size(110, 30);
        btnIslemeAl.TabIndex = 2;
        btnIslemeAl.Text = "İşleme Al";
        btnIslemeAl.Click += btnIslemeAl_Click;
        // 
        // btnTamamla
        // 
        btnTamamla.Location = new System.Drawing.Point(126, 76);
        btnTamamla.Name = "btnTamamla";
        btnTamamla.Size = new System.Drawing.Size(110, 30);
        btnTamamla.TabIndex = 3;
        btnTamamla.Text = "Tamamla";
        btnTamamla.Click += btnTamamla_Click;
        // 
        // btnTeslimEt
        // 
        btnTeslimEt.Location = new System.Drawing.Point(242, 76);
        btnTeslimEt.Name = "btnTeslimEt";
        btnTeslimEt.Size = new System.Drawing.Size(110, 30);
        btnTeslimEt.TabIndex = 4;
        btnTeslimEt.Text = "Teslim Et";
        btnTeslimEt.Click += btnTeslimEt_Click;
        // 
        // btnIptalEt
        // 
        btnIptalEt.Location = new System.Drawing.Point(358, 76);
        btnIptalEt.Name = "btnIptalEt";
        btnIptalEt.Size = new System.Drawing.Size(110, 30);
        btnIptalEt.TabIndex = 5;
        btnIptalEt.Text = "İptal Et";
        btnIptalEt.Click += btnIptalEt_Click;
        // 
        // grpTutar
        // 
        grpTutar.Controls.Add(lblTutar);
        grpTutar.Location = new System.Drawing.Point(508, 478);
        grpTutar.Name = "grpTutar";
        grpTutar.Size = new System.Drawing.Size(480, 120);
        grpTutar.TabIndex = 4;
        grpTutar.Text = "Tutar";
        // 
        // lblTutar
        // 
        lblTutar.AllowHtmlString = true;
        lblTutar.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
        lblTutar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblTutar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblTutar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblTutar.Location = new System.Drawing.Point(14, 32);
        lblTutar.Name = "lblTutar";
        lblTutar.Size = new System.Drawing.Size(452, 80);
        lblTutar.TabIndex = 0;
        // 
        // grpAi
        // 
        grpAi.Controls.Add(memoAi);
        grpAi.Controls.Add(btnAiTeshis);
        grpAi.Location = new System.Drawing.Point(12, 606);
        grpAi.Name = "grpAi";
        grpAi.Size = new System.Drawing.Size(976, 180);
        grpAi.TabIndex = 5;
        grpAi.Text = "Yapay Zekâ Ön Teşhis (Google Gemini)";
        // 
        // btnAiTeshis
        // 
        btnAiTeshis.Location = new System.Drawing.Point(10, 34);
        btnAiTeshis.Name = "btnAiTeshis";
        btnAiTeshis.Size = new System.Drawing.Size(200, 30);
        btnAiTeshis.TabIndex = 0;
        btnAiTeshis.Text = "Şikâyete Göre Ön Teşhis Al";
        btnAiTeshis.Click += btnAiTeshis_Click;
        // 
        // memoAi
        // 
        memoAi.Location = new System.Drawing.Point(220, 34);
        memoAi.Name = "memoAi";
        memoAi.Properties.ReadOnly = true;
        memoAi.Properties.NullValuePrompt = "Ön teşhis henüz alınmadı.";
        memoAi.Size = new System.Drawing.Size(746, 136);
        memoAi.TabIndex = 1;
        // 
        // ServisKaydiDetayForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1000, 798);
        Controls.Add(grpAi);
        Controls.Add(grpTutar);
        Controls.Add(grpAkis);
        Controls.Add(grpParcalar);
        Controls.Add(grpIslemler);
        Controls.Add(grpBilgi);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ServisKaydiDetayForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Servis Kaydı";
        ((System.ComponentModel.ISupportInitialize)grpBilgi).EndInit();
        grpBilgi.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpIslemler).EndInit();
        grpIslemler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridIslemler).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewIslemler).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnUcret.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtIslem.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpParcalar).EndInit();
        grpParcalar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridParcalar).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewParcalar).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpParca.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpAkis).EndInit();
        grpAkis.ResumeLayout(false);
        grpAkis.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)lkpUsta.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpTutar).EndInit();
        grpTutar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpAi).EndInit();
        grpAi.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)memoAi.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.GroupControl grpBilgi;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.LabelControl lblDurum;
    private DevExpress.XtraEditors.GroupControl grpIslemler;
    private DevExpress.XtraGrid.GridControl gridIslemler;
    private DevExpress.XtraGrid.Views.Grid.GridView viewIslemler;
    private DevExpress.XtraEditors.SimpleButton btnIslemEkle;
    private DevExpress.XtraEditors.SpinEdit spnUcret;
    private DevExpress.XtraEditors.TextEdit txtIslem;
    private DevExpress.XtraEditors.GroupControl grpParcalar;
    private DevExpress.XtraGrid.GridControl gridParcalar;
    private DevExpress.XtraGrid.Views.Grid.GridView viewParcalar;
    private DevExpress.XtraEditors.SimpleButton btnParcaEkle;
    private DevExpress.XtraEditors.SpinEdit spnAdet;
    private DevExpress.XtraEditors.LookUpEdit lkpParca;
    private DevExpress.XtraEditors.GroupControl grpAkis;
    private DevExpress.XtraEditors.SimpleButton btnIptalEt;
    private DevExpress.XtraEditors.SimpleButton btnTeslimEt;
    private DevExpress.XtraEditors.SimpleButton btnTamamla;
    private DevExpress.XtraEditors.SimpleButton btnIslemeAl;
    private DevExpress.XtraEditors.SimpleButton btnUstaAta;
    private DevExpress.XtraEditors.LookUpEdit lkpUsta;
    private DevExpress.XtraEditors.LabelControl lblUsta;
    private DevExpress.XtraEditors.GroupControl grpTutar;
    private DevExpress.XtraEditors.LabelControl lblTutar;
    private DevExpress.XtraEditors.GroupControl grpAi;
    private DevExpress.XtraEditors.MemoEdit memoAi;
    private DevExpress.XtraEditors.SimpleButton btnAiTeshis;
}
