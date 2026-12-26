using DevExpress.Utils.Html;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;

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

    // Bu sayfa, tıklanan kaydın nerede açılacağını bilmez; yalnızca Id'sini duyurur
    public event EventHandler<int>? SoruTiklandi;
    public event EventHandler<int>? SinavTiklandi;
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
        if (!int.TryParse(Sablon.TiklananId(e), out int id)) return; // boş bir yere tıklandı

        // Kaydın türü, içinde durduğu listeden bellidir
        if (e.HasId("harita", includeAncestors: true)) SoruTiklandi?.Invoke(this, id);
        else if (e.HasId("sinavlar", includeAncestors: true)) SinavTiklandi?.Invoke(this, id);
        else if (e.HasId("sonuclar", includeAncestors: true)) SonucTiklandi?.Invoke(this, id);
    }
}
