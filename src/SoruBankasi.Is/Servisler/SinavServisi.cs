using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Is.Servisler;

/// <summary>Bir konudaki bütün cevapların başarı oranı (grafikte kullanılır).</summary>
public record KonuBasarisi(string Konu, double Yuzde, int CevapSayisi);

/// <summary>Sınav kaydetme, değerlendirme ve sonuç işlemleri.</summary>
public class SinavServisi
{
    private readonly IDepo<Sinav> _sinavlar;
    private readonly IDepo<SinavSonucu> _sonuclar;

    public SinavServisi(IDepo<Sinav> sinavlar, IDepo<SinavSonucu> sonuclar)
    {
        _sinavlar = sinavlar;
        _sonuclar = sonuclar;
    }

    public List<Sinav> Listele() => _sinavlar.Listele().OrderByDescending(s => s.OlusturmaTarihi).ToList();

    public List<SinavSonucu> SonuclariListele() => _sonuclar.Listele().OrderByDescending(s => s.Tarih).ToList();

    /// <summary>Yeni sınavı ekler, var olanı günceller.</summary>
    public void Kaydet(Sinav sinav)
    {
        sinav.Dogrula();

        if (sinav.Id == 0)
        {
            _sinavlar.Ekle(sinav);
            return;
        }
        DuzenlemeyiDenetle(sinav);
        _sinavlar.Guncelle(sinav);
    }

    /// <summary>Çözülmüş sınavın soruları değişirse eski notların karşılığı kalmaz, o yüzden düzenlenemez.</summary>
    public void DuzenlemeyiDenetle(Sinav sinav)
    {
        int sonucSayisi = SonucSayisi(sinav);
        if (sonucSayisi > 0)
            throw new IsKuraliIstisnasi($"\"{sinav.Baslik}\" sınavının {sonucSayisi} sonucu var. Çözülmüş sınav düzenlenemez.");
    }

    /// <summary>Sınavı siler; o sınava ait sonuçlar da silinir.</summary>
    public void Sil(Sinav sinav) => _sinavlar.Sil(sinav.Id);

    public void SonucSil(SinavSonucu sonuc) => _sonuclar.Sil(sonuc.Id);

    public int SonucSayisi(Sinav sinav) => _sonuclar.Listele().Count(s => s.SinavId == sinav.Id);

    /// <summary>
    /// Cevapları puanlar ve sonucu kaydeder. cevaplar sözlüğünde anahtar soru
    /// numarası (SoruId), değer öğrencinin cevabıdır; boş bırakılan soru sıfır alır.
    /// </summary>
    public SinavSonucu Degerlendir(Sinav sinav, string ogrenciAdi, IReadOnlyDictionary<int, string> cevaplar)
    {
        var sonuc = new SinavSonucu(sinav, ogrenciAdi);

        foreach (SinavSorusu sinavSorusu in sinav.Sorular)
        {
            cevaplar.TryGetValue(sinavSorusu.SoruId, out string? cevap);
            sonuc.CevapEkle(sinavSorusu.Soru!, cevap);
        }

        _sonuclar.Ekle(sonuc);
        return sonuc;
    }

    /// <summary>Verilen sonuçlardaki cevapları konuya göre gruplayıp başarı yüzdesini bulur.</summary>
    public static List<KonuBasarisi> KonuBasarilari(IEnumerable<SinavSonucu> sonuclar)
    {
        var toplamlar = new Dictionary<string, (double Alinan, int Tam, int Adet)>();

        foreach (VerilenCevap cevap in sonuclar.SelectMany(s => s.Cevaplar))
        {
            string konu = cevap.Soru?.Konu?.Ad ?? "Konusuz";

            toplamlar.TryGetValue(konu, out var t);
            toplamlar[konu] = (t.Alinan + cevap.AlinanPuan, t.Tam + cevap.TamPuan, t.Adet + 1);
        }

        return toplamlar
            .Select(p => new KonuBasarisi(p.Key, Math.Round(100 * p.Value.Alinan / p.Value.Tam, 1), p.Value.Adet))
            .OrderBy(b => b.Yuzde)
            .ToList();
    }
}
