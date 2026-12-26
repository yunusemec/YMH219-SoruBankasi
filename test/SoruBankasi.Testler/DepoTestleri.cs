using Microsoft.EntityFrameworkCore;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Testler.Yardimcilar;

namespace SoruBankasi.Testler;

/// <summary>Gerçek bir SQLite dosyası üzerinde kayıt, okuma, güncelleme ve silme.</summary>
public class DepoTestleri : IDisposable
{
    private readonly TestVeritabani _vt = new();

    public void Dispose() => _vt.Dispose();

    private static CoktanSecmeliSoru CoktanSecmeli(Konu konu, string metin = "Hangisi?")
    {
        var soru = new CoktanSecmeliSoru(metin, konu, Zorluk.Zor, 15);
        soru.SecenekEkle("bir");
        soru.SecenekEkle("iki", dogruMu: true);
        soru.SecenekEkle("üç");
        return soru;
    }

    [Fact]
    public void UcSoruTuru_KendiSinifiylaGeriOkunur()
    {
        Konu konu = _vt.KonuOlustur();
        _vt.Sorular.Ekle(CoktanSecmeli(konu));
        _vt.Sorular.Ekle(new DogruYanlisSoru("İfade", konu, false));
        _vt.Sorular.Ekle(new BoslukDoldurmaSoru("Boşluk", konu, "virtual"));

        List<Soru> sorular = _vt.Sorular.Listele();

        var coktan = Assert.IsType<CoktanSecmeliSoru>(sorular[0]);
        Assert.Equal(new[] { "A) bir", "B) iki", "C) üç" }, coktan.Secenekler.OrderBy(s => s.Sira).Select(s => s.ToString()));
        Assert.Equal((Zorluk.Zor, 15, "B) iki"), (coktan.Zorluk, coktan.Puan, coktan.DogruCevap));
        Assert.False(Assert.IsType<DogruYanlisSoru>(sorular[1]).IfadeDogruMu);
        Assert.Equal("virtual", Assert.IsType<BoslukDoldurmaSoru>(sorular[2]).BeklenenCevap);
        Assert.All(sorular, s => Assert.Equal(("Kalıtım", "NTP"), (s.Konu!.Ad, s.Konu.Ders!.Ad)));
    }

    [Fact]
    public void SoruEklemek_KonuyuVeDersiCogaltmaz()
    {
        Konu konu = _vt.KonuOlustur();
        _vt.Sorular.Ekle(new DogruYanlisSoru("Bir", konu, true));
        _vt.Sorular.Ekle(new DogruYanlisSoru("İki", _vt.Konular.Listele().Single(), true));

        Assert.Single(_vt.Dersler.Listele());
        Assert.Single(_vt.Konular.Listele());
        Assert.Equal(2, _vt.Sorular.Listele().Count);
    }

    [Fact]
    public void SoruGuncelleme_SecenekleriVeKonuyuYeniler()
    {
        Konu kalitim = _vt.KonuOlustur();
        _vt.Konular.Ekle(new Konu("Arayüz", kalitim.Ders!));
        Konu arayuz = _vt.Konular.Listele().Single(k => k.Ad == "Arayüz");
        _vt.Sorular.Ekle(CoktanSecmeli(kalitim));

        var soru = (CoktanSecmeliSoru)_vt.Sorular.Listele().Single();
        soru.Metin = "Yeni metin";
        soru.Puan = 20;
        soru.KonuDegistir(arayuz);
        soru.SecenekleriTemizle();
        soru.SecenekEkle("dört", dogruMu: true);
        soru.SecenekEkle("beş");
        _vt.Sorular.Guncelle(soru);

        var okunan = (CoktanSecmeliSoru)_vt.Sorular.Bul(soru.Id)!;
        Assert.Equal(("Yeni metin", 20, "Arayüz", "A) dört"), (okunan.Metin, okunan.Puan, okunan.Konu!.Ad, okunan.DogruCevap));
        Assert.Equal(2, okunan.Secenekler.Count);
        using var baglam = _vt.Veritabani.BaglamAc();
        Assert.Equal(2, baglam.Set<Secenek>().Count()); // eski seçenekler tabloda kalmadı
    }

    [Fact]
    public void Sinav_AyriListelerdenGelenSorularlaKaydedilir()
    {
        Konu konu = _vt.KonuOlustur();
        _vt.Sorular.Ekle(CoktanSecmeli(konu, "Birinci"));
        _vt.Sorular.Ekle(CoktanSecmeli(konu, "İkinci"));

        // Her Listele çağrısı aynı konunun ayrı bir kopyasını getirir; kayıt yine de çakışmamalı
        var sinav = new Sinav("Vize provası", 40);
        sinav.SoruEkle(_vt.Sorular.Listele()[0]);
        sinav.SoruEkle(_vt.Sorular.Listele()[1]);
        _vt.Sinavlar.Ekle(sinav);

        Sinav okunan = _vt.Sinavlar.Listele().Single();
        Assert.Equal(("Vize provası", 40, 2, 30), (okunan.Baslik, okunan.SureDakika, okunan.SoruSayisi, okunan.ToplamPuan));
        Assert.Equal(new[] { "Birinci", "İkinci" }, okunan.Sorular.OrderBy(s => s.Sira).Select(s => s.Soru!.Metin));
        Assert.Equal(DateTime.Today, okunan.OlusturmaTarihi.Date);
        Assert.Single(_vt.Konular.Listele());
    }

