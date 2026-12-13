namespace OtoServis.Business.Exceptions;

/// <summary>
/// Formdaki bir veya birden fazla alan geçersiz olduğunda fırlatılır.
/// Tüm hatalar tek seferde toplanır; kullanıcı hepsini bir mesajda görür.
/// </summary>
public class DogrulamaException : IsKuraliException
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(IEnumerable<string> hatalar)
        : base(MesajOlustur(hatalar))
    {
        Hatalar = hatalar.ToList();
    }

    private static string MesajOlustur(IEnumerable<string> hatalar) =>
        "Lütfen aşağıdaki alanları kontrol edin:" + Environment.NewLine +
        string.Join(Environment.NewLine, hatalar.Select(h => "• " + h));
}
