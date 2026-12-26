using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

/// <summary>Seçili sınavın ekrandaki kağıdı (sinav-kagidi.html). Cevaplar işaretli değildir.</summary>
public class SinavKagidi
{
    public SinavKagidi(Sinav sinav)
    {
        Baslik = sinav.Baslik;
        Bilgi = $"{sinav.SoruSayisi} soru, {sinav.ToplamPuan} puan, {sinav.SureDakika} dakika";
        Sorular = sinav.Sorular.OrderBy(s => s.Sira).Select(s => new SoruKarti(s.Soru!, null, s.Sira)).ToList();
    }

    public string Baslik { get; }
    public string Bilgi { get; }
    public List<SoruKarti> Sorular { get; }
}
