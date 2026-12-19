using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Personeller;

namespace OtoServis.Business.Services;

/// <summary>
/// Uygulamanın merkezi iş akışı: servis kaydı açma, usta atama,
/// işçilik/parça ekleme, durum değiştirme.
/// </summary>
public class ServisKaydiService : ServisBase<ServisKaydi>
{
    private readonly IServisKaydiRepository _servisRepository;
    private readonly IRepository<Arac> _aracRepository;
    private readonly IRepository<ServisDanismani> _danismanRepository;
    private readonly IRepository<Usta> _ustaRepository;
    private readonly IRepository<Parca> _parcaRepository;
    private readonly IRepository<ServisIslem> _islemRepository;
    private readonly IRepository<ServisParca> _servisParcaRepository;

    public ServisKaydiService(OtoServisDbContext context) : this(new ServisKaydiRepository(context), context) { }

    private ServisKaydiService(ServisKaydiRepository servisRepository, OtoServisDbContext context)
        : base(servisRepository)
    {
        _servisRepository = servisRepository;
        _aracRepository = new Repository<Arac>(context);
        _danismanRepository = new Repository<ServisDanismani>(context);
        _ustaRepository = new Repository<Usta>(context);
        _parcaRepository = new Repository<Parca>(context);
        _islemRepository = new Repository<ServisIslem>(context);
        _servisParcaRepository = new Repository<ServisParca>(context);
    }

    protected override string KayitAdi => "Servis kaydı";

    protected override void Dogrula(ServisKaydi s, List<string> hatalar)
    {
        if (!_aracRepository.VarMi(a => a.Id == s.AracId))
            hatalar.Add("Servise gelen aracı seçin.");

        if (!_danismanRepository.VarMi(d => d.Id == s.DanismanId))
            hatalar.Add("Kaydı açan servis danışmanını seçin.");

        if (s.UstaId.HasValue && !_ustaRepository.VarMi(u => u.Id == s.UstaId.Value))
            hatalar.Add("Seçilen usta bulunamadı.");

        if (string.IsNullOrWhiteSpace(s.SikayetMetni) || s.SikayetMetni.Trim().Length < 10)
            hatalar.Add("Müşteri şikâyetini en az 10 karakterle açıklayın.");

        if (s.Kilometre < 0)
            hatalar.Add("Kilometre negatif olamaz.");

        if (s.TeslimTarihi.HasValue && s.TeslimTarihi < s.GirisTarihi)
            hatalar.Add("Teslim tarihi giriş tarihinden önce olamaz.");
    }

    protected override void SilmedenOnceKontrol(ServisKaydi s)
    {
        if (s.Durum is ServisDurumu.Tamamlandi or ServisDurumu.TeslimEdildi)
            throw new IsKuraliException("Tamamlanmış veya teslim edilmiş servis kaydı silinemez; iptal edebilirsiniz.");
    }

    public override void Ekle(ServisKaydi s)
    {
        // Yeni kayıt her zaman "Beklemede" başlar; dışarıdan farklı bir durumla açılamaz.
        s.Durum = ServisDurumu.Beklemede;
        s.TeslimTarihi = null;
        base.Ekle(s);
    }

    // ---------------- Sorgular ----------------

    public ServisKaydi GetirDetayli(int id) =>
        _servisRepository.GetirDetayli(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public List<ServisKaydi> DurumaGoreGetir(ServisDurumu durum) => _servisRepository.DurumaGoreGetir(durum);

    public List<ServisKaydi> AracGecmisi(int aracId) => _servisRepository.AracaGoreGetir(aracId);

    // ---------------- İş akışı ----------------

    public void UstaAta(int servisId, int ustaId)
    {
        var servis = DegistirilebilirKaydiGetir(servisId);

        var usta = _ustaRepository.GetirById(ustaId) ?? throw new KayitBulunamadiException("Usta", ustaId);
        if (!usta.AktifMi)
            throw new IsKuraliException($"{usta.AdSoyad} pasif durumda; servise atanamaz.");

        servis.UstaId = ustaId;
        if (servis.Durum == ServisDurumu.Beklemede)
            servis.Durum = ServisDurumu.Islemde;

        GuvenliKaydet();
    }

    public void IslemEkle(int servisId, string aciklama, decimal ucret)
    {
        var hatalar = new List<string>();
        Zorunlu(aciklama, "İşlem açıklaması", hatalar);
        if (ucret < 0) hatalar.Add("İşçilik ücreti negatif olamaz.");
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);

        DegistirilebilirKaydiGetir(servisId);

        _islemRepository.Ekle(new ServisIslem
        {
            ServisKaydiId = servisId,
            Aciklama = aciklama.Trim(),
            Ucret = ucret
        });
        GuvenliKaydet();
    }

