using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Servisler;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Testler.Yardimcilar;

namespace SoruBankasi.Testler;

/// <summary>İş kuralları: bellekte duran sahte depolarla, veritabanı olmadan.</summary>
public class ServisTestleri
{
    private readonly BellekDeposu<Ders> _dersler = new();
    private readonly BellekDeposu<Konu> _konular = new();
    private readonly BellekDeposu<Soru> _sorular = new();
    private readonly BellekDeposu<Sinav> _sinavlar = new();
    private readonly BellekDeposu<SinavSonucu> _sonuclar = new();

    private readonly DersServisi _dersServisi;
    private readonly SoruServisi _soruServisi;
    private readonly SinavServisi _sinavServisi;

    public ServisTestleri()
    {
        _dersServisi = new DersServisi(_dersler, _konular, _sorular);
        _soruServisi = new SoruServisi(_sorular, _sinavlar, new Random(1));
        _sinavServisi = new SinavServisi(_sinavlar, _sonuclar);
    }

    private Konu KonuHazirla(string ad = "Kalıtım")
    {
        Ders ders = _dersler.Listele().FirstOrDefault() ?? _dersServisi.DersEkle("NTP");
        return _dersServisi.KonuEkle(ders, ad);
    }

    private void SoruHazirla(Konu konu, int adet, Zorluk zorluk = Zorluk.Orta)
    {
        for (int i = 0; i < adet; i++)
            _soruServisi.Kaydet(new DogruYanlisSoru($"{konu.Ad} {zorluk} {i}", konu, true, zorluk));
    }

    [Fact]
    public void AyniAdliDersVeKonuEklenemez()
    {
        Konu konu = KonuHazirla();
        Assert.Throws<DogrulamaIstisnasi>(() => _dersServisi.DersEkle(" ntp "));
        Assert.Throws<DogrulamaIstisnasi>(() => _dersServisi.KonuEkle(konu.Ders!, "KALITIM"));

        _dersServisi.KonuEkle(konu.Ders!, "LINQ"); // Türkçe küçültmede "lınq" olur
        Assert.Throws<DogrulamaIstisnasi>(() => _dersServisi.KonuEkle(konu.Ders!, "linq"));
        Assert.Throws<DogrulamaIstisnasi>(() => _dersServisi.KonuAdiniDegistir(konu, "linq"));
    }

    [Fact]
    public void KendiAdiylaYenidenAdlandirmakSerbest()
    {
        Konu konu = KonuHazirla();
        _dersServisi.KonuAdiniDegistir(konu, "kalıtım");
        Assert.Equal("kalıtım", konu.Ad);
    }

    [Fact]
    public void DoluDersVeKonuSilinemez()
    {
        Konu konu = KonuHazirla();
        SoruHazirla(konu, 1);
        Assert.Throws<IsKuraliIstisnasi>(() => _dersServisi.KonuSil(konu));
        Assert.Throws<IsKuraliIstisnasi>(() => _dersServisi.DersSil(konu.Ders!));

        _soruServisi.Sil(_sorular.Listele().Single());
        _dersServisi.KonuSil(konu);
        _dersServisi.DersSil(konu.Ders!);
        Assert.Empty(_dersler.Listele());
    }

    [Fact]
    public void KuralaUymayanSoruKaydedilmez()
    {
        var soru = new CoktanSecmeliSoru("Seçeneksiz", KonuHazirla());
        Assert.Throws<DogrulamaIstisnasi>(() => _soruServisi.Kaydet(soru));
        Assert.Empty(_sorular.Listele());
    }

    [Fact]
    public void SinavdaKullanilanSoruSilinemez()
    {
        SoruHazirla(KonuHazirla(), 1);
        Soru soru = _sorular.Listele().Single();
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(soru);
        _sinavServisi.Kaydet(sinav);

        var hata = Assert.Throws<IsKuraliIstisnasi>(() => _soruServisi.Sil(soru));
        Assert.Contains("Deneme", hata.Message);
    }

    [Fact]
    public void RastgeleSec_OlcutlereUyarVeTekrarEtmez()
    {
        Konu kalitim = KonuHazirla(), arayuz = KonuHazirla("Arayüz"), diger = KonuHazirla("Diğer");
        SoruHazirla(kalitim, 5, Zorluk.Zor);
        SoruHazirla(arayuz, 5, Zorluk.Zor);
        SoruHazirla(arayuz, 5, Zorluk.Kolay);
        SoruHazirla(diger, 5, Zorluk.Zor);

        List<Soru> secilen = _soruServisi.RastgeleSec(new[] { kalitim.Id, arayuz.Id }, 8, Zorluk.Zor);

        Assert.Equal(8, secilen.Select(s => s.Id).Distinct().Count());
        Assert.All(secilen, s => Assert.Equal(Zorluk.Zor, s.Zorluk));
        Assert.DoesNotContain(secilen, s => s.KonuId == diger.Id);
    }

