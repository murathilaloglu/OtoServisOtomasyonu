namespace OtoServis.Business.Exceptions;

/// <summary>
/// Uygulamanın kendi kurallarından doğan tüm hataların atası.
/// Arayüz bu türü yakalayıp kullanıcıya anlaşılır bir uyarı gösterir;
/// beklenmedik (sistem) hatalarından ayırt edilmesini sağlar.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }

    public IsKuraliException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
