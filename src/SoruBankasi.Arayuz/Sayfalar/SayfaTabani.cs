using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Sayfalar;

/// <summary>
/// Ana formun içinde açılan sayfaların ortak atası. Visual Studio tasarımcısı
/// türeyen sayfaları açarken bu sınıftan nesne oluşturduğu için abstract değildir.
/// </summary>
public class SayfaTabani : XtraUserControl
{
    public SayfaTabani() { } // tasarımcı kullanır

    protected SayfaTabani(UygulamaServisleri servisler)
    {
        Servisler = servisler;
    }

    protected UygulamaServisleri Servisler { get; } = null!;

    /// <summary>Sayfa her açıldığında çağrılır; türeyen sayfa verisini burada yükler.</summary>
    public virtual void Yenile() { }

    /// <summary>Verilen Id'li kaydın satırını seçer ve listeyi o satır görünecek kadar kaydırır.</summary>
    protected static void SatiriSec(GridView tablo, int id)
    {
        tablo.GridControl.ForceInitialize(); // sayfa ilk kez açılıyorsa tablo henüz hazır değildir
        int satir = tablo.LocateByValue(nameof(Varlik.Id), id);
        tablo.FocusedRowHandle = satir;
        tablo.MakeRowVisible(satir);
    }
}
