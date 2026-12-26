using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Soru bankasından seçilmiş, sıralı sorulardan oluşan sınav.</summary>
public class Sinav : Varlik
{
    private string _baslik = "";
    private int _sureDakika = 30;
    private readonly List<SinavSorusu> _sorular = new();

    private Sinav() { } // EF Core

    public Sinav(string baslik, int sureDakika)
    {
        Baslik = baslik;
        SureDakika = sureDakika;
        OlusturmaTarihi = DateTime.Now;
    }

    public string Baslik
    {
        get => _baslik;
        set => _baslik = Denetim.BosOlamaz(value, "Sınav başlığı");
    }

    public int SureDakika
    {
        get => _sureDakika;
        set => _sureDakika = Denetim.AralikIcinde(value, 1, 300, "Süre (dakika)");
    }

    public DateTime OlusturmaTarihi { get; private set; }

    public IReadOnlyList<SinavSorusu> Sorular => _sorular;

    public int SoruSayisi => _sorular.Count;

    public int ToplamPuan => _sorular.Sum(s => s.Soru?.Puan ?? 0);

    public void SoruEkle(Soru soru)
    {
        if (_sorular.Any(s => s.SoruId == soru.Id))
            throw new DogrulamaIstisnasi("Bu soru sınavda zaten var.");
        _sorular.Add(new SinavSorusu(soru, _sorular.Count + 1));
    }

    // Aynı isim, farklı parametre: birden çok soruyu tek seferde ekler (overloading)
    public void SoruEkle(IEnumerable<Soru> sorular)
    {
        foreach (Soru soru in sorular) SoruEkle(soru);
    }

    public void SorulariTemizle() => _sorular.Clear();

    public void Dogrula()
    {
        if (_sorular.Count == 0)
            throw new DogrulamaIstisnasi("Sınavda en az bir soru olmalıdır.");
    }

    public override string ToString() => $"{Baslik} ({SoruSayisi} soru, {ToplamPuan} puan)";
}
