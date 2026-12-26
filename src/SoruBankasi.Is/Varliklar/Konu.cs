using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Bir derse bağlı konu. Her soru tek bir konuya aittir.</summary>
public class Konu : Varlik
{
    private string _ad = "";

    private Konu() { } // EF Core

    public Konu(string ad, Ders ders)
    {
        Ad = ad;
        Ders = ders;
        DersId = ders.Id;
    }

    public string Ad
    {
        get => _ad;
        set => _ad = Denetim.BosOlamaz(value, "Konu adı");
    }

    public int DersId { get; set; }
    public Ders? Ders { get; set; }

    public string DersAdi => Ders?.Ad ?? "";

    public override string ToString() => Ad;
}
