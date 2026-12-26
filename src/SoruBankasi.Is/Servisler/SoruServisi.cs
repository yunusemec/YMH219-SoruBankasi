using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Is.Servisler;

/// <summary>Soru ekleme, güncelleme, silme ve rastgele seçme kuralları.</summary>
public class SoruServisi
{
    private readonly IDepo<Soru> _sorular;
    private readonly IDepo<Sinav> _sinavlar;
    private readonly Random _rastgele;

    public SoruServisi(IDepo<Soru> sorular, IDepo<Sinav> sinavlar, Random? rastgele = null)
    {
        _sorular = sorular;
        _sinavlar = sinavlar;
        _rastgele = rastgele ?? new Random();
    }

    public List<Soru> Listele() => _sorular.Listele().OrderBy(s => s.KonuId).ThenBy(s => s.Id).ToList();

    /// <summary>Yeni soruyu ekler, var olanı günceller. Kurala uymayan soru kaydedilmez.</summary>
    public void Kaydet(Soru soru)
    {
        soru.Dogrula();

        if (soru.Id == 0) _sorular.Ekle(soru);
        else _sorular.Guncelle(soru);
    }

    public void Sil(Soru soru)
    {
        Sinav? kullanan = _sinavlar.Listele().FirstOrDefault(s => s.Sorular.Any(ss => ss.SoruId == soru.Id));
        if (kullanan is not null)
            throw new IsKuraliIstisnasi($"Bu soru \"{kullanan.Baslik}\" sınavında kullanılıyor, silinemez.");
        _sorular.Sil(soru.Id);
    }

    /// <summary>Seçilen konulardan, istenirse tek bir zorlukta, birbirinden farklı sorular seçer.</summary>
    public List<Soru> RastgeleSec(IEnumerable<int> konuIdleri, int adet, Zorluk? zorluk = null)
    {
        if (adet < 1) throw new DogrulamaIstisnasi("Soru sayısı en az 1 olmalıdır.");

        var konular = new HashSet<int>(konuIdleri);
        List<Soru> adaylar = _sorular.Listele()
            .Where(s => konular.Contains(s.KonuId))
            .Where(s => zorluk is null || s.Zorluk == zorluk)
            .ToList();

        if (adaylar.Count < adet)
            throw new IsKuraliIstisnasi($"Bu ölçütlere uyan {adaylar.Count} soru var, {adet} soru seçilemez.");

        Karistir(adaylar);
        return adaylar.GetRange(0, adet);
    }

    /// <summary>
    /// Fisher-Yates karıştırması: sondan başa gidip her elemanı, kendisi dahil
    /// önündeki rastgele bir elemanla yer değiştirir. Her sıralama eşit olasılıklıdır.
    /// </summary>
    private void Karistir(List<Soru> liste)
    {
        for (int i = liste.Count - 1; i > 0; i--)
        {
            int j = _rastgele.Next(i + 1);
            (liste[i], liste[j]) = (liste[j], liste[i]);
        }
    }
}
