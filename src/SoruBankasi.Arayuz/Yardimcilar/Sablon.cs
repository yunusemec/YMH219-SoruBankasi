using System.IO;
using DevExpress.Utils.Html;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>
/// DevExpress'in HTML şablon özelliği için Kaynaklar/Sablonlar klasöründeki dosyaları okur.
/// Şablondaki ${Metin} gibi yerlere, denetime verilen nesnenin aynı adlı property'si yazılır.
/// </summary>
internal static class Sablon
{
    private static readonly string Stil = Oku("ortak.css");

    public static void Yukle(HtmlTemplate hedef, string ad) => hedef.Set(Oku($"{ad}.html"), Stil);

    private static string Oku(string dosya)
    {
        using Stream akis = typeof(Sablon).Assembly.GetManifestResourceStream($"SoruBankasi.Arayuz.Kaynaklar.Sablonlar.{dosya}")
            ?? throw new FileNotFoundException($"Şablon bulunamadı: {dosya}");
        using var okuyucu = new StreamReader(akis);
        return okuyucu.ReadToEnd();
    }
}
