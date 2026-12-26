using System.Diagnostics;
using System.IO;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Raporlar;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Hazırlanan sınavlar: yeni sınav, sınavı çözme ve PDF çıktıları.</summary>
public partial class SinavlarSayfasi : SayfaTabani
{
    public SinavlarSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        btnYeni.ImageOptions.SvgImage = Simge.Al("ekle");
        btnCoz.ImageOptions.SvgImage = Simge.Al("coz");
        btnKagit.ImageOptions.SvgImage = Simge.Al("pdf");
        btnAnahtar.ImageOptions.SvgImage = Simge.Al("anahtar");
        btnSil.ImageOptions.SvgImage = Simge.Al("sil");
    }

    public override string Baslik => "Sınavlar";

    private Sinav? SeciliSinav => viewSinavlar.GetFocusedRow() as Sinav;

    public override void Yenile()
    {
        int satir = viewSinavlar.FocusedRowHandle;
        gridSinavlar.DataSource = Servisler.Sinav.Listele();
        viewSinavlar.FocusedRowHandle = satir;
    }

    private void btnYeni_Click(object sender, EventArgs e)
    {
        using var form = new SinavOlusturForm(Servisler);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void btnCoz_Click(object sender, EventArgs e)
    {
        if (SeciliSinav is not Sinav sinav) return;

        string? ad = Mesaj.MetinSor(sinav.Baslik, "Öğrencinin adı soyadı:");
        if (ad is null) return;
        if (string.IsNullOrWhiteSpace(ad))
        {
            Mesaj.Uyari("Sınava başlamak için öğrencinin adını yazın.");
            return;
        }

        using var form = new SinavCozForm(Servisler, sinav, ad);
        form.ShowDialog(this);

        if (form.Sonuc is SinavSonucu sonuc)
            Mesaj.Bilgi($"{(form.SureDoldu ? "Süre doldu" : "Sınav bitti")}, cevaplar kaydedildi.\n\n" +
                $"Puan: {sonuc.AlinanPuan:0.#} / {sonuc.ToplamPuan}\nNot: {sonuc.Not:0.#}\n\n" +
                "Cevapların ayrıntısı Sonuçlar sayfasında.");
    }

    private void btnKagit_Click(object sender, EventArgs e)
    {
        if (SeciliSinav is Sinav sinav) PdfKaydet(new SinavKagidiRaporu(sinav), sinav.Baslik);
    }

    private void btnAnahtar_Click(object sender, EventArgs e)
    {
        if (SeciliSinav is Sinav sinav) PdfKaydet(new CevapAnahtariRaporu(sinav), $"{sinav.Baslik} - cevap anahtarı");
    }

    private void PdfKaydet(SinavRaporu rapor, string dosyaAdi)
    {
        // Başlıkta "1/2" gibi dosya adında kullanılamayan karakterler olabilir
        string uygunAd = string.Join("-", dosyaAdi.Split(Path.GetInvalidFileNameChars()));
        using var pencere = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = $"{uygunAd}.pdf" };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            rapor.ExportToPdf(pencere.FileName);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            Mesaj.Uyari("PDF kaydedilemedi. Aynı adlı dosya açıksa kapatın ya da başka bir yer seçin.");
            return;
        }

        if (Mesaj.Onayla("PDF kaydedildi. Açılsın mı?"))
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliSinav is not Sinav sinav) return;

        int sonucSayisi = Servisler.Sinav.SonucSayisi(sinav);
        string uyari = sonucSayisi > 0 ? $"\n\nBu sınava ait {sonucSayisi} sonuç da silinir." : "";
        if (!Mesaj.Onayla($"\"{sinav.Baslik}\" sınavı silinsin mi?{uyari}")) return;
        if (Mesaj.Dene(() => Servisler.Sinav.Sil(sinav))) Yenile();
    }
}
