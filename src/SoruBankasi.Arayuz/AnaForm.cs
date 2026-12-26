using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Sayfalar;
using SoruBankasi.Arayuz.Yardimcilar;

namespace SoruBankasi.Arayuz;

/// <summary>Solda menü, sağda seçilen sayfa.</summary>
public partial class AnaForm : XtraForm
{
    private readonly Dictionary<AccordionControlElement, SayfaTabani> _sayfalar = new();

    public AnaForm(UygulamaServisleri servisler)
    {
        InitializeComponent();
        IconOptions.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); // exe'nin simgesi

        SayfaEkle(ogeSorular, new SorularSayfasi(servisler), "soru");
        SayfaEkle(ogeDersler, new DerslerSayfasi(servisler), "ders");
        SayfaEkle(ogeSinavlar, new SinavlarSayfasi(servisler), "sinav");
        SayfaEkle(ogeSonuclar, new SonuclarSayfasi(servisler), "sonuc");

        SayfaAc(ogeSorular);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Projeksiyon gibi küçük ekranlarda pencere sığmıyorsa tam ekran açılır
        Size alan = Screen.FromControl(this).WorkingArea.Size;
        if (Width > alan.Width || Height > alan.Height) WindowState = FormWindowState.Maximized;
    }

    private void SayfaEkle(AccordionControlElement oge, SayfaTabani sayfa, string simge)
    {
        sayfa.Dock = DockStyle.Fill;
        oge.ImageOptions.SvgImage = Simge.Al(simge);
        _sayfalar.Add(oge, sayfa);
    }

    private void SayfaAc(AccordionControlElement oge)
    {
        // Hangi sayfa olduğunu bilmeye gerek yok: hepsi SayfaTabani, Yenile'yi kendisi ezer
        SayfaTabani sayfa = _sayfalar[oge];
        sayfa.Yenile();

        pnlIcerik.Controls.Clear();
        pnlIcerik.Controls.Add(sayfa);
        lblBaslik.Text = sayfa.Baslik;
        menu.SelectedElement = oge;
    }

    private void menu_ElementClick(object sender, ElementClickEventArgs e)
    {
        if (_sayfalar.ContainsKey(e.Element)) SayfaAc(e.Element);
    }
}
