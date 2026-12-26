using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Raporlar;

/// <summary>Öğretmen için cevap anahtarı: her sorunun doğru cevabı ve puanı.</summary>
public class CevapAnahtariRaporu : SinavRaporu
{
    private static readonly float[] Sutunlar = { 35, 372, 220, 60 };

    private record Satir(int No, string Metin, string Cevap, int Puan);

    public CevapAnahtariRaporu(Sinav sinav) : base(sinav, $"{sinav.Baslik}: cevap anahtarı")
    {
        XRTable baslik = Tablo(new[] { "'No'", "'Soru'", "'Doğru cevap'", "'Puan'" });
        baslik.Font = new DXFont("Segoe UI", 10, DXFontStyle.Bold);
        baslik.BackColor = Tema.Murekkep;
        baslik.ForeColor = Color.White;
        var baslikBandi = new PageHeaderBand { HeightF = 26 };
        baslikBandi.Controls.Add(baslik);

        var detay = new DetailBand { HeightF = 26, KeepTogether = true };
        XRTable satir = Tablo(new[] { "[No]", "[Metin]", "[Cevap]", "[Puan]" });
        satir.Borders = BorderSide.Left | BorderSide.Right | BorderSide.Bottom; // üst çizgi önceki satırdan gelir
        detay.Controls.Add(satir);

        Bands.AddRange(new Band[] { baslikBandi, detay });
        DataSource = sinav.Sorular.OrderBy(s => s.Sira)
            .Select(s => new Satir(s.Sira, s.Soru!.Metin, s.Soru.DogruCevap, s.Soru.Puan))
            .ToList();
    }

    /// <summary>Tek satırlık tablo; başlıkta sabit yazılar, detayda veri alanları gösterilir.</summary>
    private static XRTable Tablo(string[] ifadeler)
    {
        var satir = new XRTableRow();
        for (int i = 0; i < ifadeler.Length; i++)
        {
            var hucre = new XRTableCell { WidthF = Sutunlar[i], CanGrow = true, Multiline = true };
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", ifadeler[i]));
            satir.Cells.Add(hucre);
        }

        var tablo = new XRTable
        {
            BoundsF = new RectangleF(0, 0, Genislik, 26),
            Borders = BorderSide.All,
            BorderColor = Color.Silver,
            Padding = new PaddingInfo(6, 6, 4, 4),
            TextAlignment = TextAlignment.TopLeft
        };
        tablo.Rows.Add(satir);
        return tablo;
    }
}
