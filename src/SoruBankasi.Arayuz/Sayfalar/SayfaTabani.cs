using DevExpress.XtraEditors;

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

    /// <summary>Ana formun üst şeridinde görünen ad.</summary>
    public virtual string Baslik => "";

    /// <summary>Sayfa her açıldığında çağrılır; türeyen sayfa verisini burada yükler.</summary>
    public virtual void Yenile() { }
}
