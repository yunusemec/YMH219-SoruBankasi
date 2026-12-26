using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>
/// Renkli etiketlerde birlikte kullanılan renkler. Dolgu, grafikteki çubuğun rengi;
/// Sinif, aynı renklerin ortak.css dosyasındaki adıdır.
/// </summary>
internal record EtiketRengi(string Sinif, Color Yazi, Color Zemin, Color Dolgu);

/// <summary>
/// Uygulamanın renkleri. DevExpress'in hazır WXI temasının paletindeki renkler bunlarla
/// değiştirilir, böylece bütün formlar ve pencereler aynı görünür. HTML şablonlarının
/// kullandığı renkler Sablonlar/ortak.css dosyasındadır ve bunlarla aynıdır.
/// </summary>
internal static class Tema
{
    public static readonly Color Murekkep = Color.FromArgb(27, 58, 176);      // menü, ana düğmeler, işaretli kabarcık
    public static readonly Color MurekkepAcik = Color.FromArgb(48, 82, 205);  // menüde fareyle üstüne gelinen öge
    public static readonly Color Masa = Color.FromArgb(238, 241, 248);        // pencerelerin arka planı
    public static readonly Color Kagit = Color.White;                         // tablo ve kartlar
    public static readonly Color Kursun = Color.FromArgb(35, 40, 56);         // yazı
    public static readonly Color KursunAcik = Color.FromArgb(92, 100, 122);   // ikincil yazı
    public static readonly Color Cizgi = Color.FromArgb(221, 227, 239);
    public static readonly Color CiftSatir = Color.FromArgb(240, 244, 253);   // tablolar bir beyaz, bir açık mavi satır
    public static readonly Color SeciliSatir = Color.FromArgb(200, 214, 251);

    // Yeşil: kolay soru, tam puan. Sarı: orta soru, yarım puan. Kırmızı: zor soru, sıfır puan.
    public static readonly EtiketRengi Yesil = new("Dogru", Color.FromArgb(20, 102, 63), Color.FromArgb(200, 238, 216), Color.FromArgb(46, 158, 102));
    public static readonly EtiketRengi Sari = new("Yarim", Color.FromArgb(114, 80, 0), Color.FromArgb(255, 230, 160), Color.FromArgb(208, 140, 0));
    public static readonly EtiketRengi Kirmizi = new("Yanlis", Color.FromArgb(160, 32, 32), Color.FromArgb(251, 208, 208), Color.FromArgb(208, 69, 69));

    public static EtiketRengi ZorlukRengi(Zorluk zorluk) => zorluk switch
    {
        Zorluk.Kolay => Yesil,
        Zorluk.Orta => Sari,
        _ => Kirmizi
    };

    /// <summary>100 üzerinden not ya da başarı yüzdesi: 70 ve üstü yeşil, 50 ve üstü sarı, altı kırmızı.</summary>
    public static EtiketRengi NotRengi(double not) => not >= 70 ? Yesil : not >= 50 ? Sari : Kirmizi;

    /// <summary>Paletteki adı ve yerine konacak renk. Listede olmayanlar temadaki gibi kalır.</summary>
    private static readonly Dictionary<string, Color> PaletRenkleri = new()
    {
        ["Background 100"] = Color.FromArgb(247, 249, 253),
        ["Background 0"] = Masa,
        ["Background -100"] = Color.FromArgb(229, 234, 245),
        ["Background -200"] = Color.FromArgb(219, 226, 241),
        ["Foreground 100"] = Kursun,
        ["Foreground 50"] = Color.FromArgb(128, 136, 160),
        ["Edit Background -50"] = Color.FromArgb(245, 247, 252),
        ["Edit Background -100"] = Color.FromArgb(238, 242, 254),
        ["Edit Background -200"] = Color.FromArgb(225, 232, 252),
        ["Edit Background -300"] = Color.FromArgb(225, 230, 241),
        ["Edit Foreground 100"] = Kursun,
        ["Edit Foreground 50"] = KursunAcik,
        ["Line 100"] = Color.FromArgb(143, 152, 178),
        ["Line 50"] = Color.FromArgb(200, 208, 226),
        ["Line 25"] = Cizgi,
        ["Primary Background 100"] = Color.FromArgb(196, 208, 250),
        ["Primary Background 0"] = Murekkep,
        ["Primary Background -100"] = Color.FromArgb(23, 49, 150),
        ["Primary Background -200"] = Color.FromArgb(18, 40, 124),
        ["Primary Foreground 25"] = Color.FromArgb(150, 168, 230),
        ["Secondary Background 0"] = Murekkep,
        ["Secondary Background -100"] = Color.FromArgb(23, 49, 150),
        ["Secondary Background -200"] = Color.FromArgb(18, 40, 124),
        ["Secondary Foreground 25"] = Color.FromArgb(150, 168, 230)
    };

    /// <summary>Program açılırken, ilk form oluşturulmadan önce bir kez çağrılır.</summary>
    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        SvgPalette hazirPalet = CommonSkins.GetSkin(UserLookAndFeel.Default).SvgPalettes[Skin.DefaultSkinPaletteName];
        SvgPalette palet = hazirPalet.Clone();
        foreach (SvgColor renk in palet.Colors)
            if (PaletRenkleri.TryGetValue(renk.Name, out Color yeniRenk)) renk.Value = yeniRenk;

        hazirPalet.CustomPalette = palet;
        LookAndFeelHelper.ForceDefaultLookAndFeelChanged();
    }

    /// <summary>Sayfanın ya da pencerenin asıl işini yapan, içi dolu düğme.</summary>
    public static void AnaDugme(SimpleButton dugme, string simge)
    {
        Dugme(dugme, simge);
        dugme.Appearance.BackColor = Murekkep;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Font = new Font("Segoe UI Semibold", 10F);
    }

    /// <summary>Simgeli, beyaz düğme. Simge yazının rengini alır.</summary>
    public static void Dugme(SimpleButton dugme, string simge)
    {
        dugme.ImageOptions.SvgImage = Simge.Al(simge);
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.ImageOptions.AllowGlyphSkinning = DefaultBoolean.True;
        dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        dugme.ImageOptions.ImageToTextIndent = 6;
    }

    /// <summary>Satırları bir beyaz bir açık mavi, geniş aralıklı tablo.</summary>
    public static void Tablo(GridView tablo)
    {
        tablo.FocusRectStyle = DrawFocusRectStyle.None;
        tablo.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        tablo.OptionsView.EnableAppearanceEvenRow = true;
        tablo.UserCellPadding = new Padding(0, 4, 0, 4);
        tablo.OptionsSelection.EnableAppearanceHideSelection = false;
        tablo.Appearance.HeaderPanel.ForeColor = KursunAcik;
        tablo.Appearance.HorzLine.BackColor = Color.FromArgb(200, 208, 226);
        tablo.Appearance.Row.ForeColor = Kursun;
        tablo.Appearance.Row.TextOptions.VAlignment = VertAlignment.Center;
        tablo.Appearance.EvenRow.BackColor = CiftSatir;
        tablo.Appearance.EvenRow.ForeColor = Kursun;
        tablo.Appearance.FocusedRow.BackColor = SeciliSatir;
        tablo.Appearance.FocusedRow.ForeColor = Kursun;
    }
}
