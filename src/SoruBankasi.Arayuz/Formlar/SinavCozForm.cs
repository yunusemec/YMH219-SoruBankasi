using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>
/// Sınavı soru soru çözdürür. Şık, sorunun altından ya da yandaki cevap kağıdından işaretlenir.
/// Süre dolunca ya da "Sınavı bitir" denince cevaplar puanlanır.
/// </summary>
public partial class SinavCozForm : XtraForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly Sinav _sinav;
    private readonly string _ogrenciAdi;
    private readonly List<Soru> _sorular;
    private readonly Dictionary<int, string> _cevaplar = new(); // anahtar: sorunun Id'si
    private readonly DateTime _bitis;
    private int _sira;

    public SinavCozForm(UygulamaServisleri servisler, Sinav sinav, string ogrenciAdi)
    {
        InitializeComponent();
        _servisler = servisler;
        _sinav = sinav;
        _ogrenciAdi = ogrenciAdi;
        _sorular = sinav.Sorular.OrderBy(s => s.Sira).Select(s => s.Soru!).ToList();
        _bitis = DateTime.Now.AddMinutes(sinav.SureDakika);

        lblBaslik.Text = sinav.Baslik;
        lblOgrenci.Text = ogrenciAdi;
        Tema.Dugme(btnGeri, "geri");
        Tema.AnaDugme(btnIleri, "ileri");
        btnIleri.ImageOptions.ImageToTextAlignment = ImageAlignToText.RightCenter;
        Tema.Dugme(btnBitir, "kaydet");
        Sablon.Yukle(soruKagidi.HtmlTemplate, "sinav-sorusu");
        Sablon.Yukle(cevapKagidi.HtmlTemplate, "cevap-kagidi");

        SureyiYaz();
        SoruyaGec(0);
        zamanlayici.Start();
    }

    /// <summary>Sınav bitince dolar; yarıda bırakılırsa null kalır.</summary>
    public SinavSonucu? Sonuc { get; private set; }

    public bool SureDoldu { get; private set; }

    private Soru Soru => _sorular[_sira];

    /// <summary>Seçeneği olmayan soru yazıyla cevaplanır.</summary>
    private bool YaziliMi => KartSecenegi.Olustur(Soru, null).Count == 0;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Pencere.EkranaSigdir(this);
        KagidiSigdir(); // kağıdın boyu ancak form ekrana gelirken ölçülebilir
    }

    private void SoruyaGec(int sira)
    {
        _sira = sira;
        btnGeri.Enabled = sira > 0;
        btnIleri.Enabled = sira < _sorular.Count - 1;

        pnlCevap.Visible = YaziliMi;
        txtCevap.Text = YaziliMi ? _cevaplar.GetValueOrDefault(Soru.Id) : "";
        KagitlariCiz();

        if (YaziliMi) txtCevap.Focus(); // tıklamadan yazmaya başlanabilsin
        else btnIleri.Focus(); // Enter sonraki soruya geçsin
    }

    private void KagitlariCiz()
    {
        soruKagidi.DataContext = new SoruKarti(Soru, _cevaplar.GetValueOrDefault(Soru.Id), _sira + 1);
        cevapKagidi.DataContext = new CevapKagidi(_sorular, _cevaplar, _sira);
        KagidiSigdir();
    }

    /// <summary>Soru kağıdını içindeki yazı kadar uzatır; cevap kutusu hemen altında kalır.</summary>
    private void KagidiSigdir() => soruKagidi.Height = soruKagidi.GetContentSize().Height;

    private void CevapVer(int soruId, string cevap)
    {
        if (string.IsNullOrWhiteSpace(cevap)) _cevaplar.Remove(soruId);
        else _cevaplar[soruId] = cevap;
    }

    /// <summary>
    /// Sorunun o harfli şıkkını işaretler ve soruyu açar; işaretli şıkka yeniden basılırsa
    /// işareti siler. Soruda öyle bir şık yoksa false döner.
    /// </summary>
    private bool Isaretle(int sira, string harf)
    {
        Soru soru = _sorular[sira];
        KartSecenegi? secenek = KartSecenegi.Olustur(soru, _cevaplar.GetValueOrDefault(soru.Id))
            .FirstOrDefault(s => s.Harf == harf);
        if (secenek is null) return false;

        CevapVer(soru.Id, secenek.Isaretli ? "" : secenek.Cevap);
        SoruyaGec(sira);
        return true;
    }

    /// <summary>Soru kağıdı ile cevap kağıdının ortak tıklama olayı.</summary>
    private void kagit_ElementMouseClick(object sender, DxHtmlElementMouseEventArgs e)
    {
        // Şıkkın id'si "15-B" (sorunun Id'si ve harf), cevap kağıdındaki satırınki "3" (sıra) gibidir
        string[] id = Sablon.TiklananId(e).Split('-');
        if (!int.TryParse(id[0], out int sayi)) return; // boş bir yere tıklandı

        if (id.Length == 2) Isaretle(_sorular.FindIndex(soru => soru.Id == sayi), id[1]);
        else SoruyaGec(sayi - 1);
    }

    /// <summary>Klavye: A, B, C... (doğru yanlışta D ve Y) şıkkı işaretler, sağ ve sol ok soru değiştirir.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys tus)
    {
        if (YaziliMi) return base.ProcessCmdKey(ref msg, tus); // yazılı soruda tuşlar cevap kutusuna aittir
        return Isaretle(_sira, tus.ToString()) || OklaGec(tus) || base.ProcessCmdKey(ref msg, tus);
    }

    /// <summary>Cevap kutusu boşken oklar yine soru değiştirir, kutuda yazı varsa imleci gezdirir.</summary>
    private void txtCevap_KeyDown(object sender, KeyEventArgs e)
    {
        if (txtCevap.Text == "") e.Handled = OklaGec(e.KeyCode);
    }

    private bool OklaGec(Keys tus)
    {
        if (tus == Keys.Right && btnIleri.Enabled) SoruyaGec(_sira + 1);
        else if (tus == Keys.Left && btnGeri.Enabled) SoruyaGec(_sira - 1);
        else return false;
        return true;
    }

    private void txtCevap_EditValueChanged(object sender, EventArgs e)
    {
        if (!YaziliMi) return;
        CevapVer(Soru.Id, txtCevap.Text);
        cevapKagidi.DataContext = new CevapKagidi(_sorular, _cevaplar, _sira);
    }

    private void pnlOrta_SizeChanged(object sender, EventArgs e) => KagidiSigdir();

    private void btnGeri_Click(object sender, EventArgs e) => SoruyaGec(_sira - 1);

    private void btnIleri_Click(object sender, EventArgs e) => SoruyaGec(_sira + 1);

    private void btnBitir_Click(object sender, EventArgs e)
    {
        int bos = _sorular.Count - _cevaplar.Count;
        string soru = bos == 0 ? "Sınav bitirilsin mi?" : $"{bos} soru boş. Sınav yine de bitirilsin mi?";
        if (Mesaj.Onayla(soru)) Bitir();
    }

    private void zamanlayici_Tick(object sender, EventArgs e)
    {
        SureyiYaz();
        if (DateTime.Now < _bitis || Sonuc is not null) return;

        SureDoldu = true;
        Bitir();
    }

    private void SureyiYaz()
    {
        TimeSpan kalan = _bitis - DateTime.Now;
        if (kalan < TimeSpan.Zero) kalan = TimeSpan.Zero;

        lblKalan.Text = $"{(int)kalan.TotalMinutes:00}:{kalan.Seconds:00}";
        lblKalan.Appearance.ForeColor = kalan.TotalMinutes < 1 ? Tema.Kirmizi.Yazi : Tema.Murekkep; // son dakikada kırmızı
    }

    private void Bitir()
    {
        if (Sonuc is not null) return; // onay kutusu açıkken süre dolmuş olabilir

        zamanlayici.Stop();
        Sonuc = _servisler.Sinav.Degerlendir(_sinav, _ogrenciAdi, _cevaplar);
        DialogResult = DialogResult.OK;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (Sonuc is not null) return;

        bool cikilsin = Mesaj.Onayla("Sınavdan çıkılsın mı? Verilen cevaplar kaydedilmez.");
        e.Cancel = !cikilsin && Sonuc is null; // soru ekrandayken süre dolduysa sınav bitmiştir, form kapanır
    }
}
