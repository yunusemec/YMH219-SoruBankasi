using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Testler;

public class SoruTestleri
{
    private static readonly Konu Konu = new Ders("NTP").KonuEkle("Kalıtım");

    private static CoktanSecmeliSoru CoktanSecmeli()
    {
        var soru = new CoktanSecmeliSoru("Soru?", Konu, puan: 10);
        soru.SecenekEkle("birinci");
        soru.SecenekEkle("ikinci", dogruMu: true);
        soru.SecenekEkle("üçüncü");
        return soru;
    }

    [Theory]
    [InlineData("B", 10)]
    [InlineData("b", 10)]
    [InlineData("B) ikinci", 10)]
    [InlineData("A", 0)]
    [InlineData("Bilmiyorum", 0)]
    [InlineData("E", 0)]
    [InlineData("", 0)]
    [InlineData(null, 0)]
    public void CoktanSecmeli_HarfeGorePuanlar(string? cevap, double beklenen)
        => Assert.Equal(beklenen, CoktanSecmeli().Puanla(cevap));

    [Theory]
    [InlineData(true, "Doğru", 5)]
    [InlineData(true, "Yanlış", 0)]
    [InlineData(false, "YANLIŞ", 5)]
    [InlineData(false, null, 0)]
    public void DogruYanlis_IfadeyeGorePuanlar(bool ifadeDogruMu, string? cevap, double beklenen)
        => Assert.Equal(beklenen, new DogruYanlisSoru("İfade", Konu, ifadeDogruMu).Puanla(cevap));

    [Theory]
    [InlineData("override", 10)]
    [InlineData("  OVERRIDE ", 10)] // Türkçe küçültmede I -> ı olur, yazım hatası sayılmamalı
    [InlineData("overide", 5)]
    [InlineData("virtual", 0)]
    [InlineData("", 0)]
    public void BoslukDoldurma_TekHarfHatasinaYarimPuanVerir(string cevap, double beklenen)
        => Assert.Equal(beklenen, new BoslukDoldurmaSoru("Soru", Konu, "override").Puanla(cevap));

    [Fact]
    public void BoslukDoldurma_KisaCevaptaYarimPuanYok()
        => Assert.Equal(0, new BoslukDoldurmaSoru("Soru", Konu, "ref").Puanla("def"));

    [Fact]
    public void Puanla_AtaTurdenCagrilincaAltSinifinMetoduCalisir()
    {
        Soru[] sorular =
        {
            CoktanSecmeli(),
            new DogruYanlisSoru("İfade", Konu, true),
            new BoslukDoldurmaSoru("Soru", Konu, "abstract")
        };
        string[] cevaplar = { "B", "Doğru", "abstrac" };

        double toplam = 0;
        for (int i = 0; i < sorular.Length; i++) toplam += sorular[i].Puanla(cevaplar[i]);

        Assert.Equal(10 + 5 + 5, toplam);
    }

    [Fact]
    public void Dogrula_TekDogruSecenekIster()
    {
        var soru = new CoktanSecmeliSoru("Soru?", Konu);
        soru.SecenekEkle("a");
        Assert.Throws<DogrulamaIstisnasi>(soru.Dogrula); // tek seçenek

        soru.SecenekEkle("b");
        Assert.Throws<DogrulamaIstisnasi>(soru.Dogrula); // doğru seçenek yok

        soru.SecenekEkle("c", dogruMu: true);
        soru.Dogrula();

        soru.SecenekEkle("d", dogruMu: true);
        Assert.Throws<DogrulamaIstisnasi>(soru.Dogrula); // iki doğru seçenek
    }

    [Fact]
    public void Dogrula_AyniSecenegiKabulEtmez()
    {
        var soru = new CoktanSecmeliSoru("Soru?", Konu);
        soru.SecenekEkle("aynı", dogruMu: true);
        soru.SecenekEkle("aynı");
        Assert.Throws<DogrulamaIstisnasi>(soru.Dogrula);
    }

    [Fact]
    public void SecenekEkle_BesiGecemez()
    {
        var soru = new CoktanSecmeliSoru("Soru?", Konu);
        for (int i = 0; i < 5; i++) soru.SecenekEkle($"seçenek {i}");
        Assert.Throws<DogrulamaIstisnasi>(() => soru.SecenekEkle("altıncı"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Puan_AralikDisiysaIstisnaFirlatir(int puan)
        => Assert.Throws<DogrulamaIstisnasi>(() => new DogruYanlisSoru("İfade", Konu, true, puan: puan));

    [Fact]
    public void Metin_BosOlamaz()
        => Assert.Throws<DogrulamaIstisnasi>(() => new DogruYanlisSoru("   ", Konu, true));
}
