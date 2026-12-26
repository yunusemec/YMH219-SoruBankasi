using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Is.Arayuzler;

/// <summary>
/// Veri erişiminin iş katmanından görünen yüzü. İş katmanı verinin SQLite'ta mı
/// bellekte mi durduğunu bilmez; yalnızca bu arayüzü kullanır.
/// </summary>
public interface IDepo<T> where T : Varlik
{
    List<T> Listele();
    T? Bul(int id);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}
