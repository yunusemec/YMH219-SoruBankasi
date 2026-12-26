using System.IO;
using DevExpress.Utils.Svg;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>Kaynaklar klasöründeki SVG simgeleri program dosyasının içinden okur.</summary>
internal static class Simge
{
    public static SvgImage Al(string ad)
    {
        using Stream akis = typeof(Simge).Assembly.GetManifestResourceStream($"SoruBankasi.Arayuz.Kaynaklar.{ad}.svg")
            ?? throw new FileNotFoundException($"Simge bulunamadı: {ad}");
        return SvgImage.FromStream(akis);
    }
}
