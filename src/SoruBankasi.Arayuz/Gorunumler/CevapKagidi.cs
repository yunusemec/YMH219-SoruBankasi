using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

/// <summary>Cevap kağıdının bir satırı. Boşluk doldurmada kabarcık yerine yazılan cevap görünür.</summary>
public record CevapSatiri(int No, List<KartSecenegi> Kabarciklar, string Yazi, bool AcikMi)
{
    public bool YaziliMi => Kabarciklar.Count == 0;
}

/// <summary>Sınav ekranının yanındaki optik cevap kağıdı (cevap-kagidi.html).</summary>
public class CevapKagidi
{
    public CevapKagidi(List<Soru> sorular, IReadOnlyDictionary<int, string> cevaplar, int acikSira)
    {
        Ozet = $"{sorular.Count} sorudan {cevaplar.Count} tanesi cevaplandı";
        Satirlar = sorular.Select((soru, sira) =>
        {
            string? cevap = cevaplar.GetValueOrDefault(soru.Id);
            List<KartSecenegi> kabarciklar = KartSecenegi.Olustur(soru, cevap);
            return new CevapSatiri(sira + 1, kabarciklar, kabarciklar.Count == 0 ? cevap ?? "" : "", sira == acikSira);
        }).ToList();
    }

    public string Ozet { get; }
    public List<CevapSatiri> Satirlar { get; }
}
