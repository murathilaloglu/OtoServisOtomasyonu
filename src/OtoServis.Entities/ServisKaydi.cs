using OtoServis.Entities.Common;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Personeller;

namespace OtoServis.Entities;

/// <summary>Aracın servise her gelişi için açılan kayıt (iş emri).</summary>
public class ServisKaydi : BaseEntity
{
    public int AracId { get; set; }
    public Arac Arac { get; set; } = null!;

    // Kaydı açan danışman (zorunlu)
    public int DanismanId { get; set; }
    public ServisDanismani Danisman { get; set; } = null!;

    // İşi üstlenen usta (kayıt açılırken henüz atanmamış olabilir)
    public int? UstaId { get; set; }
    public Usta? Usta { get; set; }

    public DateTime GirisTarihi { get; set; } = DateTime.Now;
    public DateTime? TeslimTarihi { get; set; }
    public int Kilometre { get; set; }

    /// <summary>Müşterinin kendi cümleleriyle şikâyeti. Yapay zekaya bu metin gönderilir.</summary>
    public string SikayetMetni { get; set; } = string.Empty;

    /// <summary>Gemini'nin ürettiği ön teşhis (kayıtla birlikte saklanır).</summary>
    public string? AiOnTeshis { get; set; }

    public ServisDurumu Durum { get; set; } = ServisDurumu.Beklemede;

    public ICollection<ServisIslem> Islemler { get; set; } = new List<ServisIslem>();
    public ICollection<ServisParca> KullanilanParcalar { get; set; } = new List<ServisParca>();

    // Hesaplanan değerler (veritabanına yazılmaz)
    public decimal IscilikToplami => Islemler.Sum(i => i.Ucret);
    public decimal ParcaToplami => KullanilanParcalar.Sum(p => p.ToplamTutar);
    public decimal GenelToplam => IscilikToplami + ParcaToplami;
}
