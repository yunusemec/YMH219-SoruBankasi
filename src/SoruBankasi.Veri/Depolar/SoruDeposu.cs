using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri.Depolar;

/// <summary>Soru güncellenirken seçenekleri de yenilediği için Guncelle metodunu ezer.</summary>
public class SoruDeposu : Depo<Soru>
{
    public SoruDeposu(Func<SoruBankasiContext> baglamAc) : base(baglamAc) { }

    public override void Guncelle(Soru soru)
    {
        using SoruBankasiContext baglam = BaglamAc();
        Soru kayitli = baglam.Sorular.First(s => s.Id == soru.Id);
        baglam.Entry(kayitli).CurrentValues.SetValues(soru);

        if (kayitli is CoktanSecmeliSoru eski && soru is CoktanSecmeliSoru yeni)
        {
            eski.SecenekleriTemizle();
            foreach (Secenek secenek in yeni.Secenekler)
                eski.SecenekEkle(secenek.Metin, secenek.DogruMu);
        }

        baglam.SaveChanges();
    }
}
