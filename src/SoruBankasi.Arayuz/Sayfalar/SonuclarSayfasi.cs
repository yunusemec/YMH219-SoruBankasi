using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid.Views.Base;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Servisler;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Sınav sonuçları, konulara göre başarı grafiği ve seçili öğrencinin okunmuş kağıdı.</summary>
public partial class SonuclarSayfasi : SayfaTabani
{
    public SonuclarSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        Tema.Dugme(btnSil, "sil");
        Tema.Tablo(viewSonuclar);
        Sablon.Yukle(kagit.HtmlTemplate, "sonuc-kagidi");
    }

    private SinavSonucu? SeciliSonuc => viewSonuclar.GetFocusedRow() as SinavSonucu;

    public override void Yenile()
    {
        List<SinavSonucu> sonuclar = Servisler.Sinav.SonuclariListele();

        gridSonuclar.DataSource = sonuclar;
        lblAciklama.Text = sonuclar.Count == 0
            ? "Henüz sonuç yok. Sınavlar sayfasından bir sınav çözün."
            : $"{sonuclar.Count} sonuç, not ortalaması {sonuclar.Average(s => s.Not):0.#}";
        KagidiGoster();
        GrafigiCiz(SinavServisi.KonuBasarilari(sonuclar));
    }

    /// <summary>Yeni bitirilen sınavın kağıdını açar.</summary>
    public void SonucuSec(int sonucId)
        => viewSonuclar.FocusedRowHandle = viewSonuclar.LocateByValue(nameof(SinavSonucu.Id), sonucId);

    private void KagidiGoster()
    {
        kagit.Visible = SeciliSonuc is not null;
        if (SeciliSonuc is SinavSonucu sonuc) kagit.DataContext = new SonucKagidi(sonuc);
    }

    private void viewSonuclar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => KagidiGoster();

    private void viewSonuclar_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column == colNot && e.CellValue is double not) Etiket.Ciz(e, $"{not:0.#}", Tema.NotRengi(not));
    }

    /// <summary>Yatay çubuk grafik. En çok zorlanılan konu en üsttedir, çubuğun rengi başarıya göre değişir.</summary>
    private void GrafigiCiz(List<KonuBasarisi> basarilar)
    {
        grafik.Series.Clear();
        grafik.Titles.Clear();
        grafik.Visible = basarilar.Count > 0;
        if (basarilar.Count == 0) return;

        grafik.Titles.Add(new ChartTitle
        {
            Text = "Konulara göre başarı yüzdesi ", // sondaki boşluk son harfin kırpılmasını önler
            DXFont = new DevExpress.Drawing.DXFont("Bahnschrift SemiBold", 13F),
            TextColor = Tema.Kursun,
            Alignment = StringAlignment.Near
        });

        var seri = new Series("Başarı", ViewType.Bar)
        {
            LabelsVisibility = DefaultBoolean.True,
            CrosshairLabelPattern = "{A}: %{V:0.#}"
        };
        foreach (KonuBasarisi basari in basarilar)
            seri.Points.Add(new SeriesPoint(basari.Konu, basari.Yuzde) { Color = Tema.NotRengi(basari.Yuzde).Dolgu });

        var gorunum = (SideBySideBarSeriesView)seri.View;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.Border.Visibility = DefaultBoolean.False;
        gorunum.BarWidth = 0.55;

        var etiket = (SideBySideBarSeriesLabel)seri.Label;
        etiket.Position = BarSeriesLabelPosition.Top;
        etiket.TextPattern = "{V:0}";
        etiket.TextColor = Tema.Kursun;
        etiket.DXFont = new DevExpress.Drawing.DXFont("Bahnschrift SemiBold", 10.5F);
        etiket.BackColor = Color.Transparent;
        etiket.Border.Visibility = DefaultBoolean.False;
        etiket.LineVisibility = DefaultBoolean.False;
        etiket.ShowForZeroValues = true;

        grafik.Series.Add(seri);

        var diyagram = (XYDiagram)grafik.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;
        diyagram.AxisX.Visibility = DefaultBoolean.True;
        diyagram.AxisX.Label.MaxWidth = 190;
        diyagram.AxisX.Label.TextColor = Tema.Kursun;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        diyagram.AxisX.Tickmarks.Visible = false;
        diyagram.AxisX.Tickmarks.MinorVisible = false;
        diyagram.AxisX.Color = Tema.Cizgi;
        diyagram.AxisX.Label.DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 9.5F);
        diyagram.AxisY.WholeRange.SetMinMaxValues(0, 108); // çubuğun ucundaki sayıya yer kalsın
        diyagram.AxisY.WholeRange.SideMarginsValue = 0;
        diyagram.AxisY.Visibility = DefaultBoolean.False;
        diyagram.AxisY.GridLines.Visible = false;
        diyagram.DefaultPane.BorderVisible = false;
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliSonuc is not SinavSonucu sonuc) return;
        if (!Mesaj.Onayla($"{sonuc.OgrenciAdi} adlı öğrencinin \"{sonuc.Sinav!.Baslik}\" sonucu silinsin mi?")) return;
        Servisler.Sinav.SonucSil(sonuc);
        Yenile();
    }
}
