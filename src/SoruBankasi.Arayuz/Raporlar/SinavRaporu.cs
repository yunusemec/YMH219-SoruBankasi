using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Raporlar;

/// <summary>
/// Sınav kağıdı ile cevap anahtarının ortak sayfa düzeni: başlık, sınav bilgisi ve
/// sayfa numarası. Türeyen raporlar kendi üst bilgisini ve soru satırlarını ekler.
/// </summary>
public abstract class SinavRaporu : XtraReport
{
    /// <summary>A4 genişliği (827) eksi iki kenar boşluğu. Birim: inçin yüzde biri.</summary>
    protected const float Genislik = 687;

    protected SinavRaporu(Sinav sinav, string baslik)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(70, 70, 100, 60);
        Font = new DXFont("Segoe UI", 10);

        UstBilgi = new ReportHeaderBand { HeightF = 70 };
        XRLabel buyukBaslik = Etiket(baslik, 0, 0, Genislik, 30, new DXFont("Segoe UI", 16, DXFontStyle.Bold));
        buyukBaslik.ForeColor = Tema.Murekkep;
        UstBilgi.Controls.Add(buyukBaslik);
        UstBilgi.Controls.Add(Etiket(
            $"{sinav.SoruSayisi} soru   |   {sinav.ToplamPuan} puan   |   {sinav.SureDakika} dakika",
            0, 34, Genislik, 20));

        var altBilgi = new PageFooterBand { HeightF = 25 };
        altBilgi.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(0, 5, Genislik, 18),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight
        });

        Bands.AddRange(new Band[] { UstBilgi, altBilgi });
    }

    protected ReportHeaderBand UstBilgi { get; }

    protected static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, DXFont? font = null)
    {
        var etiket = new XRLabel
        {
            Text = metin,
            BoundsF = new RectangleF(x, y, genislik, yukseklik),
            Multiline = true,
            Padding = new PaddingInfo(0, 0, 0, 0)
        };
        if (font is not null) etiket.Font = font;
        return etiket;
    }

    /// <summary>Metnini veri kaynağındaki alandan alan etiket.</summary>
    protected static XRLabel VeriEtiketi(string alan, float x, float y, float genislik, float yukseklik, DXFont? font = null)
    {
        XRLabel etiket = Etiket("", x, y, genislik, yukseklik, font);
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{alan}]"));
        return etiket;
    }
}
