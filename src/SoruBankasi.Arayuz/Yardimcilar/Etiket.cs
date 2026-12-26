using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid.Views.Base;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>Tablo hücresini renkli, yuvarlak köşeli etiket olarak çizer. CustomDrawCell olayından çağrılır.</summary>
internal static class Etiket
{
    public static void Ciz(RowCellCustomDrawEventArgs e, string metin, EtiketRengi renk)
    {
        int genislik = e.Cache.ScaleDPI.ScaleHorizontal(62);
        int yukseklik = e.Cache.ScaleDPI.ScaleVertical(24);
        var alan = new Rectangle(e.Bounds.X + (e.Bounds.Width - genislik) / 2,
            e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2, genislik, yukseklik); // hücrenin ortası

        e.Appearance.FillRectangle(e.Cache, e.Bounds); // önce satırın kendi zemini
        e.Cache.FillRoundedRectangle(renk.Zemin, alan, new CornerRadius(yukseklik / 2));

        e.Appearance.ForeColor = renk.Yazi;
        e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        e.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        e.Appearance.DrawString(e.Cache, metin, alan);
        e.Handled = true; // DevExpress hücreyi bir daha çizmesin
    }
}
