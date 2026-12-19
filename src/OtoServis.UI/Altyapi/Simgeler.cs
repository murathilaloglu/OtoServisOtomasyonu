using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Uygulamada kullanılan DevExpress SVG simgeleri tek yerde.
/// Simgeler vektörel olduğu için her boyutta ve her temada keskin görünür.
/// </summary>
public static class Simgeler
{
    private static SvgImage Al(string yol) => ImageResourceCache.Default.GetSvgImage(yol);

    // Menü
    public static SvgImage AnaSayfa => Al("svgimages/icon%20builder/actions_home.svg");
    public static SvgImage Servis => Al("svgimages/icon%20builder/actions_settings.svg");
    public static SvgImage Musteri => Al("svgimages/business%20objects/bo_customer.svg");
    public static SvgImage Arac => Al("svgimages/icon%20builder/travel_car.svg");
    public static SvgImage Parca => Al("svgimages/icon%20builder/shopping_package.svg");
    public static SvgImage Personel => Al("svgimages/business%20objects/bo_employee.svg");

    // Butonlar
    public static SvgImage Ekle => Al("svgimages/icon%20builder/actions_add.svg");
    public static SvgImage Duzenle => Al("svgimages/icon%20builder/actions_edit.svg");
    public static SvgImage Sil => Al("svgimages/icon%20builder/actions_trash.svg");
    public static SvgImage Yenile => Al("svgimages/icon%20builder/actions_refresh.svg");
    public static SvgImage Kaydet => Al("svgimages/outlook%20inspired/save.svg");
    public static SvgImage Iptal => Al("svgimages/outlook%20inspired/cancel.svg");
    public static SvgImage Onayla => Al("svgimages/icon%20builder/actions_checkcircled.svg");
    public static SvgImage Ileri => Al("svgimages/icon%20builder/actions_arrow1right.svg");
    public static SvgImage Vazgec => Al("svgimages/icon%20builder/actions_removecircled.svg");
    public static SvgImage YapayZeka => Al("svgimages/icon%20builder/business_idea.svg");

    // Gösterge paneli
    public static SvgImage IsEmri => Al("svgimages/business%20objects/bo_task.svg");
    public static SvgImage Uyari => Al("svgimages/icon%20builder/security_warning.svg");
    public static SvgImage Para => Al("svgimages/icon%20builder/business_money.svg");
}
