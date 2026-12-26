using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Verilen ifadenin doğru mu yanlış mı olduğunu soran soru.</summary>
public class DogruYanlisSoru : Soru
{
    public const string Dogru = "Doğru";
    public const string Yanlis = "Yanlış";

    private DogruYanlisSoru() { } // EF Core

    public DogruYanlisSoru(string metin, Konu konu, bool ifadeDogruMu, Zorluk zorluk = Zorluk.Kolay, int puan = 5)
        : base(metin, konu, zorluk, puan)
    {
        IfadeDogruMu = ifadeDogruMu;
    }

    public bool IfadeDogruMu { get; set; }

    public override string TurAdi => "Doğru / Yanlış";

    public override string DogruCevap => IfadeDogruMu ? Dogru : Yanlis;

    public override bool CevapDogruMu(string? cevap)
        => MetinYardimcisi.Sadelestir(cevap) == MetinYardimcisi.Sadelestir(DogruCevap);
}
