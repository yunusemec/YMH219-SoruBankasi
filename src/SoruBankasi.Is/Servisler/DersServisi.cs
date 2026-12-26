using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Is.Servisler;

/// <summary>Ders ve konu işlemlerinin kuralları.</summary>
public class DersServisi
{
    private readonly IDepo<Ders> _dersler;
    private readonly IDepo<Konu> _konular;
    private readonly IDepo<Soru> _sorular;

    public DersServisi(IDepo<Ders> dersler, IDepo<Konu> konular, IDepo<Soru> sorular)
    {
        _dersler = dersler;
        _konular = konular;
        _sorular = sorular;
    }

    public List<Ders> DersleriListele() => _dersler.Listele().OrderBy(d => d.Ad).ToList();

    public List<Konu> KonulariListele() => _konular.Listele().OrderBy(k => k.Ders?.Ad).ThenBy(k => k.Ad).ToList();

    public Ders DersEkle(string ad)
    {
        var ders = new Ders(ad);
        AyniAdYokMu(ders.Ad, _dersler.Listele().Select(d => d.Ad), "ders");
        _dersler.Ekle(ders);
        return ders;
    }

    public void DersAdiniDegistir(Ders ders, string yeniAd)
    {
        AyniAdYokMu(yeniAd, _dersler.Listele().Where(d => d.Id != ders.Id).Select(d => d.Ad), "ders");
        ders.Ad = yeniAd;
        _dersler.Guncelle(ders);
    }

    public void DersSil(Ders ders)
    {
        int konuSayisi = _konular.Listele().Count(k => k.DersId == ders.Id);
        if (konuSayisi > 0)
            throw new IsKuraliIstisnasi($"\"{ders.Ad}\" dersinde {konuSayisi} konu var. Önce konuları silin.");
        _dersler.Sil(ders.Id);
    }

    public Konu KonuEkle(Ders ders, string ad)
    {
        var konu = new Konu(ad, ders);
        AyniAdYokMu(konu.Ad, DersinKonuAdlari(ders.Id), "konu");
        _konular.Ekle(konu);
        return konu;
    }

    public void KonuAdiniDegistir(Konu konu, string yeniAd)
    {
        AyniAdYokMu(yeniAd, DersinKonuAdlari(konu.DersId, haricKonuId: konu.Id), "konu");
        konu.Ad = yeniAd;
        _konular.Guncelle(konu);
    }

    public void KonuSil(Konu konu)
    {
        int soruSayisi = _sorular.Listele().Count(s => s.KonuId == konu.Id);
        if (soruSayisi > 0)
            throw new IsKuraliIstisnasi($"\"{konu.Ad}\" konusunda {soruSayisi} soru var. Önce soruları silin ya da başka konuya taşıyın.");
        _konular.Sil(konu.Id);
    }

    private IEnumerable<string> DersinKonuAdlari(int dersId, int haricKonuId = 0)
        => _konular.Listele().Where(k => k.DersId == dersId && k.Id != haricKonuId).Select(k => k.Ad);

    private static void AyniAdYokMu(string ad, IEnumerable<string> mevcutAdlar, string tur)
    {
        string aranan = MetinYardimcisi.KarsilastirmaBicimi(ad);
        if (mevcutAdlar.Any(m => MetinYardimcisi.KarsilastirmaBicimi(m) == aranan))
            throw new DogrulamaIstisnasi($"\"{ad.Trim()}\" adında bir {tur} zaten var.");
    }
}
