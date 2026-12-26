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
        Tema.Uygula();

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
