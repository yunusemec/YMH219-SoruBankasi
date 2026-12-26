using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Çoktan seçmeli bir sorunun tek seçeneği.</summary>
public class Secenek : Varlik
{
    private string _metin = "";

    private Secenek() { } // EF Core

    public Secenek(string metin, bool dogruMu, int sira)
    {
        Metin = metin;
        DogruMu = dogruMu;
        Sira = sira;
    }

    public string Metin
    {
        get => _metin;
        set => _metin = Denetim.BosOlamaz(value, "Seçenek metni");
    }

    public bool DogruMu { get; set; }

    /// <summary>0'dan başlar; 0 = A, 1 = B...</summary>
    public int Sira { get; set; }

    public int SoruId { get; set; }

    public char Harf => (char)('A' + Sira);

    public override string ToString() => $"{Harf}) {Metin}";
}
