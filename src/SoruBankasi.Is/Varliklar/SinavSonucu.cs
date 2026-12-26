using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Varliklar;

/// <summary>Bir öğrencinin bir sınavdan aldığı sonuç ve verdiği cevaplar.</summary>
public class SinavSonucu : Varlik
{
    private string _ogrenciAdi = "";
    private readonly List<VerilenCevap> _cevaplar = new();

    private SinavSonucu() { } // EF Core

    public SinavSonucu(Sinav sinav, string ogrenciAdi)
    {
        Sinav = sinav;
        SinavId = sinav.Id;
        OgrenciAdi = ogrenciAdi;
        ToplamPuan = sinav.ToplamPuan;
        Tarih = DateTime.Now;
    }

    public int SinavId { get; set; }
    public Sinav? Sinav { get; set; }

    public string OgrenciAdi
    {
        get => _ogrenciAdi;
        set => _ogrenciAdi = Denetim.BosOlamaz(value, "Öğrenci adı");
    }

    public DateTime Tarih { get; private set; }

    public int ToplamPuan { get; private set; }
    public double AlinanPuan { get; private set; }

    /// <summary>100 üzerinden not.</summary>
    public double Not => ToplamPuan == 0 ? 0 : Math.Round(100 * AlinanPuan / ToplamPuan, 1);

    public IReadOnlyList<VerilenCevap> Cevaplar => _cevaplar;

    public void CevapEkle(Soru soru, string? cevap)
    {
        // Hangi alt sınıfın Puanla metodunun çalışacağına çalışma anında karar verilir (çok biçimlilik)
        double puan = soru.Puanla(cevap);
        _cevaplar.Add(new VerilenCevap(soru, cevap, puan));
        AlinanPuan += puan;
    }
}
