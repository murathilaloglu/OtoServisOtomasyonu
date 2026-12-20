using DevExpress.XtraEditors;
using OtoServis.Business.Exceptions;
using OtoServis.Business.Services;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar.Giris;

/// <summary>
/// Giriş ekranı: solda marka paneli, sağda kullanıcı adı ve şifre.
/// Başarılı girişte kullanıcı Oturum'a yazılır ve pencere OK ile kapanır.
/// </summary>
public class GirisForm : XtraForm
{
    private readonly TextEdit _txtKullanici = new();
    private readonly TextEdit _txtSifre = new();
    private readonly LabelControl _lblHata = new();
    private readonly SimpleButton _btnGiris = new() { Text = "Giriş Yap" };

    public GirisForm()
    {
        Text = Marka.PencereBasligi + " • Giriş";
        IconOptions.SvgImage = Marka.Logo;
        ClientSize = new Size(820, 480);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Appearance.BackColor = Color.White;
        Appearance.Options.UseBackColor = true;

        MarkaPaneli();
        GirisAlani();
        AcceptButton = _btnGiris;
        Shown += (_, _) => _txtKullanici.Focus();
    }

    private void MarkaPaneli()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Left, Width = 340,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        panel.Appearance.BackColor = Marka.Kirmizi;
        panel.Appearance.Options.UseBackColor = true;

        var logo = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(110, 110), Location = new Point(115, 96) };
        logo.ImageOptions.SvgImage = Marka.Logo;
        logo.ImageOptions.SvgImageSize = new Size(106, 106);

        LabelControl Yazi(string metin, int y, float boyut, bool kalin, Color renk)
        {
            var l = new LabelControl
            {
                Text = metin, AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(340, (int)(boyut * 2.2f)), Location = new Point(0, y)
            };
            l.Appearance.Font = new Font(kalin ? "Segoe UI Semibold" : "Segoe UI", boyut);
            l.Appearance.ForeColor = renk;
            l.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            return l;
        }

        panel.Controls.AddRange(new Control[]
        {
            logo,
            Yazi(Marka.Ad, 222, 28f, true, Color.White),
            Yazi("OTO SERVİS SİSTEMİ", 284, 9f, true, Color.FromArgb(255, 205, 210)),
            Yazi("İş emirleri, stok, raporlar ve yapay zekâ", 400, 9.5f, false, Color.FromArgb(255, 220, 222)),
            Yazi("destekli ön teşhis tek ekranda.", 422, 9.5f, false, Color.FromArgb(255, 220, 222))
        });
        Controls.Add(panel);
    }

    private void GirisAlani()
    {
        const int x = 400, genislik = 360;

        var baslik = new LabelControl { Text = "Hoş geldiniz", Location = new Point(x, 92) };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 22f);
        baslik.Appearance.ForeColor = KartRenkleri.Koyu;

        var alt = new LabelControl { Text = "Devam etmek için hesabınızla giriş yapın.", Location = new Point(x + 2, 140) };
        alt.Appearance.Font = new Font("Segoe UI", 10f);
        alt.Appearance.ForeColor = KartRenkleri.Soluk;

        LabelControl Etiket(string metin, int y)
        {
            var l = new LabelControl { Text = metin, Location = new Point(x, y) };
            l.Appearance.Font = new Font("Segoe UI Semibold", 9.5f);
            l.Appearance.ForeColor = KartRenkleri.Koyu;
            return l;
        }

        foreach (var (kutu, y, ipucu) in new[] { (_txtKullanici, 214, "Kullanıcı adı"), (_txtSifre, 284, "Şifre") })
        {
            kutu.Location = new Point(x, y);
            kutu.Properties.AutoHeight = false;
            kutu.Size = new Size(genislik, 36);
            kutu.Properties.Appearance.Font = new Font("Segoe UI", 11f);
            kutu.Properties.NullValuePrompt = ipucu;
        }
        _txtSifre.Properties.UseSystemPasswordChar = true;
        _txtSifre.EditValueChanged += (_, _) => _lblHata.Visible = false;
        _txtKullanici.EditValueChanged += (_, _) => _lblHata.Visible = false;

        _lblHata.Location = new Point(x, 330);
        _lblHata.Appearance.Font = new Font("Segoe UI", 9.5f);
        _lblHata.Appearance.ForeColor = Marka.Kirmizi;
        _lblHata.Visible = false;

        SayfaStili.AnaButon(_btnGiris, Simgeler.BeyazIleri);
        _btnGiris.SetBounds(x, 360, genislik, 42);
        _btnGiris.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        _btnGiris.Click += (_, _) => GirisYap();

        var telif = new LabelControl { Text = $"© {DateTime.Today.Year} {Marka.Ad}", Location = new Point(x, 448) };
        telif.Appearance.ForeColor = KartRenkleri.Soluk;

        Controls.AddRange(new Control[]
        {
            baslik, alt, Etiket("Kullanıcı adı", 192), _txtKullanici, Etiket("Şifre", 262), _txtSifre,
            _lblHata, _btnGiris, telif
        });
    }

    private void GirisYap()
    {
        try
        {
            UseWaitCursor = true;
            using var db = Db.Olustur();
            var kullanici = new KullaniciService(db).GirisYap(_txtKullanici.Text, _txtSifre.Text);

            Oturum.Baslat(kullanici);
            HataKaydi.Bilgi($"Giriş yapıldı: {kullanici.KullaniciAdi} ({kullanici.RolMetni})");
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            // Yanlış şifre gibi beklenen durumlar pencerede, kırmızı yazıyla gösterilir.
            // Önce şifre temizlenir (bu, hata yazısını gizleyen olayı tetikler), sonra mesaj gösterilir.
            _txtSifre.Text = "";
            _lblHata.Text = "⚠  " + ex.Message;
            _lblHata.Visible = true;
            _txtSifre.Focus();
        }
        catch (Exception ex)
        {
            Ui.Calistir(() => throw ex, this);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
