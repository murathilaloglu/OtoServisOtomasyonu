namespace OtoServis.UI.Altyapi;

/// <summary>
/// Menüden tekrar açıldığında verisini tazelemesi gereken sayfalar bu arayüzü uygular.
/// Ana form, sayfanın türünü bilmeden yalnızca "Yenile()" der (çok biçimlilik).
/// </summary>
public interface IYenilenebilir
{
    void Yenile();
}
