using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Is.YapayZeka;
using SoruBankasi.Testler.Yardimcilar;
using Xunit.Abstractions;

namespace SoruBankasi.Testler;

public class KonuTahminciTestleri : IDisposable
{
    private readonly TestVeritabani _vt = new(ornekVeriEkle: true);
    private readonly ITestOutputHelper _cikti;

    public KonuTahminciTestleri(ITestOutputHelper cikti) => _cikti = cikti;

    public void Dispose() => _vt.Dispose();

    [Theory]
    [InlineData("Türemiş sınıf, temel sınıfın sanal metodunu nasıl ezer?", "Kalıtım ve çok biçimlilik")]
    [InlineData("try içinde oluşan hatayı hangi catch bloğu yakalar?", "İstisna yönetimi")]
    [InlineData("Substring metodu metnin hangi parçasını döndürür?", "String işlemleri")]
    public void BankadaOlmayanSorununKonusunuOnerir(string metin, string beklenenKonu)
    {
        var tahminci = new KonuTahminci();
        tahminci.Egit(_vt.Sorular.Listele());

        var oneriler = tahminci.TahminEt(metin);

        Assert.Equal(3, oneriler.Count);
        Assert.Contains(oneriler, o => o.KonuAdi == beklenenKonu);
        Assert.Equal(oneriler.OrderByDescending(o => o.Guven), oneriler);
        Assert.All(oneriler, o => Assert.InRange(o.Guven, 0, 1));
    }

    /// <summary>
    /// Beş parçalı çapraz doğrulama: her turda soruların beşte biri saklanır, model
    /// kalanlarla eğitilir ve hiç görmediği bu sorularda sınanır.
    /// </summary>
    [Fact]
    public void CaprazDogrulama()
    {
        const int parca = 5;
        var rastgele = new Random(1);
        List<Soru> sorular = _vt.Sorular.Listele().OrderBy(_ => rastgele.Next()).ToList();
        int ilkTahmin = 0, ilkUcte = 0;

        for (int p = 0; p < parca; p++)
        {
            var tahminci = new KonuTahminci();
            tahminci.Egit(sorular.Where((_, i) => i % parca != p).ToList());

            foreach (Soru soru in sorular.Where((_, i) => i % parca == p))
            {
                var konular = tahminci.TahminEt(soru.Metin).Select(t => t.KonuId).ToList();
                if (konular[0] == soru.KonuId) ilkTahmin++;
                if (konular.Contains(soru.KonuId)) ilkUcte++;
            }
        }

        double ilk = (double)ilkTahmin / sorular.Count, uc = (double)ilkUcte / sorular.Count;
        _cikti.WriteLine($"{sorular.Count} soru, 11 konu: ilk tahmin %{100 * ilk:F0}, ilk üç öneri %{100 * uc:F0}");
        Assert.True(ilk > 0.5, $"İlk tahmin doğruluğu düşük: {ilk:P0}");
        Assert.True(uc > 0.75, $"İlk üç öneri doğruluğu düşük: {uc:P0}");
    }

    [Fact]
    public void TekKonuylaEgitilemez()
    {
        Konu konu = new Ders("NTP").KonuEkle("Kalıtım");
        Soru[] sorular = { new DogruYanlisSoru("Bir", konu, true) };
        Assert.Throws<IsKuraliIstisnasi>(() => new KonuTahminci().Egit(sorular));
    }

    [Fact]
    public void EgitilmedenTahminYapamaz()
        => Assert.Throws<IsKuraliIstisnasi>(() => new KonuTahminci().TahminEt("Soru"));
}
