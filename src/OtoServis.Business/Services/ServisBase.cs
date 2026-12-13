using Microsoft.EntityFrameworkCore;
using OtoServis.Business.Exceptions;
using OtoServis.DataAccess.Repositories;
using OtoServis.Entities.Common;

namespace OtoServis.Business.Services;

/// <summary>
/// Tüm iş servislerinin soyut atası (Template Method deseni).
/// Ekle/Guncelle/Sil akışı burada BİR KEZ yazılır; her alt servis yalnızca
/// kendine özgü doğrulama kuralını (Dogrula) doldurur.
/// </summary>
public abstract class ServisBase<T> where T : BaseEntity
{
    protected readonly IRepository<T> Repository;

    protected ServisBase(IRepository<T> repository)
    {
        Repository = repository;
    }

    /// <summary>Kayıt türünün kullanıcıya gösterilecek adı (örn. "Müşteri").</summary>
    protected abstract string KayitAdi { get; }

    /// <summary>Her alt sınıf kendi kurallarını burada kontrol eder ve hataları listeye ekler.</summary>
    protected abstract void Dogrula(T entity, List<string> hatalar);

    /// <summary>Silmeyi engelleyen bir durum varsa alt sınıf burada IsKuraliException fırlatır.</summary>
    protected virtual void SilmedenOnceKontrol(T entity) { }

    public virtual List<T> GetirTumu() => Repository.GetirTumu();

    public virtual T Getir(int id) =>
        Repository.GetirById(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public virtual void Ekle(T entity)
    {
        DogrulaVeFirlat(entity);
        Repository.Ekle(entity);
        GuvenliKaydet();
    }

    public virtual void Guncelle(T entity)
    {
        DogrulaVeFirlat(entity);
        Repository.Guncelle(entity);
        GuvenliKaydet();
    }

    public virtual void Sil(int id)
    {
        var entity = Getir(id);
        SilmedenOnceKontrol(entity);
        Repository.Sil(entity);
        GuvenliKaydet();
    }

    protected void DogrulaVeFirlat(T entity)
    {
        var hatalar = new List<string>();
        Dogrula(entity, hatalar);
        if (hatalar.Count > 0)
            throw new DogrulamaException(hatalar);
    }

    /// <summary>
    /// Veritabanı hatalarını (örn. benzersiz indeks ihlali) kullanıcıya
    /// anlaşılır bir iş kuralı hatasına çevirir.
    /// </summary>
    protected void GuvenliKaydet()
    {
        try
        {
            Repository.Kaydet();
        }
        catch (DbUpdateException ex)
        {
            throw new IsKuraliException(
                $"{KayitAdi} kaydedilemedi. Aynı bilgilerle başka bir kayıt olabilir " +
                "ya da kayıt başka kayıtlarla ilişkili olabilir.", ex);
        }
    }

    // ---- Alt sınıfların ortak kullandığı küçük yardımcılar ----

    protected static void Zorunlu(string? deger, string alanAdi, List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(deger))
            hatalar.Add($"{alanAdi} boş bırakılamaz.");
    }

    protected static bool TelefonGecerliMi(string? telefon)
    {
        if (string.IsNullOrWhiteSpace(telefon)) return false;
        var rakamlar = new string(telefon.Where(char.IsDigit).ToArray());
        return rakamlar.Length is 10 or 11;   // 5321234567 veya 05321234567
    }
}
