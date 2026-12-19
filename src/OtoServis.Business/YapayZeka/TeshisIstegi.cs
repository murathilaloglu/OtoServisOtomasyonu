namespace OtoServis.Business.YapayZeka;

/// <summary>Ön teşhis için yapay zekâya gönderilen bilgiler (değiştirilemez kayıt tipi).</summary>
/// <param name="ParcaKatalogu">
/// Servisteki parçalar. Yapay zekâ parça önerirken bu listeden kod seçer;
/// fiyatlar yapay zekâya gönderilmez, maliyet bizim tarafımızda hesaplanır.
/// </param>
public record TeshisIstegi(
    string Marka, string Model, int ModelYili, int Kilometre, string Sikayet,
    IReadOnlyList<KatalogParca> ParcaKatalogu);

/// <summary>Yapay zekâya tanıtılan katalog satırı.</summary>
public record KatalogParca(string Kod, string Ad, int Stok);
