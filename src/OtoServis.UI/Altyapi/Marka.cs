using DevExpress.Utils.Svg;

namespace OtoServis.UI.Altyapi;

/// <summary>OtoSis marka kimliği: ad, renkler ve logo tek yerde.</summary>
public static class Marka
{
    public const string Ad = "OtoSis";
    public const string AltBaslik = "Oto Servis Sistemi";
    public const string PencereBasligi = Ad + " • " + AltBaslik;

    public static readonly Color Kirmizi = Color.FromArgb(198, 40, 40);      // #C62828
    public static readonly Color KoyuKirmizi = Color.FromArgb(183, 28, 28);  // #B71C1C
    public static readonly Color AcikKirmizi = Color.FromArgb(255, 235, 238);

    private static SvgImage? _logo;

    /// <summary>Uygulamaya gömülü (EmbeddedResource) logo; ilk istendiğinde bir kez yüklenir.</summary>
    public static SvgImage Logo => _logo ??= LogoYukle();

    private static SvgImage LogoYukle()
    {
        using var akis = typeof(Marka).Assembly.GetManifestResourceStream("OtoSis.Logo.svg")
            ?? throw new InvalidOperationException("Logo kaynağı bulunamadı.");
        return SvgImage.FromStream(akis);
    }
}
