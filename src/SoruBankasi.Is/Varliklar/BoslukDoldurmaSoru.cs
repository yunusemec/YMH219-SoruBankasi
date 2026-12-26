using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>
/// Cevabı yazıyla verilen soru. Büyük küçük harf fark etmez. Tek harflik yazım
/// hatasına yarım puan verdiği için ortak puanlama metodunu ezer (override).
/// </summary>
public class BoslukDoldurmaSoru : Soru
{
    /// <summary>Çok kısa cevaplarda tek harf anlamı değiştirir ("ref" / "def"), o yüzden yarım puan verilmez.</summary>
    private const int YarimPuanIcinEnAzUzunluk = 5;

    private string _beklenenCevap = "";

    private BoslukDoldurmaSoru() { } // EF Core

    public BoslukDoldurmaSoru(string metin, Konu konu, string beklenenCevap, Zorluk zorluk = Zorluk.Orta, int puan = 10)
        : base(metin, konu, zorluk, puan)
    {
        BeklenenCevap = beklenenCevap;
    }

    public string BeklenenCevap
    {
        get => _beklenenCevap;
        set => _beklenenCevap = Denetim.BosOlamaz(value, "Beklenen cevap");
    }

    public override string TurAdi => "Boşluk doldurma";

    public override string DogruCevap => BeklenenCevap;

    public override bool CevapDogruMu(string? cevap)
        => MetinYardimcisi.KarsilastirmaBicimi(cevap) == MetinYardimcisi.KarsilastirmaBicimi(BeklenenCevap);

    public override double Puanla(string? cevap)
    {
        if (CevapDogruMu(cevap)) return Puan;
        return TekHarfHatasiMi(cevap) ? Puan / 2.0 : 0;
    }

    private bool TekHarfHatasiMi(string? cevap)
    {
        string verilen = MetinYardimcisi.KarsilastirmaBicimi(cevap);
        string beklenen = MetinYardimcisi.KarsilastirmaBicimi(BeklenenCevap);

        if (beklenen.Length < YarimPuanIcinEnAzUzunluk || verilen.Length == 0) return false;
        return MetinYardimcisi.DuzenlemeMesafesi(verilen, beklenen) == 1;
    }

    public override void Dogrula()
    {
        base.Dogrula();
        Denetim.BosOlamaz(BeklenenCevap, "Beklenen cevap");
    }
}
