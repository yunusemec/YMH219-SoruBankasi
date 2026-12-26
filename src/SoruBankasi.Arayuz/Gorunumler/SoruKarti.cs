using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

/// <summary>
/// Bir sorunun kart olarak görünen hali. Sorular sayfasında doğru cevap, sınavda öğrencinin
/// cevabı işaretlidir. Property adları HTML şablonlarındaki ${...} adlarıyla aynıdır.
/// </summary>
public class SoruKarti
{
    public SoruKarti(string metin, string tur, Zorluk zorluk, int puan, string konu,
        List<KartSecenegi> secenekler, string yaziliCevap)
    {
        Metin = metin;
        Tur = tur;
        Zorluk = zorluk;
        Puan = puan;
        Konu = konu;
        Secenekler = secenekler;
        YaziliMi = secenekler.Count == 0; // boşluk doldurmanın seçeneği yok, cevabı yazıyla görünür
        YaziliCevap = YaziliMi ? yaziliCevap : "";
    }

    public SoruKarti(Soru soru, string? isaretliCevap, int no = 0)
        : this(soru.Metin, soru.TurAdi, soru.Zorluk, soru.Puan, soru.Konu?.Ad ?? "",
            KartSecenegi.Olustur(soru, isaretliCevap), isaretliCevap ?? "")
    {
        No = $"Soru {no}";
    }

    public string No { get; } = "";
    public string Metin { get; }
    public string Tur { get; }
    public Zorluk Zorluk { get; }
    public int Puan { get; }
    public string Konu { get; }
    public List<KartSecenegi> Secenekler { get; }
    public bool YaziliMi { get; }
    public string YaziliCevap { get; }
}
