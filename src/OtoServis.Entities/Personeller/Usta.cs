namespace OtoServis.Entities.Personeller;

public class Usta : Personel
{
    /// <summary>Örn: Motor, Fren, Elektrik, Kaporta</summary>
    public string UzmanlikAlani { get; set; } = string.Empty;

    public override string Unvan => "Usta";

    // İşi bizzat yapan kişi olduğu için primi daha yüksek: %5
    public override decimal HesaplaPrim(decimal servisTutari) => servisTutari * 0.05m;

    // Ustanın üstlendiği servis kayıtları
    public ICollection<ServisKaydi> UstlenilenServisler { get; set; } = new List<ServisKaydi>();
}
