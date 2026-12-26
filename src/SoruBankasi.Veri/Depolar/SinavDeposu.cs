using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri.Depolar;

/// <summary>Sınav güncellenirken soru listesini de yenilediği için Guncelle metodunu ezer.</summary>
public class SinavDeposu : Depo<Sinav>
{
    public SinavDeposu(Func<SoruBankasiContext> baglamAc) : base(baglamAc) { }

    public override void Guncelle(Sinav sinav)
    {
        using SoruBankasiContext baglam = BaglamAc();
        Sinav kayitli = baglam.Sinavlar.First(s => s.Id == sinav.Id);
        kayitli.Baslik = sinav.Baslik;
        kayitli.SureDakika = sinav.SureDakika; // oluşturma tarihi değişmez

        // Sorular bu bağlamdan okunur; başka bağlamdan gelen nesneyi EF Core yeni kayıt sanabilir
        kayitli.SorulariTemizle();
        foreach (SinavSorusu sinavSorusu in sinav.Sorular.OrderBy(s => s.Sira))
            kayitli.SoruEkle(baglam.Sorular.First(soru => soru.Id == sinavSorusu.SoruId));

        baglam.SaveChanges();
    }
}