    [Fact]
    public void RastgeleSec_YeterliSoruYoksaKacTaneOldugunuSoyler()
    {
        Konu konu = KonuHazirla();
        SoruHazirla(konu, 3);
        var hata = Assert.Throws<IsKuraliIstisnasi>(() => _soruServisi.RastgeleSec(new[] { konu.Id }, 4));
        Assert.Contains("3 soru var", hata.Message);
    }

    [Fact]
    public void RastgeleSec_HerSoruyaEsitSansVerir()
    {
        Konu konu = KonuHazirla();
        SoruHazirla(konu, 5);
        var sayac = new Dictionary<int, int>();

        for (int i = 0; i < 5000; i++)
        {
            int ilk = _soruServisi.RastgeleSec(new[] { konu.Id }, 1)[0].Id;
            sayac[ilk] = sayac.GetValueOrDefault(ilk) + 1;
        }

        Assert.Equal(5, sayac.Count);
        Assert.All(sayac.Values, adet => Assert.InRange(adet, 850, 1150)); // beklenen 1000
    }

    [Fact]
    public void BosSinavKaydedilemez()
        => Assert.Throws<DogrulamaIstisnasi>(() => _sinavServisi.Kaydet(new Sinav("Boş", 10)));

    [Fact]
    public void CozulmusSinavDuzenlenemez()
    {
        SoruHazirla(KonuHazirla(), 2);
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(_sorular.Listele()[0]);
        _sinavServisi.Kaydet(sinav);

        sinav.SoruEkle(_sorular.Listele()[1]);
        _sinavServisi.Kaydet(sinav); // daha çözülmedi, değişebilir
        Assert.Single(_sinavServisi.Listele()); // ikinci kayıt yeni sınav açmadı

        _sinavServisi.Degerlendir(sinav, "Yunus", new Dictionary<int, string>());
        Assert.Throws<IsKuraliIstisnasi>(() => _sinavServisi.Kaydet(sinav));
    }

    [Fact]
    public void Degerlendir_PuanlarToplarVeKonuyaGoreOzetler()
    {
        Konu kalitim = KonuHazirla(), arayuz = KonuHazirla("Arayüz");
        _soruServisi.Kaydet(new BoslukDoldurmaSoru("1", kalitim, "override", puan: 10));
        _soruServisi.Kaydet(new DogruYanlisSoru("2", kalitim, true, puan: 10));
        _soruServisi.Kaydet(new DogruYanlisSoru("3", arayuz, false, puan: 20));
        var sinav = new Sinav("Karışık", 20);
        sinav.SoruEkle(_sorular.Listele());
        _sinavServisi.Kaydet(sinav);

        List<Soru> s = _sorular.Listele();
        var cevaplar = new Dictionary<int, string> { [s[0].Id] = "overide", [s[2].Id] = "Yanlış" }; // 2. soru boş
        SinavSonucu sonuc = _sinavServisi.Degerlendir(sinav, " Yunus ", cevaplar);

        Assert.Equal(("Yunus", 25.0, 40, 62.5), (sonuc.OgrenciAdi, sonuc.AlinanPuan, sonuc.ToplamPuan, sonuc.Not));
        Assert.Equal(3, sonuc.Cevaplar.Count);
        Assert.Single(_sonuclar.Listele());

        List<KonuBasarisi> basari = SinavServisi.KonuBasarilari(_sinavServisi.SonuclariListele());
        Assert.Equal(new[] { new KonuBasarisi("Kalıtım", 25, 2), new KonuBasarisi("Arayüz", 100, 1) }, basari);
    }

    [Fact]
    public void SorununPuaniSonradanDegisirseEskiSonucDegismez()
    {
        _soruServisi.Kaydet(new DogruYanlisSoru("Soru", KonuHazirla(), true, puan: 10));
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(_sorular.Listele());
        _sinavServisi.Kaydet(sinav);

        Soru soru = _sorular.Listele()[0];
        _sinavServisi.Degerlendir(sinav, "Yunus", new Dictionary<int, string> { [soru.Id] = "Doğru" });
        soru.Puan = 5;
        _soruServisi.Kaydet(soru);

        List<SinavSonucu> sonuclar = _sinavServisi.SonuclariListele();
        Assert.Equal((10.0, 100.0), (sonuclar[0].AlinanPuan, sonuclar[0].Not));
        Assert.Equal(100, SinavServisi.KonuBasarilari(sonuclar)[0].Yuzde);
    }

    [Fact]
    public void AyniSoruSinavaIkiKezEklenemez()
    {
        SoruHazirla(KonuHazirla(), 1);
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(_sorular.Listele());
        Assert.Throws<DogrulamaIstisnasi>(() => sinav.SoruEkle(_sorular.Listele()));
    }
}
