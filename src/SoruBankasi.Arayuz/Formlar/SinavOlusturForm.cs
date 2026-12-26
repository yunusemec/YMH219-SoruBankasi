using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>Soruları elle işaretleyerek ya da rastgele seçerek yeni sınav hazırlar.</summary>
public partial class SinavOlusturForm : XtraForm
{
    private const Zorluk HerZorluk = 0;

    /// <summary>Tablodaki satır: soru ve yanındaki seçim kutusu.</summary>
    private class SoruSatiri
    {
        public SoruSatiri(Soru soru) => Soru = soru;

        public Soru Soru { get; }
        public bool Secili { get; set; }
        public string Metin => Soru.Metin;
        public string Konu => Soru.Konu!.Ad;
        public string Tur => Soru.TurAdi;
        public Zorluk Zorluk => Soru.Zorluk;
        public int Puan => Soru.Puan;
    }

    private readonly UygulamaServisleri _servisler;
    private readonly List<SoruSatiri> _satirlar;

    public SinavOlusturForm(UygulamaServisleri servisler)
    {
        InitializeComponent();
        _servisler = servisler;
        btnSec.ImageOptions.SvgImage = Simge.Al("karistir");
        btnKaydet.ImageOptions.SvgImage = Simge.Al("kaydet");

        foreach (Konu konu in servisler.Ders.KonulariListele())
            cmbKonular.Properties.Items.Add(konu.Id, konu.Ad, CheckState.Checked, true);
        cmbKonular.CustomDisplayText += KonuSayisiniYaz;
        cmbZorluk.Properties.Items.Add(new ImageComboBoxItem("Hepsi", HerZorluk));
        cmbZorluk.Properties.Items.AddEnum<Zorluk>();
        cmbZorluk.EditValue = HerZorluk;

        _satirlar = servisler.Soru.Listele().Select(soru => new SoruSatiri(soru)).ToList();
        gridSorular.DataSource = _satirlar;
    }

    private IEnumerable<SoruSatiri> SecilenSatirlar => _satirlar.Where(satir => satir.Secili);

    private List<int> SecilenKonular => cmbKonular.Properties.Items.GetCheckedValues().Cast<int>().ToList();

    private void KonuSayisiniYaz(object? sender, CustomDisplayTextEventArgs e)
    {
        int adet = SecilenKonular.Count;
        e.DisplayText = adet == cmbKonular.Properties.Items.Count ? "Bütün konular" : $"{adet} konu seçildi";
    }

    private void SecimiYaz()
        => lblSecim.Text = $"Seçilen: {SecilenSatirlar.Count()} soru, {SecilenSatirlar.Sum(satir => satir.Puan)} puan";

    private void viewSorular_SelectionChanged(object sender, SelectionChangedEventArgs e) => SecimiYaz();

    private void btnSec_Click(object sender, EventArgs e)
    {
        Mesaj.Dene(() =>
        {
            var zorluk = (Zorluk)cmbZorluk.EditValue;
            var secilenIdler = _servisler.Soru
                .RastgeleSec(SecilenKonular, (int)spnAdet.Value, zorluk == HerZorluk ? null : zorluk)
                .Select(soru => soru.Id)
                .ToHashSet();

            foreach (SoruSatiri satir in _satirlar) satir.Secili = secilenIdler.Contains(satir.Soru.Id);
            gridSorular.DataSource = _satirlar.OrderByDescending(satir => satir.Secili).ToList(); // seçilenler üstte
            SecimiYaz();
        });
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Mesaj.Dene(() =>
        {
            var sinav = new Sinav(txtBaslik.Text, (int)spnSure.Value);
            sinav.SoruEkle(SecilenSatirlar.Select(satir => satir.Soru));
            _servisler.Sinav.Kaydet(sinav);
        });
        if (kaydedildi) DialogResult = DialogResult.OK;
    }
}
