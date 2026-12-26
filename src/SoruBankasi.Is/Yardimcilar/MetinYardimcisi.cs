using System.Globalization;
using System.Text.RegularExpressions;

namespace SoruBankasi.Is.Yardimcilar;

/// <summary>Türkçe metin karşılaştırma ve benzerlik işlemleri.</summary>
public static class MetinYardimcisi
{
    private const int KokUzunlugu = 5;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Harf ve rakam öbekleri ile işaret öbeklerini ayrı ayrı yakalar: "x++;" -> "x", "++;"</summary>
    private static readonly Regex Parcalar = new(@"[\p{L}\p{N}]+|[^\s\p{L}\p{N}]+");

    /// <summary>Baştaki, sondaki ve aradaki fazla boşlukları atar, Türkçe kurallarla küçük harfe çevirir.</summary>
    public static string Sadelestir(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return "";
        string[] kelimeler = metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', kelimeler).ToLower(Turkce);
    }

    /// <summary>
    /// Elle yazılmış iki metni karşılaştırmak için. "OVERRIDE" Türkçe kurallarla "overrıde"
    /// olur; ı ile i aynı sayılmazsa "OVERRIDE" ile "override" farklı görünür.
    /// </summary>
    public static string KarsilastirmaBicimi(string? metin) => Sadelestir(metin).Replace('ı', 'i');

    /// <summary>
    /// Yapay zeka için metni kabaca köklerine indirir. Türkçe sondan eklemeli olduğundan
    /// "metodun", "metodu" ve "metodudur" kelimelerinin ilk beş harfi aynıdır: "metod".
    /// </summary>
    public static string KoklereIndir(string? metin)
    {
        IEnumerable<string> kokler = Parcalar.Matches(Sadelestir(metin))
            .Select(p => p.Value.Length > KokUzunlugu ? p.Value[..KokUzunlugu] : p.Value);
        return string.Join(' ', kokler);
    }

    /// <summary>
    /// İki metni birbirine çevirmek için gereken en az harf ekleme, silme ve
    /// değiştirme sayısı (Levenshtein). mesafe[i, j], a'nın ilk i harfi ile
    /// b'nin ilk j harfi arasındaki uzaklıktır.
    /// </summary>
    public static int DuzenlemeMesafesi(string a, string b)
    {
        int[,] mesafe = new int[a.Length + 1, b.Length + 1];

        for (int i = 0; i <= a.Length; i++) mesafe[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) mesafe[0, j] = j;

        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                int degistirme = a[i - 1] == b[j - 1] ? 0 : 1;
                int silme = mesafe[i - 1, j] + 1;
                int ekleme = mesafe[i, j - 1] + 1;
                int yerineKoyma = mesafe[i - 1, j - 1] + degistirme;
                mesafe[i, j] = Math.Min(Math.Min(silme, ekleme), yerineKoyma);
            }
        }

        return mesafe[a.Length, b.Length];
    }
}
