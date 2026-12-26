using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Gorunumler;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Bankadaki sorular: solda süzülebilen liste, sağda seçili sorunun kartı.</summary>
public partial class SorularSayfasi : SayfaTabani
{
    private const int ButunKonular = 0;

    private List<Soru> _sorular = new();

    public SorularSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        Tema.AnaDugme(btnYeni, "ekle");
        Tema.Dugme(btnDuzenle, "duzenle");
        Tema.Dugme(btnSil, "sil");
        Tema.Tablo(viewSorular);
        Sablon.Yukle(kart.HtmlTemplate, "soru-karti");

        ZorlukListesi.Doldur(cmbZorluk.Properties, hepsiVar: true);
        cmbZorluk.EditValue = ZorlukListesi.Hepsi;
    }

    private Soru? SeciliSoru => viewSorular.GetFocusedRow() as Soru;

    public override void Yenile()
    {
        int seciliId = SeciliSoru?.Id ?? 0;
        _sorular = Servisler.Soru.Listele();
        KonulariYukle();
        Suz();
        if (seciliId > 0) SoruyuSec(seciliId); // listede aynı yerde kal
    }

    /// <summary>Verilen soruyu listede seçer. Süzgeçler onu gizliyorsa önce süzgeçleri kaldırır.</summary>
    public void SoruyuSec(int soruId)
    {
        if (viewSorular.LocateByValue(nameof(Soru.Id), soruId) < 0)
        {
            txtAra.ClearFilter();
            cmbKonu.EditValue = ButunKonular;
            cmbZorluk.EditValue = ZorlukListesi.Hepsi;
        }
        viewSorular.FocusedRowHandle = viewSorular.LocateByValue(nameof(Soru.Id), soruId);
    }

    private void KonulariYukle()
    {
        object secili = cmbKonu.EditValue ?? ButunKonular;

        cmbKonu.Properties.Items.Clear();
        cmbKonu.Properties.Items.Add(new ImageComboBoxItem("Bütün konular", ButunKonular, -1));
        foreach (Konu konu in Servisler.Ders.KonulariListele())
            cmbKonu.Properties.Items.Add(new ImageComboBoxItem(konu.Ad, konu.Id, -1));

        bool duruyor = cmbKonu.Properties.Items.Any(oge => Equals(oge.Value, secili));
        cmbKonu.EditValue = duruyor ? secili : ButunKonular;
    }

    /// <summary>Listeyi seçilen konu ve zorluğa göre süzer. Metin araması tabloda ayrıca yapılır.</summary>
    private void Suz()
    {
        var konuId = (int)cmbKonu.EditValue;
        var zorluk = (Zorluk)cmbZorluk.EditValue;

        gridSorular.DataSource = _sorular
            .Where(soru => konuId == ButunKonular || soru.KonuId == konuId)
            .Where(soru => zorluk == ZorlukListesi.Hepsi || soru.Zorluk == zorluk)
            .ToList();
        EkraniGuncelle();
    }

    /// <summary>Soru sayısını yazar, seçili soruyu kartta gösterir.</summary>
    private void EkraniGuncelle()
    {
        int gorunen = viewSorular.DataRowCount;
        lblAciklama.Text = gorunen == _sorular.Count ? $"Bankada {gorunen} soru var" : $"{_sorular.Count} sorudan {gorunen} tanesi listeleniyor";

        kart.Visible = SeciliSoru is not null;
        if (SeciliSoru is Soru soru) kart.DataContext = new SoruKarti(soru, soru.DogruCevap);
    }

    private void Duzenle(Soru? soru)
    {
        using var form = new SoruDuzenleForm(Servisler, soru);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        Yenile();
        SoruyuSec(form.KaydedilenSoruId);
    }

    private void btnYeni_Click(object sender, EventArgs e) => Duzenle(null);

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliSoru is not null) Duzenle(SeciliSoru);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliSoru is not Soru soru) return;
        if (!Mesaj.Onayla($"Bu soru silinsin mi?\n\n{soru.Metin}")) return;
        if (Mesaj.Dene(() => Servisler.Soru.Sil(soru))) Yenile();
    }

    private void cmbSuzgec_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbKonu.EditValue is not null && cmbZorluk.EditValue is not null) Suz();
    }

    private void viewSorular_ColumnFilterChanged(object sender, EventArgs e) => EkraniGuncelle();

    private void viewSorular_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => EkraniGuncelle();

    private void viewSorular_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column == colZorluk && e.CellValue is Zorluk zorluk)
            Etiket.Ciz(e, zorluk.ToString(), Tema.ZorlukRengi(zorluk));
    }

    private void viewSorular_DoubleClick(object sender, EventArgs e)
    {
        GridHitInfo yer = viewSorular.CalcHitInfo(gridSorular.PointToClient(MousePosition));
        if (yer.InDataRow && SeciliSoru is not null) Duzenle(SeciliSoru);
    }
}
