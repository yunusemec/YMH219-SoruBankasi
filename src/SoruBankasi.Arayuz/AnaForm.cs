using DevExpress.Utils.Drawing;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using SoruBankasi.Arayuz.Sayfalar;
using SoruBankasi.Arayuz.Yardimcilar;

namespace SoruBankasi.Arayuz;

/// <summary>Solda menü, sağda seçilen sayfa.</summary>
public partial class AnaForm : XtraForm
{
    private const int DarGenislik = 1150; // pencere bundan darsa menüde yalnızca simgeler kalır

    private readonly Dictionary<AccordionControlElement, SayfaTabani> _sayfalar = new();
    private bool _darMi;

    public AnaForm(UygulamaServisleri servisler)
    {
        InitializeComponent();
        IconOptions.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); // exe'nin simgesi
        lblMarka.ImageOptions.SvgImage = Simge.Al("marka");
        lblMarka.ImageOptions.SvgImageSize = new Size(34, 34);

        var anaSayfa = new AnaSayfa(servisler);
        var sorular = new SorularSayfasi(servisler);
        var sinavlar = new SinavlarSayfasi(servisler);
        var sonuclar = new SonuclarSayfasi(servisler);

        SayfaEkle(ogeAna, anaSayfa, "ana");
        SayfaEkle(ogeSorular, sorular, "soru");
        SayfaEkle(ogeDersler, new DerslerSayfasi(servisler), "ders");
        SayfaEkle(ogeSinavlar, sinavlar, "sinav");
        SayfaEkle(ogeSonuclar, sonuclar, "sonuc");

        // Sayfalar birbirini tanımaz; bir sayfada olan şey üzerine hangi sayfanın açılacağına ana form karar verir
        anaSayfa.SoruTiklandi += (_, soruId) =>
        {
            SayfaAc(ogeSorular);
            sorular.SoruyuSec(soruId);
        };
        anaSayfa.SinavTiklandi += (_, sinavId) =>
        {
            SayfaAc(ogeSinavlar);
            sinavlar.SinaviSec(sinavId);
        };
        anaSayfa.SonucTiklandi += (_, sonucId) =>
        {
            SayfaAc(ogeSonuclar);
            sonuclar.SonucuSec(sonucId);
        };
        sinavlar.SinavCozuldu += (_, sonuc) =>
        {
            SayfaAc(ogeSonuclar);
            sonuclar.SonucuSec(sonuc.Id);
        };

        SayfaAc(ogeAna);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Pencere.EkranaSigdir(this);
    }

    private void SayfaEkle(AccordionControlElement oge, SayfaTabani sayfa, string simge)
    {
        sayfa.Dock = DockStyle.Fill;
        oge.ImageOptions.SvgImage = Simge.Al(simge);
        oge.ImageOptions.SvgImageSize = new Size(22, 22);
        _sayfalar.Add(oge, sayfa);
    }

    private void SayfaAc(AccordionControlElement oge)
    {
        // Hangi sayfa olduğunu bilmeye gerek yok: hepsi SayfaTabani, Yenile'yi kendisi ezer
        SayfaTabani sayfa = _sayfalar[oge];
        sayfa.Yenile();

        pnlIcerik.Controls.Clear();
        pnlIcerik.Controls.Add(sayfa);
        menu.SelectedElement = oge;
    }

    /// <summary>Projeksiyon gibi dar ekranlarda menüyü simgelere küçültür, sayfalara yer açar.</summary>
    private void AnaForm_SizeChanged(object sender, EventArgs e)
    {
        bool dar = Width < LogicalToDeviceUnits(DarGenislik);
        if (dar == _darMi || WindowState == FormWindowState.Minimized) return;

        _darMi = dar;
        pnlSol.Width = LogicalToDeviceUnits(dar ? 74 : 236);
        lblMarka.Text = dar ? "" : Text;
    }

    private void menu_ElementClick(object sender, ElementClickEventArgs e)
    {
        if (_sayfalar.ContainsKey(e.Element)) SayfaAc(e.Element);
    }

    /// <summary>Açık sayfanın ögesi, içerik alanına bitişik bir kağıt sekmesi gibi görünür.</summary>
    private void menu_CustomDrawElement(object sender, CustomDrawElementEventArgs e)
    {
        bool secili = e.Element == menu.SelectedElement;
        bool uzerinde = (e.ObjectInfo.State & ObjectState.Hot) != 0;

        Rectangle alan = e.ObjectInfo.HeaderBounds;
        alan = Rectangle.FromLTRB(alan.Left + LogicalToDeviceUnits(10), alan.Top, menu.Width, alan.Bottom);
        int kose = LogicalToDeviceUnits(10);

        e.Cache.FillRectangle(Tema.Murekkep, e.ObjectInfo.HeaderBounds);
        if (secili) e.Cache.FillRoundedRectangle(Tema.Masa, alan, new CornerRadius(kose, 0, kose, 0));
        else if (uzerinde) e.Cache.FillRoundedRectangle(Tema.MurekkepAcik, alan, new CornerRadius(kose, 0, kose, 0));

        e.Appearance.ForeColor = secili ? Tema.Murekkep : Color.White;
        e.DrawImage();
        if (!_darMi) e.DrawText();
        e.Handled = true;
    }
}
