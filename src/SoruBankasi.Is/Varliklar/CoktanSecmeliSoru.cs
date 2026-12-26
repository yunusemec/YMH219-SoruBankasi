using SoruBankasi.Is.Istisnalar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>İki ile beş arasında seçeneği olan, tek doğru cevaplı soru. Cevap harfle verilir.</summary>
public class CoktanSecmeliSoru : Soru
{
    public const int EnAzSecenek = 2;
    public const int EnCokSecenek = 5;

    private readonly List<Secenek> _secenekler = new();

    private CoktanSecmeliSoru() { } // EF Core

    public CoktanSecmeliSoru(string metin, Konu konu, Zorluk zorluk = Zorluk.Orta, int puan = 10)
        : base(metin, konu, zorluk, puan) { }

    public IReadOnlyList<Secenek> Secenekler => _secenekler;

    public void SecenekEkle(string metin, bool dogruMu = false)
    {
        if (_secenekler.Count == EnCokSecenek)
            throw new DogrulamaIstisnasi($"En fazla {EnCokSecenek} seçenek eklenebilir.");
        _secenekler.Add(new Secenek(metin, dogruMu, _secenekler.Count));
    }

    public void SecenekleriTemizle() => _secenekler.Clear();

    public override string TurAdi => "Çoktan seçmeli";

    public override string DogruCevap => _secenekler.FirstOrDefault(s => s.DogruMu)?.ToString() ?? "";

    /// <summary>Cevap "B" ya da "B) seçenek metni" biçiminde olabilir.</summary>
    public override bool CevapDogruMu(string? cevap)
    {
        if (string.IsNullOrWhiteSpace(cevap)) return false;

        string verilen = cevap.Trim();
        if (verilen.Length > 1 && verilen[1] != ')') return false;

        char harf = char.ToUpperInvariant(verilen[0]);
        Secenek? secilen = _secenekler.FirstOrDefault(s => s.Harf == harf);
        return secilen is not null && secilen.DogruMu;
    }

    public override void Dogrula()
    {
        base.Dogrula();

        if (_secenekler.Count < EnAzSecenek)
            throw new DogrulamaIstisnasi($"En az {EnAzSecenek} seçenek girilmelidir.");
        if (_secenekler.Count(s => s.DogruMu) != 1)
            throw new DogrulamaIstisnasi("Tam olarak bir seçenek doğru olarak işaretlenmelidir.");

        int farkliMetin = _secenekler.Select(s => s.Metin).Distinct().Count();
        if (farkliMetin != _secenekler.Count)
            throw new DogrulamaIstisnasi("Aynı seçenek iki kez yazılamaz.");
    }
}
