namespace OtoServis.Business.YapayZeka;

/// <summary>
/// Yapay zekâ destekli ön teşhis hizmetinin sözleşmesi.
/// Arayüz yalnızca bu arayüzü tanır; Gemini yerine başka bir sağlayıcı (OpenAI, yerel model vb.)
/// eklenmek istenirse sadece yeni bir sınıf yazmak yeterlidir (Dependency Inversion).
/// </summary>
public interface IAiService
{
    /// <summary>Araç bilgisi ve müşteri şikâyetinden ön teşhis ile işlem/parça önerisi üretir.</summary>
    Task<TeshisSonucu> OnTeshisUretAsync(TeshisIstegi istek, CancellationToken iptal = default);
}
