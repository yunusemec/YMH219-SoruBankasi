namespace SoruBankasi.Is.Varliklar;

/// <summary>Öğrencinin tek bir soruya verdiği cevap ve aldığı puan.</summary>
public class VerilenCevap : Varlik
{
    private VerilenCevap() { } // EF Core

    public VerilenCevap(Soru soru, string? cevap, double alinanPuan)
    {
        Soru = soru;
        SoruId = soru.Id;
        Cevap = cevap?.Trim() ?? "";
        TamPuan = soru.Puan;
        AlinanPuan = alinanPuan;
    }

    public int SinavSonucuId { get; set; }
    public int SoruId { get; set; }
    public Soru? Soru { get; set; }
    public string Cevap { get; private set; } = "";

    public string CevapMetni => Cevap == "" ? "(boş)" : Cevap;

    /// <summary>
    /// Tablo buraya bağlanır. "Soru.DogruCevap" yoluna bağlanırsa DevExpress ilk satırın
    /// tipindeki property'yi bütün satırlarda kullanır, farklı soru türünde hata verir.
    /// </summary>
    public string? DogruCevap => Soru?.DogruCevap;

    /// <summary>Sorunun sınav anındaki puanı. Soru sonradan değişse de eski sonuç aynı kalır.</summary>
    public int TamPuan { get; private set; }
    public double AlinanPuan { get; private set; }
}
