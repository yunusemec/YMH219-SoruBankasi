using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Bir ders ve içerdiği konular (composition).</summary>
public class Ders : Varlik
{
    private string _ad = "";
    private readonly List<Konu> _konular = new();

    private Ders() { } // EF Core kaydı okurken kullanır

    public Ders(string ad)
    {
        Ad = ad;
    }

    public string Ad
    {
        get => _ad;
        set => _ad = Denetim.BosOlamaz(value, "Ders adı");
    }

    public IReadOnlyList<Konu> Konular => _konular;

    public Konu KonuEkle(string konuAdi)
    {
        var konu = new Konu(konuAdi, this);
        _konular.Add(konu);
        return konu;
    }

    public override string ToString() => Ad;
}
