using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Raporlar;

/// <summary>Öğrenciye dağıtılacak sınav kağıdı. Doğru cevaplar görünmez.</summary>
public class SinavKagidiRaporu : SinavRaporu
{
    private record Satir(string No, string Metin, string CevapAlani, string Puan);

    public SinavKagidiRaporu(Sinav sinav) : base(sinav, sinav.Baslik)
    {
        UstBilgi.HeightF = 118;
        UstBilgi.Controls.Add(Etiket("Ad Soyad: ______________________________     Numara: ________________     Not: __________",
            0, 70, Genislik, 20));
        UstBilgi.Controls.Add(new XRLine { BoundsF = new RectangleF(0, 100, Genislik, 6), ForeColor = Tema.Kursun });

        var detay = new DetailBand { HeightF = 54, KeepTogether = true };
        XRLabel puan = VeriEtiketi(nameof(Satir.Puan), Genislik - 60, 0, 60, 20);
        puan.TextAlignment = TextAlignment.TopRight;
        puan.ForeColor = Tema.KursunAcik;
        XRLabel cevapAlani = VeriEtiketi(nameof(Satir.CevapAlani), 28, 24, Genislik - 28, 20);
        cevapAlani.CanGrow = true;

        detay.Controls.AddRange(new XRControl[]
        {
            VeriEtiketi(nameof(Satir.No), 0, 0, 28, 20, new DXFont("Segoe UI", 10, DXFontStyle.Bold)),
            VeriEtiketi(nameof(Satir.Metin), 28, 0, Genislik - 100, 20),
            puan,
            cevapAlani
        });
        Bands.Add(detay);

        DataSource = sinav.Sorular.OrderBy(s => s.Sira)
            .Select(s => new Satir($"{s.Sira}.", s.Soru!.Metin, CevapAlani(s.Soru), $"({s.Soru.Puan} puan)"))
            .ToList();
    }

    private static string CevapAlani(Soru soru) => soru switch
    {
        CoktanSecmeliSoru coktan => string.Join("\n", coktan.Secenekler.OrderBy(s => s.Sira)),
        DogruYanlisSoru => "(     ) Doğru          (     ) Yanlış",
        _ => "Cevap: ______________________________"
    };
}
