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
        AlinanPuan = alinanPuan;
    }

    public int SinavSonucuId { get; set; }
    public int SoruId { get; set; }
    public Soru? Soru { get; set; }
    public string Cevap { get; private set; } = "";
    public double AlinanPuan { get; private set; }
}
