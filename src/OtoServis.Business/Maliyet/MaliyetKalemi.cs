namespace OtoServis.Business.Maliyet;

public enum KalemTuru { Iscilik, Parca }

/// <summary>
/// Maliyet planındaki tek satır. Fiyat yapay zekâdan değil, servisin kendi verisinden gelir:
/// işçilikte saat × saatlik ücret, parçada katalogdaki birim fiyat.
/// </summary>
public class MaliyetKalemi
{
    public KalemTuru Tur { get; init; }
    public string Aciklama { get; init; } = "";
    public decimal Miktar { get; init; }
    public decimal? BirimFiyat { get; init; }
    public bool Gerekli { get; init; }

    /// <summary>Katalogda bulunan parçanın Id'si; katalog dışı parçalarda null.</summary>
    public int? ParcaId { get; init; }
    public int? Stok { get; init; }

    /// <summary>Müşterinin bu kalemi onaylayıp onaylamadığı (ekranda onay kutusu).</summary>
    public bool Onaylandi { get; set; }

    public decimal? Tutar => BirimFiyat * Miktar;

    /// <summary>Fiyatı bilinmeyen (katalog dışı) kalem iş emrine eklenemez.</summary>
    public bool Uygulanabilir => Tur == KalemTuru.Iscilik || ParcaId.HasValue;

    public string TurMetni => Tur == KalemTuru.Iscilik ? "İşçilik" : "Parça";
    public string OncelikMetni => Gerekli ? "Gerekli" : "Önerilen";
    public string MiktarMetni => Tur == KalemTuru.Iscilik ? $"{Miktar:0.#} saat" : $"{Miktar:0} adet";

    public string Not =>
        !Uygulanabilir ? "Katalogda yok, fiyat sorulacak" :
        Tur == KalemTuru.Parca && Stok < Miktar ? $"Stok yetersiz ({Stok})" : "";
}
