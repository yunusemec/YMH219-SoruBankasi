using DevExpress.XtraGrid.Views.Base;
using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>Solda dersler, sağda seçili dersin konuları.</summary>
public partial class DerslerSayfasi : SayfaTabani
{
    // Tablo satırları: varlığın yanında hesaplanan sayılar da gösterilir
    private record DersSatiri(Ders Ders, int KonuSayisi)
    {
        public string Ad => Ders.Ad;
    }

    private record KonuSatiri(Konu Konu, int Kolay, int Orta, int Zor)
    {
        public string Ad => Konu.Ad;
        public int Toplam => Kolay + Orta + Zor;
    }

    public DerslerSayfasi(UygulamaServisleri servisler) : base(servisler)
    {
        InitializeComponent();
        Tema.AnaDugme(btnDersEkle, "ekle");
        Tema.Dugme(btnDersAdi, "duzenle");
        Tema.Dugme(btnDersSil, "sil");
        Tema.AnaDugme(btnKonuEkle, "ekle");
        Tema.Dugme(btnKonuAdi, "duzenle");
        Tema.Dugme(btnKonuSil, "sil");
        Tema.Tablo(viewDersler);
        Tema.Tablo(viewKonular);
    }

    private Ders? SeciliDers => (viewDersler.GetFocusedRow() as DersSatiri)?.Ders;
    private Konu? SeciliKonu => (viewKonular.GetFocusedRow() as KonuSatiri)?.Konu;

    public override void Yenile()
    {
        List<Konu> konular = Servisler.Ders.KonulariListele();
        int satir = viewDersler.FocusedRowHandle;

        List<DersSatiri> dersler = Servisler.Ders.DersleriListele()
            .Select(ders => new DersSatiri(ders, konular.Count(k => k.DersId == ders.Id)))
            .ToList();

        gridDersler.DataSource = dersler;
        lblAciklama.Text = $"{dersler.Count} ders, {konular.Count} konu";
        viewDersler.FocusedRowHandle = satir;
        KonulariGoster();
    }

    private void KonulariGoster()
    {
        List<Soru> sorular = Servisler.Soru.Listele();
        int satir = viewKonular.FocusedRowHandle;

        gridKonular.DataSource = Servisler.Ders.KonulariListele()
            .Where(konu => konu.DersId == SeciliDers?.Id)
            .Select(konu => new KonuSatiri(konu, Say(konu, Zorluk.Kolay), Say(konu, Zorluk.Orta), Say(konu, Zorluk.Zor)))
            .ToList();
        viewKonular.FocusedRowHandle = satir;

        int Say(Konu konu, Zorluk zorluk) => sorular.Count(s => s.KonuId == konu.Id && s.Zorluk == zorluk);
    }

    /// <summary>Kolay, orta ve zor soru sayılarını renkli etiket olarak çizer.</summary>
    private void viewKonular_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column == colKolay) Etiket.Ciz(e, $"{e.CellValue}", Tema.Yesil);
        else if (e.Column == colOrta) Etiket.Ciz(e, $"{e.CellValue}", Tema.Sari);
        else if (e.Column == colZor) Etiket.Ciz(e, $"{e.CellValue}", Tema.Kirmizi);
    }

    /// <summary>İşlem kurala uyarsa listeyi yeniler, uymazsa nedenini gösterir.</summary>
    private void Uygula(Action islem)
    {
        if (Mesaj.Dene(islem)) Yenile();
    }

    private void viewDersler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => KonulariGoster();

    private void btnDersEkle_Click(object sender, EventArgs e)
    {
        string? ad = Mesaj.MetinSor("Yeni ders", "Ders adı:");
        if (ad is not null) Uygula(() => Servisler.Ders.DersEkle(ad));
    }

    private void btnDersAdi_Click(object sender, EventArgs e)
    {
        if (SeciliDers is not Ders ders) return;
        string? ad = Mesaj.MetinSor("Ders adını değiştir", "Yeni ad:", ders.Ad);
        if (ad is not null) Uygula(() => Servisler.Ders.DersAdiniDegistir(ders, ad));
    }

    private void btnDersSil_Click(object sender, EventArgs e)
    {
        if (SeciliDers is not Ders ders) return;
        if (Mesaj.Onayla($"\"{ders.Ad}\" dersi silinsin mi?")) Uygula(() => Servisler.Ders.DersSil(ders));
    }

    private void btnKonuEkle_Click(object sender, EventArgs e)
    {
        if (SeciliDers is not Ders ders)
        {
            Mesaj.Uyari("Önce bir ders ekleyin.");
            return;
        }
        string? ad = Mesaj.MetinSor($"Yeni konu: {ders.Ad}", "Konu adı:");
        if (ad is not null) Uygula(() => Servisler.Ders.KonuEkle(ders, ad));
    }

    private void btnKonuAdi_Click(object sender, EventArgs e)
    {
        if (SeciliKonu is not Konu konu) return;
        string? ad = Mesaj.MetinSor("Konu adını değiştir", "Yeni ad:", konu.Ad);
        if (ad is not null) Uygula(() => Servisler.Ders.KonuAdiniDegistir(konu, ad));
    }

    private void btnKonuSil_Click(object sender, EventArgs e)
    {
        if (SeciliKonu is not Konu konu) return;
        if (Mesaj.Onayla($"\"{konu.Ad}\" konusu silinsin mi?")) Uygula(() => Servisler.Ders.KonuSil(konu));
    }
}
