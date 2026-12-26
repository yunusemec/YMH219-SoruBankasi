using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Veri;

namespace SoruBankasi.Arayuz;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Mesaj.BeklenmeyenHata(e.Exception);

        Turkcelestirme.Uygula();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        try
        {
            var veritabani = new Veritabani(Veritabani.VarsayilanYol);
            veritabani.Hazirla(ornekVeriEkle: true);
            Application.Run(new AnaForm(new UygulamaServisleri(veritabani)));
        }
        catch (Exception hata) // örneğin veritabanı dosyası açılamadı
        {
            Mesaj.BeklenmeyenHata(hata);
        }
    }
}
