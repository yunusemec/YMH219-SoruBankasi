using DevExpress.Utils.Html;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Açılış sayfası: bankadaki soruların haritası, hazır sınavlar ve son sonuçlar.</summary>
public partial class AnaSayfa : SayfaTabani
{
    public AnaSayfa(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        Tema.AnaDugme(btnYeniSoru, "ekle");
        Tema.Dugme(btnYeniSinav, "sinav");
        Sablon.Yukle(ozet.HtmlTemplate, "ana-sayfa");
    }

    // Bu sayfa, tıklanan kaydın nerede açılacağını bilmez; yalnızca olayı duyurur
    public event EventHandler<Soru>? SoruTiklandi;
    public event EventHandler<Sinav>? SinavTiklandi;
    public event EventHandler<int>? SonucTiklandi;

    public override void Yenile()
    {
        var gorunum = new AnaSayfaGorunumu(Servisler.Soru.Listele(), Servisler.Ders.KonulariListele(),
            Servisler.Sinav.Listele(), Servisler.Sinav.SonuclariListele());

        lblAciklama.Text = gorunum.Ozet;
        ozet.DataContext = gorunum;
    }

    private void btnYeniSoru_Click(object sender, EventArgs e)
    {
        using var form = new SoruDuzenleForm(Servisler, null);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void btnYeniSinav_Click(object sender, EventArgs e)
    {
        using var form = new SinavOlusturForm(Servisler, null);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void ozet_ElementMouseClick(object sender, DxHtmlElementMouseEventArgs e)
    {
        switch (e.SourceItem)
        {
            case Soru soru: SoruTiklandi?.Invoke(this, soru); break;
            case Sinav sinav: SinavTiklandi?.Invoke(this, sinav); break;
            case SonucSatiri sonuc: SonucTiklandi?.Invoke(this, sonuc.Id); break;
        }
    }
}
