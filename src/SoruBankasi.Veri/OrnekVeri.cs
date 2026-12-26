using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri;

/// <summary>İlk çalıştırmada veritabanına örnek ders, konu, soru ve bir sınav ekler.</summary>
public static class OrnekVeri
{
    public static void Ekle(SoruBankasiContext baglam)
    {
        List<Soru> sorular = new OrnekSorular().Olustur();
        baglam.AddRange(sorular); // sorulara bağlı konular ve ders de birlikte eklenir
        baglam.SaveChanges();

        baglam.Add(OrnekSinav(sorular));
        baglam.SaveChanges();
    }

    /// <summary>Her konudan orta zorlukta bir soru alır: 11 konu, 110 puan.</summary>
    private static Sinav OrnekSinav(List<Soru> sorular)
    {
        var sinav = new Sinav("Genel tekrar sınavı", 25);
        sinav.SoruEkle(sorular.Where(s => s.Zorluk == Zorluk.Orta).DistinctBy(s => s.KonuId));
        return sinav;
    }
}
