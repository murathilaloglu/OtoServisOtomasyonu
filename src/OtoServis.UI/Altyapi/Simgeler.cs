using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// OtoSis'e özel simge seti. Tüm simgeler aynı çizim dilinde (dolgulu, yuvarlatılmış)
/// ve marka kırmızısıyla çizilir; hazır kütüphane simgeleri kullanılmaz.
/// Kırmızı butonlar için aynı simgelerin beyaz sürümleri de vardır.
/// </summary>
public static class Simgeler
{
    private const string KirmiziHex = "#C62828";
    private const string BeyazHex = "#FFFFFF";

    // ---- Menü, butonlar ve gösterge paneli (kırmızı) ----
    public static SvgImage AnaSayfa => Kirmizi("""<path d='M16 6A13 13 0 0 0 3 19v4h4v-4a9 9 0 0 1 18 0v4h4v-4A13 13 0 0 0 16 6z'/><polygon points='14.6,19.6 22.6,10.6 24.4,12.4 17.4,21.4'/><circle cx='16' cy='21' r='3.2'/>""");
    public static SvgImage Servis => Kirmizi("""<g transform='rotate(45 16 16)'><rect x='13' y='14' width='6' height='16' rx='3'/><path d='M8 4v6a8 8 0 0 0 16 0V4h-5v5a3 3 0 0 1-6 0V4z'/></g>""");
    public static SvgImage Musteri => Kirmizi("""<circle cx='16' cy='10' r='6'/><path d='M4 29c0-6.6 5.4-11 12-11s12 4.4 12 11z'/>""");
    public static SvgImage Arac => Kirmizi("""<path fill-rule='evenodd' d='M3 19.5c0-1.6 1-2.5 2.5-2.8l4-.6 2.8-3.4c.6-.7 1.3-1 2.2-1h5.2c1 0 1.7.4 2.3 1.1l2.3 3 1.2.3c1.3.3 2 1.2 2 2.5V22c0 .6-.4 1-1 1H4c-.6 0-1-.4-1-1z M11.6 16.4l2.2-2.5c.3-.3.6-.4 1-.4h2.2v2.9z M18.6 13.5h1.6c.5 0 .8.2 1.1.5l2 2.4h-4.7z'/><circle cx='9.5' cy='23' r='3.2'/><circle cx='22.5' cy='23' r='3.2'/>""");
    public static SvgImage Parca => Kirmizi("""<path fill-rule='evenodd' d='M28.79,13.67 L28.79,18.33 L25.77,18.11 L24.40,21.42 L26.69,23.40 L23.40,26.69 L21.42,24.40 L18.11,25.77 L18.33,28.79 L13.67,28.79 L13.89,25.77 L10.58,24.40 L8.60,26.69 L5.31,23.40 L7.60,21.42 L6.23,18.11 L3.21,18.33 L3.21,13.67 L6.23,13.89 L7.60,10.58 L5.31,8.60 L8.60,5.31 L10.58,7.60 L13.89,6.23 L13.67,3.21 L18.33,3.21 L18.11,6.23 L21.42,7.60 L23.40,5.31 L26.69,8.60 L24.40,10.58 L25.77,13.89 Z M20.5,16 A4.5,4.5 0 1 0 11.5,16 A4.5,4.5 0 1 0 20.5,16 Z'/>""");
    public static SvgImage Personel => Kirmizi("""<path d='M8.5 9.5a7.5 7.5 0 0 1 15 0z'/><rect x='6' y='9' width='20' height='2.6' rx='1.3'/><path d='M10 12.6a6 6 0 0 0 12 0z'/><path d='M4 29c0-6.6 5.4-10.5 12-10.5s12 3.9 12 10.5z'/>""");
    public static SvgImage Duzenle => Kirmizi("""<polygon points='6,22 20,8 24,12 10,26 5,27'/><polygon points='21.5,6.5 24,4 28,8 25.5,10.5'/>""");
    public static SvgImage Sil => Kirmizi("""<rect x='6' y='7' width='20' height='3' rx='1.2'/><rect x='12.5' y='4' width='7' height='3' rx='1'/><path d='M8 11.5h16l-1.4 15a2 2 0 0 1-2 1.8h-9.2a2 2 0 0 1-2-1.8z'/>""");
    public static SvgImage Yenile => Kirmizi("""<path d='M16 5a11 11 0 0 1 9.8 6l2.7-1.5-1 8.2-7.4-3.6 2.4-1.4A7 7 0 0 0 9 16H5A11 11 0 0 1 16 5z'/><path d='M16 27a11 11 0 0 1-9.8-6l-2.7 1.5 1-8.2 7.4 3.6-2.4 1.4A7 7 0 0 0 23 16h4a11 11 0 0 1-11 11z'/>""");
    public static SvgImage Onayla => Kirmizi("""<path fill-rule='evenodd' d='M16 3a13 13 0 1 1 0 26a13 13 0 1 1 0-26z M9 16.5l2.4-2.4 3.1 3.1 6.6-6.6 2.4 2.4-9 9z'/>""");
    public static SvgImage Vazgec => Kirmizi("""<path fill-rule='evenodd' d='M16 3a13 13 0 1 1 0 26a13 13 0 1 1 0-26z M10.3 12.4l2.1-2.1 3.6 3.6 3.6-3.6 2.1 2.1-3.6 3.6 3.6 3.6-2.1 2.1-3.6-3.6-3.6 3.6-2.1-2.1 3.6-3.6z'/>""");
    public static SvgImage Ileri => Kirmizi("""<polygon points='4,14 20,14 14,8 17,5 28,16 17,27 14,24 20,18 4,18'/>""");
    public static SvgImage IsEmri => Kirmizi("""<path fill-rule='evenodd' d='M8 5h4a4 4 0 0 1 8 0h4a2 2 0 0 1 2 2v20a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2z M10.5 18.5l2.2-2.2 2.3 2.3 5.3-5.3 2.2 2.2-7.5 7.5z'/>""");
    public static SvgImage Uyari => Kirmizi("""<path fill-rule='evenodd' d='M16 3l14 25H2z M14.5 11h3v9h-3z M14.5 22h3v3h-3z'/>""");
    public static SvgImage Para => Kirmizi("""<path fill-rule='evenodd' d='M3 8h26v16H3z M16 11.5a4.5 4.5 0 1 1 0 9a4.5 4.5 0 1 1 0-9z M6 11h3v3H6z M23 18h3v3h-3z'/>""");
    public static SvgImage Yazdir => Kirmizi(
        """<rect x='9' y='3' width='14' height='7' rx='1'/><path fill-rule='evenodd' d='M6 11h20a3 3 0 0 1 3 3v9h-5v-4H8v4H3v-9a3 3 0 0 1 3-3z M23 14a1.5 1.5 0 1 0 0.01 0z'/><path d='M9 21h14v8H9z'/>""");
    public static SvgImage Rapor => Kirmizi(
        """<rect x='5' y='16' width='5' height='11' rx='1'/><rect x='13.5' y='9' width='5' height='18' rx='1'/><rect x='22' y='4' width='5' height='23' rx='1'/><rect x='3' y='28' width='26' height='2' rx='1'/>""");
    public static SvgImage Ekle => Kirmizi(ArtiSekli);
    public static SvgImage Kaydet => Kirmizi(KaydetSekli);
    public static SvgImage Iptal => Vazgec;

