using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>
/// Bütün soru türlerinin özet (abstract) atası. Ortak alanlar burada durur;
/// "bu cevap doğru mu?" sorusunu her alt sınıf kendisi yanıtlar.
/// </summary>
public abstract class Soru : Varlik
{
    public const int EnAzPuan = 1;
    public const int EnCokPuan = 100;

    private string _metin = "";
    private int _puan = 10;

    protected Soru() { } // EF Core

    protected Soru(string metin, Konu konu, Zorluk zorluk, int puan)
    {
        Metin = metin;
        Zorluk = zorluk;
        Puan = puan;
        KonuDegistir(konu);
    }

    public string Metin
    {
        get => _metin;
        set => _metin = Denetim.BosOlamaz(value, "Soru metni");
    }

    public int Puan
    {
        get => _puan;
        set => _puan = Denetim.AralikIcinde(value, EnAzPuan, EnCokPuan, "Puan");
    }

    public Zorluk Zorluk { get; set; } = Zorluk.Orta;

    public int KonuId { get; private set; }
    public Konu? Konu { get; private set; }

    public void KonuDegistir(Konu konu)
    {
        Konu = konu;
        KonuId = konu.Id;
    }

    /// <summary>Listede ve sınav kağıdında görünen tür adı.</summary>
    public abstract string TurAdi { get; }

    /// <summary>Cevap anahtarında görünen doğru cevap.</summary>
    public abstract string DogruCevap { get; }

    public abstract bool CevapDogruMu(string? cevap);

    /// <summary>Varsayılan puanlama: doğruysa tam puan, değilse sıfır. Alt sınıf değiştirebilir.</summary>
    public virtual double Puanla(string? cevap) => CevapDogruMu(cevap) ? Puan : 0;

    /// <summary>Kaydetmeden önce çağrılır. Alt sınıflar kendi kurallarını ekler.</summary>
    public virtual void Dogrula()
    {
        Denetim.BosOlamaz(Metin, "Soru metni");
        if (KonuId == 0 && Konu is null)
            throw new DogrulamaIstisnasi("Soru için bir konu seçilmelidir.");
    }

    public override string ToString() => $"[{TurAdi}] {Metin}";
}
