using SoruBankasi.Is.Yardimcilar;

namespace SoruBankasi.Testler;

public class MetinYardimcisiTestleri
{
    [Theory]
    [InlineData("  Kalıtım   ve  MİRAS ", "kalıtım ve miras")]
    [InlineData(null, "")]
    [InlineData("   ", "")]
    public void Sadelestir_BosluklariVeHarfleriDuzeltir(string? metin, string beklenen)
        => Assert.Equal(beklenen, MetinYardimcisi.Sadelestir(metin));

    [Theory]
    [InlineData("kitap", "kitap", 0)]
    [InlineData("kitap", "kitab", 1)]
    [InlineData("kitap", "kitp", 1)]
    [InlineData("kitap", "ktiap", 2)]
    [InlineData("", "abc", 3)]
    public void DuzenlemeMesafesi_EnAzIslemSayisidir(string a, string b, int beklenen)
        => Assert.Equal(beklenen, MetinYardimcisi.DuzenlemeMesafesi(a, b));

    [Fact]
    public void KoklereIndir_EkleriVeIsaretleriAyirir()
        => Assert.Equal("metod metod x ++; sınıf", MetinYardimcisi.KoklereIndir("Metodun metodudur x++; sınıftan"));
}
