using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Testler.Yardimcilar;

/// <summary>
/// Veritabanı yerine liste kullanan depo. İş katmanı yalnızca IDepo arayüzünü
/// bildiği için kuralları veritabanı olmadan sınayabiliyoruz.
/// </summary>
public class BellekDeposu<T> : IDepo<T> where T : Varlik
{
    private readonly List<T> _kayitlar = new();
    private int _sonId;

    public List<T> Listele() => _kayitlar.ToList();

    public T? Bul(int id) => _kayitlar.FirstOrDefault(k => k.Id == id);

    public void Ekle(T varlik)
    {
        varlik.Id = ++_sonId;
        _kayitlar.Add(varlik);
    }

    public void Guncelle(T varlik) { } // liste zaten aynı nesneyi tutuyor

    public void Sil(int id) => _kayitlar.RemoveAll(k => k.Id == id);
}
