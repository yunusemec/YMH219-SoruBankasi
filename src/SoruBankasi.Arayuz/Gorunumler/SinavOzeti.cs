using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

public record KonuSayisi(string Konu, int Adet);

/// <summary>Hazırlanan sınavın o anki özeti (sinav-ozeti.html): soru sayısı, puan, zorluk ve konu dağılımı.</summary>
public class SinavOzeti
{
    public SinavOzeti(List<Soru> secilenler)
    {
        SoruSayisi = secilenler.Count;
        ToplamPuan = $"{secilenler.Sum(soru => soru.Puan)} puan";
        KolaySayisi = secilenler.Count(soru => soru.Zorluk == Zorluk.Kolay);
        OrtaSayisi = secilenler.Count(soru => soru.Zorluk == Zorluk.Orta);
        ZorSayisi = secilenler.Count(soru => soru.Zorluk == Zorluk.Zor);
        Konular = secilenler.GroupBy(soru => soru.KonuId)
            .Select(grup => new KonuSayisi(grup.First().Konu!.Ad, grup.Count()))
            .OrderByDescending(konu => konu.Adet)
            .ToList();
    }

    public int SoruSayisi { get; }
    public string ToplamPuan { get; }
    public int KolaySayisi { get; }
    public int OrtaSayisi { get; }
    public int ZorSayisi { get; }
    public List<KonuSayisi> Konular { get; }
}
