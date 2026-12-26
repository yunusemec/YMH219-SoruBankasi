using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

/// <summary>
/// Ekranda kabarcık olarak görünen seçenek. Cevap, o seçenek işaretlenince kaydedilen
/// metindir: çoktan seçmelide "B) override", doğru yanlışta "Doğru".
/// </summary>
public record KartSecenegi(int SoruId, string Harf, string Metin, string Cevap, bool Isaretli)
{
    /// <summary>Şablondaki id: "15-B" gibi, sorunun Id'si ve şıkkın harfi. Tıklanan şık bundan bulunur.</summary>
    public string Id => $"{SoruId}-{Harf}";

    /// <summary>Sorunun seçeneklerini verilen cevap işaretli olarak döndürür. Boşluk doldurmanın seçeneği yoktur.</summary>
    public static List<KartSecenegi> Olustur(Soru soru, string? isaretliCevap) => soru switch
    {
        CoktanSecmeliSoru coktan => coktan.Secenekler.OrderBy(s => s.Sira)
            .Select(s => new KartSecenegi(soru.Id, s.Harf.ToString(), s.Metin, s.ToString(), s.ToString() == isaretliCevap))
            .ToList(),
        DogruYanlisSoru => DogruYanlis(soru.Id, isaretliCevap),
        _ => new List<KartSecenegi>()
    };

    public static List<KartSecenegi> DogruYanlis(int soruId, string? isaretliCevap) => new()
    {
        new(soruId, "D", DogruYanlisSoru.Dogru, DogruYanlisSoru.Dogru, isaretliCevap == DogruYanlisSoru.Dogru),
        new(soruId, "Y", DogruYanlisSoru.Yanlis, DogruYanlisSoru.Yanlis, isaretliCevap == DogruYanlisSoru.Yanlis)
    };
}
