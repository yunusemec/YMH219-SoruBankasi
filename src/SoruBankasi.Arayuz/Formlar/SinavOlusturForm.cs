using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Formlar;

/// <summary>Soruları elle işaretleyerek ya da rastgele seçerek sınav hazırlar, var olan sınavı düzenler.</summary>
public partial class SinavOlusturForm : XtraForm
{
    /// <summary>Tablodaki satır: soru ve yanındaki seçim kutusu.</summary>
    private class SoruSatiri
    {
        public SoruSatiri(Soru soru, bool secili)
        {
            Soru = soru;
            Secili = secili;
        }

        public Soru Soru { get; }
        public bool Secili { get; set; }
        public string Metin => Soru.Metin;
        public string Konu => Soru.Konu!.Ad;
        public Zorluk Zorluk => Soru.Zorluk;
        public int Puan => Soru.Puan;
    }

    private readonly UygulamaServisleri _servisler;
    private readonly Sinav? _sinav; // null ise yeni sınav
    private List<SoruSatiri> _satirlar;

    public SinavOlusturForm(UygulamaServisleri servisler, Sinav? sinav)
    {
        InitializeComponent();
        _servisler = servisler;
        _sinav = sinav;
        Tema.Dugme(btnSec, "karistir");
        Tema.AnaDugme(btnKaydet, "kaydet");
        Tema.Tablo(viewSorular);
        Sablon.Yukle(ozet.HtmlTemplate, "sinav-ozeti");

        foreach (Konu konu in servisler.Ders.KonulariListele())
            cmbKonular.Properties.Items.Add(konu.Id, konu.Ad, CheckState.Checked, true);
        cmbKonular.CustomDisplayText += KonuSayisiniYaz;
        ZorlukListesi.Doldur(cmbZorluk.Properties, hepsiVar: true);
        cmbZorluk.EditValue = ZorlukListesi.Hepsi;

        // Düzenlenen sınavın soruları işaretli ve kendi sırasıyla en üstte gelir
        Dictionary<int, int> siralar = sinav?.Sorular.ToDictionary(s => s.SoruId, s => s.Sira) ?? new();
        _satirlar = servisler.Soru.Listele()
            .Select(soru => new SoruSatiri(soru, siralar.ContainsKey(soru.Id)))
            .OrderBy(satir => siralar.GetValueOrDefault(satir.Soru.Id, int.MaxValue))
            .ToList();
        gridSorular.DataSource = _satirlar;

        if (sinav is not null)
        {
            Text = lblForm.Text = "Sınavı düzenle";
            txtBaslik.Text = sinav.Baslik;
            spnSure.Value = sinav.SureDakika;
        }
        OzetiYaz();
    }

    /// <summary>Kaydettikten sonra listede bu sınava gidilir.</summary>
    public int KaydedilenSinavId { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Pencere.EkranaSigdir(this);
    }

    private List<Soru> SecilenSorular => _satirlar.Where(satir => satir.Secili).Select(satir => satir.Soru).ToList();

    private List<int> SecilenKonular => cmbKonular.Properties.Items.GetCheckedValues().Cast<int>().ToList();

    private void KonuSayisiniYaz(object? sender, CustomDisplayTextEventArgs e)
    {
        int adet = SecilenKonular.Count;
        e.DisplayText = adet == cmbKonular.Properties.Items.Count ? "Bütün konular" : $"{adet} konu seçildi";
    }

    private void OzetiYaz() => ozet.DataContext = new SinavOzeti(SecilenSorular);

    private void viewSorular_SelectionChanged(object sender, SelectionChangedEventArgs e) => OzetiYaz();

    private void viewSorular_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column == colZorluk && e.CellValue is Zorluk zorluk)
            Etiket.Ciz(e, zorluk.ToString(), Tema.ZorlukRengi(zorluk));
    }

    private void btnSec_Click(object sender, EventArgs e)
    {
        Mesaj.Dene(() =>
        {
            var zorluk = (Zorluk)cmbZorluk.EditValue;
            var secilenIdler = _servisler.Soru
                .RastgeleSec(SecilenKonular, (int)spnAdet.Value, zorluk == ZorlukListesi.Hepsi ? null : zorluk)
                .Select(soru => soru.Id)
                .ToHashSet();

            foreach (SoruSatiri satir in _satirlar) satir.Secili = secilenIdler.Contains(satir.Soru.Id);
            _satirlar = _satirlar.OrderByDescending(satir => satir.Secili).ToList(); // seçilenler üstte
            gridSorular.DataSource = _satirlar;
            OzetiYaz();
        });
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Mesaj.Dene(() =>
        {
            var sinav = new Sinav(txtBaslik.Text, (int)spnSure.Value) { Id = _sinav?.Id ?? 0 };
            sinav.SoruEkle(SecilenSorular);
            _servisler.Sinav.Kaydet(sinav);
            KaydedilenSinavId = sinav.Id;
        });
        if (kaydedildi) DialogResult = DialogResult.OK;
    }
}