    // ---- Kırmızı zeminli butonlar için beyaz sürümler ----
    public static SvgImage BeyazEkle => Beyaz(ArtiSekli);
    public static SvgImage BeyazKaydet => Beyaz(KaydetSekli);
    public static SvgImage BeyazIleri => Beyaz("""<polygon points='4,14 20,14 14,8 17,5 28,16 17,27 14,24 20,18 4,18'/>""");
    public static SvgImage BeyazYapayZeka => Beyaz(
        """<path d='M14 2l3 9 9 3-9 3-3 9-3-9-9-3 9-3z'/><path d='M25 20l1.5 4 4 1.5-4 1.5-1.5 4-1.5-4-4-1.5 4-1.5z'/>""");

    private const string ArtiSekli =
        """<polygon points='26,14 18,14 18,6 14,6 14,14 6,14 6,18 14,18 14,26 18,26 18,18 26,18'/>""";

    private const string KaydetSekli =
        """<path fill-rule='evenodd' d='M6 4h16l6 6v16a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2z M9 6v7h12V6z M16 17a4 4 0 1 1 0 8a4 4 0 1 1 0-8z'/>""";

    private static SvgImage Kirmizi(string sekiller) => Olustur(sekiller, KirmiziHex);
    private static SvgImage Beyaz(string sekiller) => Olustur(sekiller, BeyazHex);

    private static SvgImage Olustur(string sekiller, string renk)
    {
        var svg = $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><g fill='{renk}'>{sekiller}</g></svg>";
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }
}
