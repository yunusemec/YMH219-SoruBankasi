using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Servisler;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Sınav sonuçları, seçili öğrencinin cevapları ve konulara göre başarı grafiği.</summary>
public partial class SonuclarSayfasi : SayfaTabani
{
    private static readonly Color Yazi = Color.FromArgb(25, 25, 25);
    private static readonly Color CubukRengi = Color.FromArgb(37, 125, 224);
    private static readonly Color TamPuanRengi = Color.FromArgb(214, 240, 220);
    private static readonly Color YarimPuanRengi = Color.FromArgb(255, 238, 196);
    private static readonly Color SifirPuanRengi = Color.FromArgb(250, 218, 218);

    public SonuclarSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        btnSil.ImageOptions.SvgImage = Simge.Al("sil");
    }

    public override string Baslik => "Sonuçlar";

    private SinavSonucu? SeciliSonuc => viewSonuclar.GetFocusedRow() as SinavSonucu;

    public override void Yenile()
    {
        List<SinavSonucu> sonuclar = Servisler.Sinav.SonuclariListele();

        gridSonuclar.DataSource = sonuclar;
        lblSayi.Text = sonuclar.Count == 0
            ? "Henüz sonuç yok. Sınavlar sayfasından bir sınav çözün."
            : $"{sonuclar.Count} sonuç, not ortalaması {sonuclar.Average(s => s.Not):0.#}";
        CevaplariGoster();
        GrafigiCiz(SinavServisi.KonuBasarilari(sonuclar));
    }

    private void CevaplariGoster() => gridCevaplar.DataSource = SeciliSonuc?.Cevaplar;

    private void viewSonuclar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => CevaplariGoster();

    /// <summary>Puan hücresini tam, yarım ve sıfır puana göre boyar.</summary>
    private void viewCevaplar_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column != colAlinan || viewCevaplar.GetRow(e.RowHandle) is not VerilenCevap cevap) return;

        e.Appearance.ForeColor = Yazi;
        if (cevap.AlinanPuan == 0) e.Appearance.BackColor = SifirPuanRengi;
        else e.Appearance.BackColor = cevap.AlinanPuan < cevap.TamPuan ? YarimPuanRengi : TamPuanRengi;
    }

    /// <summary>Yatay çubuk grafik; en çok zorlanılan konu en üstte.</summary>
    private void GrafigiCiz(List<KonuBasarisi> basarilar)
    {
        grafik.Series.Clear();
        grafik.Titles.Clear();
        if (basarilar.Count == 0) return;

        grafik.Titles.Add(new ChartTitle
        {
            Text = "Konulara göre başarı yüzdesi ", // sondaki boşluk son harfin kırpılmasını önler
            DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 10.5F, DevExpress.Drawing.DXFontStyle.Bold),
            TextColor = Yazi,
            Alignment = StringAlignment.Near
        });

        var seri = new Series("Başarı", ViewType.Bar)
        {
            DataSource = basarilar,
            ArgumentDataMember = nameof(KonuBasarisi.Konu),
            LabelsVisibility = DefaultBoolean.True,
            CrosshairLabelPattern = "{A}: %{V:0.#}"
        };
        seri.ValueDataMembers.AddRange(nameof(KonuBasarisi.Yuzde));

        var gorunum = (SideBySideBarSeriesView)seri.View;
        gorunum.Color = CubukRengi;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.Border.Visibility = DefaultBoolean.False;
        gorunum.BarWidth = 0.5;

        var etiket = (SideBySideBarSeriesLabel)seri.Label;
        etiket.Position = BarSeriesLabelPosition.Top;
        etiket.TextPattern = "{V:0}";
        etiket.TextColor = Yazi;
        etiket.BackColor = Color.Transparent;
        etiket.Border.Visibility = DefaultBoolean.False;
        etiket.LineVisibility = DefaultBoolean.False;
        etiket.ShowForZeroValues = true;

        grafik.Series.Add(seri);

        var diyagram = (XYDiagram)grafik.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;
        diyagram.AxisX.Visibility = DefaultBoolean.True;
        diyagram.AxisX.Label.MaxWidth = 150;
        diyagram.AxisX.Label.TextColor = Yazi;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        diyagram.AxisX.Tickmarks.Visible = false;
        diyagram.AxisX.Tickmarks.MinorVisible = false;
        diyagram.AxisY.WholeRange.SetMinMaxValues(0, 100);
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
