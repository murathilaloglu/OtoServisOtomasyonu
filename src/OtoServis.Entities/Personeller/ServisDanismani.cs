namespace OtoServis.Entities.Personeller;

public class ServisDanismani : Personel
{
    public override string Unvan => "Servis Danışmanı";

    // Kaydı açan ve müşteriyle ilgilenen kişi: %2
    public override decimal HesaplaPrim(decimal servisTutari) => servisTutari * 0.02m;

    // Danışmanın açtığı servis kayıtları
    public ICollection<ServisKaydi> AcilanServisler { get; set; } = new List<ServisKaydi>();
}
