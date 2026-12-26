using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Istisnalar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>Yeni soru ekler veya var olanı düzenler. Cevap alanı soru türüne göre değişir.</summary>
public partial class SoruDuzenleForm : XtraForm
{
    private readonly UygulamaServisleri _servisler;
    private readonly Soru? _soru; // null ise yeni soru
    private readonly CheckEdit[] _dogruKutulari;
    private readonly TextEdit[] _secenekKutulari;

    public SoruDuzenleForm(UygulamaServisleri servisler, Soru? soru)
    {
        InitializeComponent();
        _servisler = servisler;
        _soru = soru;
        _dogruKutulari = new[] { chkA, chkB, chkC, chkD, chkE };
        _secenekKutulari = new[] { txtA, txtB, txtC, txtD, txtE };

        btnOner.ImageOptions.SvgImage = Simge.Al("zeka");
        btnKaydet.ImageOptions.SvgImage = Simge.Al("kaydet");
        cmbKonu.Properties.DataSource = servisler.Ders.KonulariListele();
        cmbZorluk.Properties.Items.AddEnum<Zorluk>();
        cmbZorluk.EditValue = Zorluk.Orta;

        if (soru is null) Text = "Yeni soru";
        else FormaYaz(soru);
    }

    /// <summary>Kaydettikten sonra listede bu soruya gidilir.</summary>
    public int KaydedilenSoruId { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        PaneliSec();
    }

    private void FormaYaz(Soru soru)
    {
        Text = "Soruyu düzenle";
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
    }

    private void rgTur_SelectedIndexChanged(object sender, EventArgs e) => PaneliSec();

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