    /// <summary>
    /// Servise parça ekler ve stoktan düşer. İki değişiklik tek Kaydet() ile
    /// birlikte yazılır: ya ikisi de olur ya hiçbiri.
    /// </summary>
    public void ParcaEkle(int servisId, int parcaId, int adet)
    {
        if (adet <= 0)
            throw new DogrulamaException(new[] { "Adet en az 1 olmalıdır." });

        DegistirilebilirKaydiGetir(servisId);

        var parca = _parcaRepository.GetirById(parcaId) ?? throw new KayitBulunamadiException("Parça", parcaId);
        if (parca.StokMiktari < adet)
            throw new IsKuraliException($"Yetersiz stok: {parca.Ad} için stokta {parca.StokMiktari} adet var.");

        var mevcut = _servisParcaRepository
            .Bul(sp => sp.ServisKaydiId == servisId && sp.ParcaId == parcaId)
            .FirstOrDefault();

        if (mevcut is not null)
        {
            mevcut.Adet += adet;   // Aynı parça tekrar eklenirse yeni satır değil, adet artar
        }
        else
        {
            _servisParcaRepository.Ekle(new ServisParca
            {
                ServisKaydiId = servisId,
                ParcaId = parcaId,
                Adet = adet,
                BirimFiyat = parca.BirimFiyat   // O anki fiyat sabitlenir
            });
        }

        parca.StokMiktari -= adet;
        GuvenliKaydet();
    }

    // ---------------- Eklenen kalemleri düzeltme ----------------

    /// <summary>İşçilik kaleminin açıklamasını ve ücretini günceller.</summary>
    public void IslemGuncelle(int servisId, int islemId, string aciklama, decimal ucret)
    {
        var hatalar = new List<string>();
        Zorunlu(aciklama, "İşlem açıklaması", hatalar);
        if (ucret < 0) hatalar.Add("İşçilik ücreti negatif olamaz.");
        if (hatalar.Count > 0) throw new DogrulamaException(hatalar);

        var islem = KayittakiIslem(servisId, islemId);
        islem.Aciklama = aciklama.Trim();
        islem.Ucret = ucret;
        GuvenliKaydet();
    }

    /// <summary>İşçilik kalemini iş emrinden kaldırır.</summary>
    public void IslemSil(int servisId, int islemId)
    {
        _islemRepository.Sil(KayittakiIslem(servisId, islemId));
        GuvenliKaydet();
    }

    /// <summary>
    /// Kullanılan parçanın adedini değiştirir. Fark kadar stoktan düşülür ya da stoğa iade edilir;
    /// stok değişikliği ve adet tek Kaydet() ile birlikte yazılır.
    /// </summary>
    public void ParcaAdetGuncelle(int servisId, int servisParcaId, int yeniAdet)
    {
        if (yeniAdet <= 0)
            throw new DogrulamaException(new[] { "Adet en az 1 olmalıdır. Parçayı tamamen çıkarmak için kaldırın." });

        var kullanim = KayittakiParca(servisId, servisParcaId);
        var fark = yeniAdet - kullanim.Adet;   // + ise stoktan ek düşüm, - ise iade

        if (fark > 0 && kullanim.Parca.StokMiktari < fark)
            throw new IsKuraliException($"Yetersiz stok: {kullanim.Parca.Ad} için stokta {kullanim.Parca.StokMiktari} adet var.");

        kullanim.Parca.StokMiktari -= fark;
        kullanim.Adet = yeniAdet;
        GuvenliKaydet();
    }

    /// <summary>Parçayı iş emrinden çıkarır ve adedi kadar stoğa iade eder.</summary>
    public void ParcaCikar(int servisId, int servisParcaId)
    {
        var kullanim = KayittakiParca(servisId, servisParcaId);
        kullanim.Parca.StokMiktari += kullanim.Adet;
        _servisParcaRepository.Sil(kullanim);
        GuvenliKaydet();
    }

    private ServisIslem KayittakiIslem(int servisId, int islemId)
    {
        DegistirilebilirKaydiGetir(servisId);
        return _islemRepository.Bul(i => i.Id == islemId && i.ServisKaydiId == servisId).FirstOrDefault()
               ?? throw new KayitBulunamadiException("İşçilik kalemi", islemId);
    }

    private ServisParca KayittakiParca(int servisId, int servisParcaId)
    {
        DegistirilebilirKaydiGetir(servisId);
        var kullanim = _servisParcaRepository.Bul(sp => sp.Id == servisParcaId && sp.ServisKaydiId == servisId).FirstOrDefault()
                       ?? throw new KayitBulunamadiException("Parça kalemi", servisParcaId);
        kullanim.Parca = _parcaRepository.GetirById(kullanim.ParcaId)
                         ?? throw new KayitBulunamadiException("Parça", kullanim.ParcaId);
        return kullanim;
    }

