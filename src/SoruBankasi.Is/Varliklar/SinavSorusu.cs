namespace SoruBankasi.Is.Varliklar;

/// <summary>
/// Sınav ile soru arasındaki çoka çok ilişkinin ara sınıfı. Bir soru birçok
/// sınavda yer alabilir; Sira, sorunun o sınavdaki yerini tutar.
/// </summary>
public class SinavSorusu : Varlik
{
    private SinavSorusu() { } // EF Core

    public SinavSorusu(Soru soru, int sira)
    {
        Soru = soru;
        SoruId = soru.Id;
        Sira = sira;
    }

    public int SinavId { get; set; }
    public int SoruId { get; set; }
    public Soru? Soru { get; set; }
    public int Sira { get; set; }
}
