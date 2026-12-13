namespace OtoServis.Business.Exceptions;

public class KayitBulunamadiException : IsKuraliException
{
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{kayitTuru} kaydı bulunamadı (Id: {id}). Kayıt silinmiş olabilir.") { }
}
