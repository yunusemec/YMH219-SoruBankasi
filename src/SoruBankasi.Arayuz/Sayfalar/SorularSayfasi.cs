using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using SoruBankasi.Arayuz.Formlar;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Bankadaki soruların listesi; ekleme, düzenleme ve silme buradan yapılır.</summary>
public partial class SorularSayfasi : SayfaTabani
{
    public SorularSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        btnYeni.ImageOptions.SvgImage = Simge.Al("ekle");
        btnDuzenle.ImageOptions.SvgImage = Simge.Al("duzenle");
        btnSil.ImageOptions.SvgImage = Simge.Al("sil");
    }

    public override string Baslik => "Sorular";

    private Soru? SeciliSoru => viewSorular.GetFocusedRow() as Soru;

    public override void Yenile()
    {
        List<Soru> sorular = Servisler.Soru.Listele();
        int satir = viewSorular.FocusedRowHandle;

        gridSorular.DataSource = sorular;
        viewSorular.FocusedRowHandle = satir; // listede aynı yerde kal
        lblSayi.Text = $"{sorular.Count} soru";
    }

    private void Duzenle(Soru? soru)
    {
        using var form = new SoruDuzenleForm(Servisler, soru);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        Yenile();
        viewSorular.FocusedRowHandle = viewSorular.LocateByValue(nameof(Soru.Id), form.KaydedilenSoruId);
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

    private void viewSorular_DoubleClick(object sender, EventArgs e)
    {
        GridHitInfo yer = viewSorular.CalcHitInfo(gridSorular.PointToClient(MousePosition));
        if (yer.InDataRow && SeciliSoru is not null) Duzenle(SeciliSoru);
    }
}
