using OtoServis.Business.Exceptions;

namespace OtoServis.Business.YapayZeka;

/// <summary>
/// Yapay zekâ servisine ulaşılamadığında veya geçersiz yanıt geldiğinde fırlatılır.
/// IsKuraliException'dan türediği için arayüz bunu kullanıcıya anlaşılır bir uyarı olarak gösterir.
/// </summary>
public class AiServisException : IsKuraliException
{
    public AiServisException(string mesaj) : base(mesaj) { }

    public AiServisException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
