using Microsoft.EntityFrameworkCore;
using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri.Depolar;

/// <summary>
/// Bütün varlıklar için ortak ekleme, okuma, güncelleme ve silme (CRUD). Her
/// işlem kendi bağlamını açıp kapatır, böylece formlar arasında açık kalan
/// veritabanı bağlantısı olmaz.
/// </summary>
public class Depo<T> : IDepo<T> where T : Varlik
{
    private readonly Func<SoruBankasiContext> _baglamAc;

    public Depo(Func<SoruBankasiContext> baglamAc)
    {
        _baglamAc = baglamAc;
    }

    protected SoruBankasiContext BaglamAc() => _baglamAc();

    public List<T> Listele()
    {
        using SoruBankasiContext baglam = BaglamAc();
        return baglam.Set<T>().ToList();
    }

    public T? Bul(int id)
    {
        using SoruBankasiContext baglam = BaglamAc();
        return baglam.Set<T>().FirstOrDefault(v => v.Id == id);
    }

    public void Ekle(T varlik)
    {
        using SoruBankasiContext baglam = BaglamAc();

        // Nesneye bağlı her şeyi dolaşır. Yalnızca yeni (Id'si 0) olanlar eklenir;
        // zaten kayıtlı olan konu veya soru gibi nesnelere dokunulmaz.
        baglam.ChangeTracker.TrackGraph(varlik, dugum =>
        {
            if (!dugum.Entry.IsKeySet) dugum.Entry.State = EntityState.Added;
        });
        baglam.SaveChanges();
    }

    public virtual void Guncelle(T varlik)
    {
        using SoruBankasiContext baglam = BaglamAc();
        T kayitli = baglam.Set<T>().First(v => v.Id == varlik.Id);
        baglam.Entry(kayitli).CurrentValues.SetValues(varlik);
        baglam.SaveChanges();
    }

    public void Sil(int id)
    {
        using SoruBankasiContext baglam = BaglamAc();
        T? kayitli = baglam.Set<T>().FirstOrDefault(v => v.Id == id);
        if (kayitli is null) return;

        baglam.Remove(kayitli);
        baglam.SaveChanges();
    }
}
