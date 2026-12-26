using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>
/// Yeni soru ekler veya var olanı düzenler. Cevap alanı soru türüne göre değişir,
/// sağdaki kart yazılanları anında gösterir.
/// </summary>
public partial class SoruDuzenleForm : XtraForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly Soru? _soru; // null ise yeni soru
    private readonly CheckEdit[] _dogruKutulari;
    private readonly TextEdit[] _secenekKutulari;
    private bool _acildi; // form kurulurken de "değişti" olayları gelir, kart ancak form açılınca çizilir

    public SoruDuzenleForm(UygulamaServisleri servisler, Soru? soru)
    {
        InitializeComponent();
        _servisler = servisler;
        _soru = soru;
        _dogruKutulari = new[] { chkA, chkB, chkC, chkD, chkE };
        _secenekKutulari = new[] { txtA, txtB, txtC, txtD, txtE };

        Tema.Dugme(btnOner, "zeka");
        Tema.AnaDugme(btnKaydet, "kaydet");
        Sablon.Yukle(kart.HtmlTemplate, "soru-karti");
        cmbKonu.Properties.DataSource = servisler.Ders.KonulariListele();
        ZorlukListesi.Doldur(cmbZorluk.Properties);
        cmbZorluk.EditValue = Zorluk.Orta;

        if (soru is not null) FormaYaz(soru);
    }

    /// <summary>Kaydettikten sonra listede bu soruya gidilir.</summary>
    public int KaydedilenSoruId { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Pencere.EkranaSigdir(this);
        _acildi = true;
        PaneliSec();
        KartiCiz();
    }

    private void FormaYaz(Soru soru)
    {
        Text = lblForm.Text = "Soruyu düzenle";
        rgTur.Enabled = false; // kayıtlı sorunun türü değişmez
        txtMetin.Text = soru.Metin;
        cmbKonu.EditValue = soru.KonuId;
        cmbZorluk.EditValue = soru.Zorluk;
        spnPuan.Value = soru.Puan;

        switch (soru)
        {
            case CoktanSecmeliSoru coktanSecmeli:
                rgTur.SelectedIndex = 0;
                foreach (Secenek secenek in coktanSecmeli.Secenekler)
                {
                    _secenekKutulari[secenek.Sira].Text = secenek.Metin;
                    _dogruKutulari[secenek.Sira].Checked = secenek.DogruMu;
                }
                break;
            case DogruYanlisSoru dogruYanlis:
                rgTur.SelectedIndex = 1;
                rgIfade.SelectedIndex = dogruYanlis.IfadeDogruMu ? 0 : 1;
                break;
            case BoslukDoldurmaSoru bosluk:
                rgTur.SelectedIndex = 2;
                txtCevap.Text = bosluk.BeklenenCevap;
                break;
        }
    }

    /// <summary>
    /// Her kaydetmede formdan yeni bir nesne kurar. Bir alan hatalıysa istisna oluşur
    /// ve listedeki eski soru yarım değişmiş kalmaz.
    /// </summary>
    private Soru FormdanOku()
    {
        Konu konu = cmbKonu.GetSelectedDataRow() as Konu
            ?? throw new DogrulamaIstisnasi("Bir konu seçin ya da \"Konuyu öner\" düğmesini kullanın.");
        var zorluk = (Zorluk)cmbZorluk.EditValue;
        int puan = (int)spnPuan.Value;

        Soru soru = rgTur.SelectedIndex switch
        {
            0 => CoktanSecmeliOku(konu, zorluk, puan),
            1 => new DogruYanlisSoru(txtMetin.Text, konu, rgIfade.SelectedIndex == 0, zorluk, puan),
            _ => new BoslukDoldurmaSoru(txtMetin.Text, konu, txtCevap.Text, zorluk, puan)
        };
        soru.Id = _soru?.Id ?? 0;
        return soru;
    }

    private CoktanSecmeliSoru CoktanSecmeliOku(Konu konu, Zorluk zorluk, int puan)
    {
        var soru = new CoktanSecmeliSoru(txtMetin.Text, konu, zorluk, puan);
        for (int i = 0; i < _secenekKutulari.Length; i++)
        {
            bool dolu = !string.IsNullOrWhiteSpace(_secenekKutulari[i].Text);
            if (dolu) soru.SecenekEkle(_secenekKutulari[i].Text, _dogruKutulari[i].Checked);
            else if (_dogruKutulari[i].Checked)
                throw new DogrulamaIstisnasi("Doğru olarak işaretlenen seçenek boş bırakılamaz.");
        }
        return soru;
    }

    private void PaneliSec()
    {
        pnlCoktanSecmeli.Visible = rgTur.SelectedIndex == 0;
        pnlDogruYanlis.Visible = rgTur.SelectedIndex == 1;
        pnlBosluk.Visible = rgTur.SelectedIndex == 2;
        lblCevap.Text = rgTur.SelectedIndex == 0 ? "Seçenekler (doğru olanı işaretle)" : "Doğru cevap";
    }

    /// <summary>
    /// Yazılanları sağdaki kartta gösterir. Form henüz eksik olabileceği için Soru nesnesi
    /// kurulmaz (boş metin istisna verir), kart doğrudan kutulardan doldurulur.
    /// </summary>
    private void KartiCiz()
    {
        if (!_acildi) return;

        string metin = string.IsNullOrWhiteSpace(txtMetin.Text) ? "Soru metni burada görünecek." : txtMetin.Text;
        string tur = rgTur.Properties.Items[rgTur.SelectedIndex].Description;

        kart.DataContext = new SoruKarti(metin, tur, (Zorluk)cmbZorluk.EditValue, (int)spnPuan.Value,
            cmbKonu.Text, KartSecenekleri(), txtCevap.Text);
    }

    private List<KartSecenegi> KartSecenekleri()
    {
        if (rgTur.SelectedIndex == 1)
            return KartSecenegi.DogruYanlis(0, rgIfade.SelectedIndex == 0 ? DogruYanlisSoru.Dogru : DogruYanlisSoru.Yanlis);
        if (rgTur.SelectedIndex == 2) return new List<KartSecenegi>();

        // Son dolu kutuya kadar olan seçenekler; hepsi boşken de A ve B görünür
        int adet = Math.Max(CoktanSecmeliSoru.EnAzSecenek, Array.FindLastIndex(_secenekKutulari, kutu => kutu.Text != "") + 1);
        return _secenekKutulari.Take(adet)
            .Select((kutu, i) => new KartSecenegi(0, $"{(char)('A' + i)}", kutu.Text, "", _dogruKutulari[i].Checked))
            .ToList();
    }

    private void rgTur_SelectedIndexChanged(object sender, EventArgs e)
    {
        PaneliSec();
        KartiCiz();
    }

    /// <summary>Kartta görünen bütün alanların ortak değişme olayı.</summary>
    private void alan_EditValueChanged(object sender, EventArgs e) => KartiCiz();

    /// <summary>Yapay zeka bankadaki diğer sorulardan öğrenir, en olası üç konuyu önerir.</summary>
    private void btnOner_Click(object sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        Mesaj.Dene(() =>
        {
            var digerSorular = _servisler.Soru.Listele().Where(s => s.Id != _soru?.Id).ToList();
            _servisler.KonuTahminci.Egit(digerSorular);
            OnerileriGoster(_servisler.KonuTahminci.TahminEt(txtMetin.Text));
        });
        Cursor = Cursors.Default;
    }

    private void OnerileriGoster(List<KonuTahmini> oneriler)
    {
        rgOneri.EditValue = null; // eski önerinin seçimi kalırsa yeni ilk öneri konuya yazılmaz
        rgOneri.Properties.Items.Clear();
        foreach (KonuTahmini oneri in oneriler)
            rgOneri.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(
                oneri.KonuId, $"{oneri.KonuAdi} (%{100 * oneri.Guven:F0})"));

        lblOneri.Visible = false;
        rgOneri.Visible = true;
        rgOneri.SelectedIndex = 0; // en olası konu seçilir, kullanıcı değiştirebilir
    }

    private void rgOneri_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rgOneri.SelectedIndex >= 0) cmbKonu.EditValue = rgOneri.EditValue;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Mesaj.Dene(() =>
        {
            Soru soru = FormdanOku();
            _servisler.Soru.Kaydet(soru);
            KaydedilenSoruId = soru.Id;
        });
        if (kaydedildi) DialogResult = DialogResult.OK;
    }
}
