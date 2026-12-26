using System.Diagnostics;
using System.IO;
using DevExpress.XtraGrid.Views.Base;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Raporlar;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Hazırlanan sınavlar: solda liste, sağda seçili sınavın kağıdı, çözme ve PDF düğmeleri.</summary>
public partial class SinavlarSayfasi : SayfaTabani
{
    /// <summary>Tablo satırı: sınavın yanında onu kaç kişinin çözdüğü de gösterilir.</summary>
    private record SinavSatiri(Sinav Sinav, int CozenSayisi)
    {
        public int Id => Sinav.Id;
        public string Baslik => Sinav.Baslik;
        public int SoruSayisi => Sinav.SoruSayisi;
        public int SureDakika => Sinav.SureDakika;
    }

    public SinavlarSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        Tema.AnaDugme(btnYeni, "ekle");
        Tema.Dugme(btnDuzenle, "duzenle");
        Tema.Dugme(btnSil, "sil");
        Tema.AnaDugme(btnCoz, "coz");
        Tema.Dugme(btnKagit, "pdf");
        Tema.Dugme(btnAnahtar, "anahtar");
        Tema.Tablo(viewSinavlar);
        Sablon.Yukle(kagit.HtmlTemplate, "sinav-kagidi");
    }

    /// <summary>Bir sınav çözülüp puanlanınca oluşur; ana form sonucu Sonuçlar sayfasında açar.</summary>
    public event EventHandler<SinavSonucu>? SinavCozuldu;

    private Sinav? SeciliSinav => (viewSinavlar.GetFocusedRow() as SinavSatiri)?.Sinav;

    public override void Yenile()
    {
        int seciliId = SeciliSinav?.Id ?? 0;
        List<SinavSonucu> sonuclar = Servisler.Sinav.SonuclariListele();
        List<SinavSatiri> satirlar = Servisler.Sinav.Listele()
            .Select(sinav => new SinavSatiri(sinav, sonuclar.Count(s => s.SinavId == sinav.Id)))
            .ToList();

        gridSinavlar.DataSource = satirlar;
        lblAciklama.Text = satirlar.Count == 0 ? "Henüz sınav yok. \"Yeni sınav\" ile ilkini hazırlayın." : $"{satirlar.Count} sınav";
        if (seciliId > 0) SinaviSec(seciliId);
        KagidiGoster();
    }

    public void SinaviSec(int sinavId)
        => viewSinavlar.FocusedRowHandle = viewSinavlar.LocateByValue(nameof(SinavSatiri.Id), sinavId);

    private void KagidiGoster()
    {
        bolme.Panel2.Enabled = kagit.Visible = SeciliSinav is not null;
        if (SeciliSinav is Sinav sinav) kagit.DataContext = new SinavKagidi(sinav);
    }

    private void viewSinavlar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => KagidiGoster();

    private void SinavFormunuAc(Sinav? sinav)
    {
        using var form = new SinavOlusturForm(Servisler, sinav);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        Yenile();
        SinaviSec(form.KaydedilenSinavId);
    }

    private void btnYeni_Click(object sender, EventArgs e) => SinavFormunuAc(null);

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliSinav is not Sinav sinav) return;
        if (Mesaj.Dene(() => Servisler.Sinav.DuzenlemeyiDenetle(sinav))) SinavFormunuAc(sinav);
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
        if (form.Sonuc is not SinavSonucu sonuc) return;

        if (form.SureDoldu) Mesaj.Bilgi("Süre doldu. Verilen cevaplar kaydedildi.");
        SinavCozuldu?.Invoke(this, sonuc);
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
