using System.Text;
using OtoServis.Business.YapayZeka;
using OtoServis.Entities;

namespace OtoServis.Business.Maliyet;

/// <summary>
/// Yapay zekânın önerdiği işlem ve parçalardan tahmini maliyet planı çıkarır.
/// Müşteri hangi kalemleri onaylarsa yalnızca onlar iş emrine eklenir.
/// </summary>
public class MaliyetPlani
{
    public List<MaliyetKalemi> Kalemler { get; }
    public decimal SaatlikIscilikUcreti { get; }

    private MaliyetPlani(List<MaliyetKalemi> kalemler, decimal saatlikUcret)
    {
        Kalemler = kalemler;
        SaatlikIscilikUcreti = saatlikUcret;
    }

    public decimal GerekliToplam => Topla(k => k.Gerekli);
    public decimal TumToplam => Topla(_ => true);
    public decimal OnaylananToplam => Topla(k => k.Onaylandi);

    /// <summary>Fiyatı belli olmayan kalem var mı? (Toplamlara dahil edilemez.)</summary>
    public bool FiyatsizKalemVar => Kalemler.Any(k => !k.Tutar.HasValue);

    private decimal Topla(Func<MaliyetKalemi, bool> kosul) =>
        Kalemler.Where(kosul).Sum(k => k.Tutar ?? 0);

    /// <summary>
    /// Teşhis sonucunu katalog fiyatları ve saatlik ücretle birleştirir.
    /// Gerekli kalemler varsayılan olarak onaylı, önerilenler onaysız gelir.
    /// </summary>
    public static MaliyetPlani Olustur(TeshisSonucu teshis, IReadOnlyCollection<Parca> katalog, decimal saatlikUcret)
    {
        var kalemler = new List<MaliyetKalemi>();

        foreach (var i in teshis.Islemler)
        {
            kalemler.Add(new MaliyetKalemi
            {
                Tur = KalemTuru.Iscilik,
                Aciklama = i.Aciklama,
                Miktar = Math.Round(i.IscilikSaati, 1),
                BirimFiyat = saatlikUcret,
                Gerekli = i.Gerekli,
                Onaylandi = i.Gerekli
            });
        }

        foreach (var p in teshis.Parcalar)
        {
            var kayit = katalog.FirstOrDefault(k =>
                string.Equals(k.ParcaKodu, p.ParcaKodu, StringComparison.OrdinalIgnoreCase));

            kalemler.Add(new MaliyetKalemi
            {
                Tur = KalemTuru.Parca,
                Aciklama = kayit?.Ad ?? p.Ad,
                Miktar = p.Adet,
                BirimFiyat = kayit?.BirimFiyat,
                ParcaId = kayit?.Id,
                Stok = kayit?.StokMiktari,
                Gerekli = p.Gerekli,
                Onaylandi = p.Gerekli && kayit is not null
            });
        }

        // Önce gerekli kalemler, sonra önerilenler; her grupta önce işçilik
        kalemler = kalemler.OrderByDescending(k => k.Gerekli).ThenBy(k => k.Tur).ToList();
        return new MaliyetPlani(kalemler, saatlikUcret);
    }

    /// <summary>Planın iş emrine kaydedilecek düz metin özeti.</summary>
    public string MetinOlarak()
    {
        var sb = new StringBuilder().AppendLine("TAHMİNİ MALİYET PLANI:");
        foreach (var k in Kalemler)
        {
            var tutar = k.Tutar.HasValue ? k.Tutar.Value.ToString("c2") : "fiyat sorulacak";
            sb.AppendLine($"- [{k.OncelikMetni}] {k.Aciklama} ({k.MiktarMetni}): {tutar}");
        }
        sb.AppendLine($"Gerekli işler toplamı: {GerekliToplam:c2}");
        sb.AppendLine($"Tüm öneriler toplamı: {TumToplam:c2}");
        if (FiyatsizKalemVar)
            sb.AppendLine("Not: Katalog dışı parçaların fiyatı toplamlara dahil değildir.");
        return sb.ToString().TrimEnd();
    }
}
