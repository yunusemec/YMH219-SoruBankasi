using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>Zorluk açılır listelerini doldurur: yeşil kolay, sarı orta, kırmızı zor.</summary>
internal static class ZorlukListesi
{
    public const Zorluk Hepsi = 0; // süzgeçlerdeki "Her zorluk" seçeneği

    // Sıra, Zorluk numaralarıyla aynıdır: 0 hepsi, 1 kolay, 2 orta, 3 zor
    private static readonly SvgImageCollection Simgeler = new()
    {
        { "hepsi", Simge.Al("hepsi") },
        { "kolay", Simge.Al("kolay") },
        { "orta", Simge.Al("orta") },
        { "zor", Simge.Al("zor") }
    };

    public static void Doldur(RepositoryItemImageComboBox liste, bool hepsiVar = false)
    {
        liste.SmallImages = Simgeler;
        if (hepsiVar) liste.Items.Add(new ImageComboBoxItem("Her zorluk", Hepsi, (int)Hepsi));
        foreach (Zorluk zorluk in Enum.GetValues<Zorluk>())
            liste.Items.Add(new ImageComboBoxItem(zorluk.ToString(), zorluk, (int)zorluk));
    }
}