    [Fact]
    public void SinavGuncelleme_SorulariYeniler_OlusturmaTarihiniKorur()
    {
        Konu konu = _vt.KonuOlustur();
        foreach (string metin in new[] { "Bir", "İki", "Üç" }) _vt.Sorular.Ekle(CoktanSecmeli(konu, metin));
        List<Soru> sorular = _vt.Sorular.Listele();
        var sinav = new Sinav("Eski başlık", 10);
        sinav.SoruEkle(new[] { sorular[0], sorular[1] });
        _vt.Sinavlar.Ekle(sinav);
        DateTime olusturma = _vt.Sinavlar.Listele().Single().OlusturmaTarihi;

        // Birinci soru çıkar, ikinci başa geçer, üçüncü eklenir
        var yeniHali = new Sinav("Yeni başlık", 45) { Id = sinav.Id };
        yeniHali.SoruEkle(new[] { sorular[1], sorular[2] });
        _vt.Sinavlar.Guncelle(yeniHali);

        Sinav okunan = _vt.Sinavlar.Listele().Single();
        Assert.Equal(("Yeni başlık", 45, olusturma), (okunan.Baslik, okunan.SureDakika, okunan.OlusturmaTarihi));
        Assert.Equal(new[] { "İki", "Üç" }, okunan.Sorular.OrderBy(s => s.Sira).Select(s => s.Soru!.Metin));
        using var baglam = _vt.Veritabani.BaglamAc();
        Assert.Equal((2, 3), (baglam.Set<SinavSorusu>().Count(), baglam.Sorular.Count())); // eski satır kalmadı, soru silinmedi
    }

    [Fact]
    public void SinavSilinince_SonuclariSilinir_SorularKalir()
    {
        Konu konu = _vt.KonuOlustur();
        _vt.Sorular.Ekle(CoktanSecmeli(konu));
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(_vt.Sorular.Listele());
        _vt.Sinavlar.Ekle(sinav);

        Sinav kayitli = _vt.Sinavlar.Listele().Single();
        var sonuc = new SinavSonucu(kayitli, "Ayşe");
        sonuc.CevapEkle(kayitli.Sorular[0].Soru!, "B) iki");
        _vt.Sonuclar.Ekle(sonuc);

        SinavSonucu okunan = _vt.Sonuclar.Listele().Single();
        Assert.Equal(("Ayşe", "Deneme", 15.0, 100.0), (okunan.OgrenciAdi, okunan.Sinav!.Baslik, okunan.AlinanPuan, okunan.Not));
        VerilenCevap cevap = okunan.Cevaplar.Single();
        Assert.Equal(("B) iki", 15, 15.0), (cevap.Cevap, cevap.TamPuan, cevap.AlinanPuan));

        _vt.Sinavlar.Sil(kayitli.Id);

        Assert.Empty(_vt.Sinavlar.Listele());
        Assert.Empty(_vt.Sonuclar.Listele());
        Assert.Single(_vt.Sorular.Listele());
        using var baglam = _vt.Veritabani.BaglamAc();
        Assert.Equal(0, baglam.Set<VerilenCevap>().Count() + baglam.Set<SinavSorusu>().Count());
    }

    [Fact]
    public void SinavdaKullanilanSoruyu_VeritabaniDaSildirmez()
    {
        Konu konu = _vt.KonuOlustur();
        _vt.Sorular.Ekle(CoktanSecmeli(konu));
        Soru soru = _vt.Sorular.Listele().Single();
        var sinav = new Sinav("Deneme", 10);
        sinav.SoruEkle(soru);
        _vt.Sinavlar.Ekle(sinav);

        Assert.Throws<DbUpdateException>(() => _vt.Sorular.Sil(soru.Id));
    }

    [Fact]
    public void SoruSilinince_SecenekleriDeSilinir()
    {
        _vt.Sorular.Ekle(CoktanSecmeli(_vt.KonuOlustur()));
        _vt.Sorular.Sil(_vt.Sorular.Listele().Single().Id);

        Assert.Empty(_vt.Sorular.Listele());
        using var baglam = _vt.Veritabani.BaglamAc();
        Assert.Equal(0, baglam.Set<Secenek>().Count());
    }
}
