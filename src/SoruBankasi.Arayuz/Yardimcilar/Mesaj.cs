using DevExpress.XtraEditors;
using SoruBankasi.Is.Istisnalar;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>Kullanıcıya gösterilen bütün mesaj kutuları.</summary>
internal static class Mesaj
{
    private const string Baslik = "Soru Bankası";

    public static void Bilgi(string metin)
        => XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin)
        => XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onayla(string soru)
        => XtraMessageBox.Show(soru, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Kullanıcıdan tek satır metin ister; vazgeçilirse null döner.</summary>
    public static string? MetinSor(string baslik, string etiket, string varsayilan = "")
        => XtraInputBox.Show(etiket, baslik, varsayilan);

    public static void BeklenmeyenHata(Exception hata)
        => XtraMessageBox.Show($"Beklenmeyen bir hata oluştu, işlem tamamlanamadı.\n\n{hata.Message}",
            Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>
    /// İşlemi çalıştırır. İş kuralı bozulursa kullanıcıya nedenini gösterip false döner;
    /// böylece her düğmede ayrı ayrı try-catch yazılmaz.
    /// </summary>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (SoruBankasiIstisnasi hata)
        {
            Uyari(hata.Message);
            return false;
        }
    }
}
