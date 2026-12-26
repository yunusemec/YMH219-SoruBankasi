using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>Sınavı soru soru çözdürür. Süre dolunca ya da "Sınavı bitir" denince puanlar.</summary>
public partial class SinavCozForm : XtraForm
{
    private const int SecenekYuksekligi = 38;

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

        Text = $"{sinav.Baslik} - {ogrenciAdi}";
        lblBaslik.Text = sinav.Baslik;
        prgCevaplanan.Properties.Maximum = _sorular.Count;
        btnGeri.ImageOptions.SvgImage = Simge.Al("geri");
        btnIleri.ImageOptions.SvgImage = Simge.Al("ileri");
        btnIleri.ImageOptions.Location = ImageLocation.MiddleRight;
        btnBitir.ImageOptions.SvgImage = Simge.Al("kaydet");

        SureyiYaz();
        SoruyuGoster(0);
        zamanlayici.Start();
    }

    /// <summary>Sınav bitince dolar; yarıda bırakılırsa null kalır.</summary>
    public SinavSonucu? Sonuc { get; private set; }

    public bool SureDoldu { get; private set; }

    private Soru Soru => _sorular[_sira];

    private void SoruyuGoster(int sira)
    {
        _sira = sira;
        string? oncekiCevap = _cevaplar.GetValueOrDefault(Soru.Id);

        lblSoruNo.Text = $"Soru {sira + 1} / {_sorular.Count}  ·  {Soru.TurAdi}  ·  {Soru.Puan} puan";
        txtSoru.Text = Soru.Metin;
        btnGeri.Enabled = sira > 0;
        btnIleri.Enabled = sira < _sorular.Count - 1;

        string[] secenekler = SecenekleriBul(Soru);
        rgSecenekler.Visible = secenekler.Length > 0;
        txtCevap.Visible = secenekler.Length == 0;

        rgSecenekler.EditValue = null; // önceki sorunun işareti yeni soruya geçmesin
        rgSecenekler.Properties.Items.Clear();
        foreach (string secenek in secenekler)
            rgSecenekler.Properties.Items.Add(new RadioGroupItem(secenek, secenek));
        rgSecenekler.Height = LogicalToDeviceUnits(SecenekYuksekligi * secenekler.Length);
        rgSecenekler.EditValue = oncekiCevap;

        txtCevap.Text = secenekler.Length == 0 ? oncekiCevap : "";

        // Tıklamadan yazmaya ya da ok tuşlarıyla seçmeye başlanabilsin
        BaseEdit cevapAlani = secenekler.Length > 0 ? rgSecenekler : txtCevap;
        cevapAlani.Focus();
    }

    /// <summary>İşaretlenecek seçenekler. Boşsa cevap yazıyla verilir.</summary>
    private static string[] SecenekleriBul(Soru soru) => soru switch
    {
        CoktanSecmeliSoru coktan => coktan.Secenekler.OrderBy(s => s.Sira).Select(s => s.ToString()).ToArray(),
        DogruYanlisSoru => new[] { DogruYanlisSoru.Dogru, DogruYanlisSoru.Yanlis },
        _ => Array.Empty<string>()
    };

    private void CevapVer(string? cevap)
    {
        if (string.IsNullOrWhiteSpace(cevap)) _cevaplar.Remove(Soru.Id);
        else _cevaplar[Soru.Id] = cevap;
        prgCevaplanan.EditValue = _cevaplar.Count;
    }

    private void rgSecenekler_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rgSecenekler.SelectedIndex >= 0) CevapVer(rgSecenekler.EditValue as string);
    }

    private void txtCevap_EditValueChanged(object sender, EventArgs e)
    {
        if (SecenekleriBul(Soru).Length == 0) CevapVer(txtCevap.Text); // seçeneği olmayan soruda cevap yazılır
    }

    private void btnGeri_Click(object sender, EventArgs e) => SoruyuGoster(_sira - 1);

    private void btnIleri_Click(object sender, EventArgs e) => SoruyuGoster(_sira + 1);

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
        if (Sonuc is null && !Mesaj.Onayla("Sınavdan çıkılsın mı? Verilen cevaplar kaydedilmez."))
            e.Cancel = true;
    }
}
