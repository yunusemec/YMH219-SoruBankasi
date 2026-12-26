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

    /// <summary>
    /// Tıklanan yere en yakın, id'si olan ögenin id'si (şablonda id="${Id}" gibi yazılır). Yazıya
    /// tıklanınca olay yazının kendi div'inden gelir, bu yüzden üstündeki ögelere de bakılır.
    /// </summary>
    public static string TiklananId(DxHtmlElementMouseEventArgs e)
    {
        DxHtmlElement? oge = e.Element;
        while (oge is not null && string.IsNullOrEmpty(oge.Id)) oge = oge.ParentElement;
        return oge?.Id ?? "";
    }

    private static string Oku(string dosya)
    {
        using Stream akis = typeof(Sablon).Assembly.GetManifestResourceStream($"SoruBankasi.Arayuz.Kaynaklar.Sablonlar.{dosya}")
            ?? throw new FileNotFoundException($"Şablon bulunamadı: {dosya}");
        using var okuyucu = new StreamReader(akis);
        return okuyucu.ReadToEnd();
    }
}
