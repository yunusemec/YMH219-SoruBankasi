using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Is.Arayuzler;

/// <summary>Tahmin edilen konu ve modelin bu tahmine güveni (0 ile 1 arası).</summary>
public record KonuTahmini(int KonuId, string KonuAdi, double Guven);

/// <summary>Soru metnine bakıp konusunu tahmin eden yapay zeka servisi.</summary>
public interface IKonuTahminci
{
    /// <summary>Konusu bilinen sorulardan öğrenir.</summary>
    void Egit(IReadOnlyCollection<Soru> sorular);

    /// <summary>En olası konuları, güveni en yüksek olandan başlayarak döndürür.</summary>
    List<KonuTahmini> TahminEt(string soruMetni, int adet = 3);
}
