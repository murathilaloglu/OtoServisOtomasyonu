namespace OtoServis.Business.YapayZeka;

/// <summary>Yapay zekânın ürettiği yapılandırılmış ön teşhis.</summary>
public record TeshisSonucu(
    IReadOnlyList<string> OlasiNedenler,
    IReadOnlyList<string> OnerilenKontroller,
    string Aciliyet,
    string AciliyetGerekcesi,
    IReadOnlyList<OnerilenIslem> Islemler,
    IReadOnlyList<OnerilenParca> Parcalar)
{
    /// <summary>Teşhisin ekranda ve kayıtta gösterilecek düz metin hâli.</summary>
    public string Metin()
    {
        var sb = new System.Text.StringBuilder();
        Bolum(sb, "OLASI NEDENLER", OlasiNedenler);
        Bolum(sb, "ÖNERİLEN KONTROLLER", OnerilenKontroller);
        sb.AppendLine($"ACİLİYET: {Aciliyet} - {AciliyetGerekcesi}");
        return sb.ToString().TrimEnd();
    }

    private static void Bolum(System.Text.StringBuilder sb, string baslik, IEnumerable<string> maddeler)
    {
        sb.AppendLine(baslik + ":");
        foreach (var m in maddeler)
            sb.AppendLine("- " + m);
        sb.AppendLine();
    }
}

/// <summary>Önerilen işçilik kalemi. Süre saat cinsindendir; ücret bizim tarafımızda hesaplanır.</summary>
public record OnerilenIslem(string Aciklama, decimal IscilikSaati, bool Gerekli);

/// <summary>Önerilen parça. Katalogda yoksa ParcaKodu boş gelir.</summary>
public record OnerilenParca(string ParcaKodu, string Ad, int Adet, bool Gerekli);
