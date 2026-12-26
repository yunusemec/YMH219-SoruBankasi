using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Text;
using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.YapayZeka;

/// <summary>
/// ML.NET ile metin sınıflandırma. Bankadaki soruların metni girdi, konusu etiket
/// olarak verilir; model hangi kelimelerin hangi konuda geçtiğini öğrenir. Bilgisayarda
/// çalışır, internet ya da API anahtarı gerektirmez.
/// </summary>
public class KonuTahminci : IKonuTahminci
{
    /// <summary>Modele verilen tek örnek. ML.NET sütun adlarını bu property'lerden alır.</summary>
    private class Ornek
    {
        public string Metin { get; set; } = "";
        public int KonuId { get; set; }
    }

    /// <summary>Modelin çıktısı: her konu için bir olasılık.</summary>
    private class Cikti
    {
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    private readonly MLContext _ml = new(seed: 1); // sabit tohum: aynı veriyle hep aynı model
    private readonly List<Konu> _konular = new();
    private PredictionEngine<Ornek, Cikti>? _motor;

    public void Egit(IReadOnlyCollection<Soru> sorular)
    {
        // Etiketler ilk görüldükleri sırayla numaralanır; Score dizisinin sırası da budur
        _konular.Clear();
        _konular.AddRange(sorular.Select(s => s.Konu!).DistinctBy(k => k.Id));

        if (_konular.Count < 2)
            throw new IsKuraliIstisnasi("Konu önerisi için bankada en az iki farklı konudan soru olmalıdır.");

        IDataView veri = _ml.Data.LoadFromEnumerable(
            sorular.Select(s => new Ornek { Metin = MetinYardimcisi.KoklereIndir(s.Metin), KonuId = s.KonuId }));

        _motor?.Dispose(); // önceki eğitimden kalan model
        _motor = _ml.Model.CreatePredictionEngine<Ornek, Cikti>(HatOlustur().Fit(veri));
    }

    public List<KonuTahmini> TahminEt(string soruMetni, int adet = 3)
    {
        if (_motor is null)
            throw new IsKuraliIstisnasi("Yapay zeka modeli henüz eğitilmedi.");

        string metin = Denetim.BosOlamaz(soruMetni, "Soru metni");
        float[] olasiliklar = _motor.Predict(new Ornek { Metin = MetinYardimcisi.KoklereIndir(metin) }).Score;

        return _konular
            .Select((konu, i) => new KonuTahmini(konu.Id, konu.Ad, olasiliklar[i]))
            .OrderByDescending(t => t.Guven)
            .Take(adet)
            .ToList();
    }

    /// <summary>
    /// Üç adım: konu numarasını etikete çevir, metni kelime ağırlıklarına (TF-IDF)
    /// çevir, bu sayılardan konuyu öğrenen sınıflandırıcıyı ekle.
    /// </summary>
    private IEstimator<ITransformer> HatOlustur()
    {
        var metinAyari = new TextFeaturizingEstimator.Options
        {
            CharFeatureExtractor = null,
            WordFeatureExtractor = new WordBagEstimator.Options
            {
                NgramLength = 1,
                Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf
            }
        };

        return _ml.Transforms.Conversion.MapValueToKey("Etiket", nameof(Ornek.KonuId))
            .Append(_ml.Transforms.Text.FeaturizeText("Kelimeler", metinAyari, nameof(Ornek.Metin)))
            .Append(_ml.MulticlassClassification.Trainers.SdcaMaximumEntropy("Etiket", "Kelimeler"));
    }
}
