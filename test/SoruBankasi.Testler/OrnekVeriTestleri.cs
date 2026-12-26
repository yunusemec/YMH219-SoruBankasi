using SoruBankasi.Is.Varliklar;
using SoruBankasi.Testler.Yardimcilar;

namespace SoruBankasi.Testler;

/// <summary>İlk çalıştırmada eklenen örnek soruların kendisi de kurallara uymalı.</summary>
public class OrnekVeriTestleri : IDisposable
{
    private readonly TestVeritabani _vt = new(ornekVeriEkle: true);

    public void Dispose() => _vt.Dispose();

    [Fact]
    public void OrnekSorular_GecerliVeKendiCevabiylaTamPuanAlir()
    {
        List<Soru> sorular = _vt.Sorular.Listele();

        Assert.All(sorular, s =>
        {
            s.Dogrula();
            Assert.Equal(s.Puan, s.Puanla(s.DogruCevap));
        });
        Assert.Equal(sorular.Count, sorular.Select(s => s.Metin).Distinct().Count());
        Assert.All(sorular.GroupBy(s => s.KonuId), konu => Assert.InRange(konu.Count(), 12, 13));
        Assert.Equal(11, sorular.Select(s => s.KonuId).Distinct().Count());
    }

    [Fact]
    public void DogruSecenekler_TekHarfeYigilmaz()
    {
        var harfler = _vt.Sorular.Listele().OfType<CoktanSecmeliSoru>()
            .Select(s => s.Secenekler.Single(x => x.DogruMu).Harf).ToList();

        foreach (char harf in "ABCD")
            Assert.InRange((double)harfler.Count(h => h == harf) / harfler.Count, 0.18, 0.32);
    }

    [Fact]
    public void OrnekSinav_HerKonudanBirSoruIcerir()
    {
        Sinav sinav = _vt.Sinavlar.Listele().Single();
        Assert.Equal((11, 110), (sinav.SoruSayisi, sinav.ToplamPuan));
        Assert.Equal(11, sinav.Sorular.Select(s => s.Soru!.KonuId).Distinct().Count());
        Assert.Equal(3, sinav.Sorular.Select(s => s.Soru!.TurAdi).Distinct().Count());
    }

    [Fact]
    public void Hazirla_IkinciKezCagrilincaVeriCogalmaz()
    {
        int once = _vt.Sorular.Listele().Count;
        _vt.Veritabani.Hazirla(ornekVeriEkle: true);
        Assert.Equal(once, _vt.Sorular.Listele().Count);
    }
}