    /// <summary>
    /// Durum geçişlerini kurallara bağlar:
    /// Beklemede → İşlemde → Tamamlandı → Teslim Edildi (ve teslimden önce her an İptal).
    /// </summary>
    public void DurumDegistir(int servisId, ServisDurumu yeniDurum)
    {
        var servis = _servisRepository.GetirDetayli(servisId)
                     ?? throw new KayitBulunamadiException(KayitAdi, servisId);

        if (servis.Durum is ServisDurumu.TeslimEdildi or ServisDurumu.IptalEdildi)
            throw new IsKuraliException("Teslim edilmiş veya iptal edilmiş kaydın durumu değiştirilemez.");

        switch (yeniDurum)
        {
            case ServisDurumu.Islemde when servis.UstaId is null:
                throw new IsKuraliException("İşleme almadan önce bir usta atayın.");

            case ServisDurumu.Tamamlandi when servis.UstaId is null || servis.Islemler.Count == 0:
                throw new IsKuraliException("Tamamlamak için usta atanmış ve en az bir işlem girilmiş olmalı.");

            case ServisDurumu.TeslimEdildi when servis.Durum != ServisDurumu.Tamamlandi:
                throw new IsKuraliException("Yalnızca tamamlanmış servisler teslim edilebilir.");

            case ServisDurumu.TeslimEdildi:
                servis.TeslimTarihi = DateTime.Now;
                break;

            case ServisDurumu.IptalEdildi:
                // İptal edilen işte kullanılan parçalar stoğa geri döner
                StoklariIadeEt(servis);
                break;
        }

        servis.Durum = yeniDurum;
        GuvenliKaydet();
    }

    /// <summary>
    /// Müşterinin onayladığı maliyet planı kalemlerini iş emrine ekler.
    /// Önce tüm kalemler kontrol edilir; bir sorun varsa hiçbiri eklenmez.
    /// </summary>
    public int PlaniUygula(int servisId, IEnumerable<Maliyet.MaliyetKalemi> kalemler)
    {
        var secilenler = kalemler.Where(k => k.Onaylandi && k.Uygulanabilir).ToList();
        if (secilenler.Count == 0)
            throw new IsKuraliException("İş emrine eklenecek onaylı kalem yok.");

        DegistirilebilirKaydiGetir(servisId);   // teslim/iptal edilmiş kayıtta hata fırlatır

        // Aynı parça birden çok satırda olabilir: stok kontrolü parça bazında toplam adetle yapılır
        var yetersizler = secilenler
            .Where(k => k.Tur == Maliyet.KalemTuru.Parca)
            .GroupBy(k => k.ParcaId!.Value)
            .Select(g => new { Ad = g.First().Aciklama, Stok = _parcaRepository.GetirById(g.Key)?.StokMiktari ?? 0, Istenen = g.Sum(k => k.Miktar) })
            .Where(x => x.Stok < x.Istenen)
            .Select(x => $"{x.Ad} (stok: {x.Stok}, istenen: {x.Istenen:0})")
            .ToList();
        if (yetersizler.Count > 0)
            throw new IsKuraliException("Stok yetersiz:\n" + string.Join("\n", yetersizler));

        foreach (var k in secilenler)
        {
            if (k.Tur == Maliyet.KalemTuru.Iscilik)
                IslemEkle(servisId, k.Aciklama, k.Tutar ?? 0);
            else
                ParcaEkle(servisId, k.ParcaId!.Value, (int)k.Miktar);
        }
        return secilenler.Count;
    }

    /// <summary>Gemini'nin ürettiği ön teşhisi kayda işler.</summary>
    public void AiOnTeshisKaydet(int servisId, string onTeshis)
    {
        var servis = Getir(servisId);
        servis.AiOnTeshis = onTeshis;
        GuvenliKaydet();
    }

    /// <summary>Silinen kaydın parçaları stoğa iade edilir; işlem ve parça satırları Cascade ile silinir.</summary>
    public override void Sil(int id)
    {
        var servis = GetirDetayli(id);
        SilmedenOnceKontrol(servis);
        StoklariIadeEt(servis);
        Repository.Sil(servis);
        GuvenliKaydet();
    }

    private static void StoklariIadeEt(ServisKaydi servis)
    {
        foreach (var kullanim in servis.KullanilanParcalar)
            kullanim.Parca.StokMiktari += kullanim.Adet;
    }

    private ServisKaydi DegistirilebilirKaydiGetir(int servisId)
    {
        var servis = Getir(servisId);
        if (servis.Durum is ServisDurumu.TeslimEdildi or ServisDurumu.IptalEdildi)
            throw new IsKuraliException("Teslim edilmiş veya iptal edilmiş kayıtta değişiklik yapılamaz.");
        return servis;
    }
}
