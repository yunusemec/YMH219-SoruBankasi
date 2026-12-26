using SoruBankasi.Is.Arayuzler;
using SoruBankasi.Is.Servisler;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Is.YapayZeka;
using SoruBankasi.Veri;
using SoruBankasi.Veri.Depolar;

namespace SoruBankasi.Arayuz;

/// <summary>
/// Katmanların birleştiği tek yer: depoları açar ve iş servislerine verir.
/// Formlar veritabanını hiç görmez, yalnızca bu servisleri kullanır.
/// </summary>
public class UygulamaServisleri
{
    public UygulamaServisleri(Veritabani veritabani)
    {
        IDepo<Soru> sorular = new SoruDeposu(veritabani.BaglamAc);
        IDepo<Sinav> sinavlar = new Depo<Sinav>(veritabani.BaglamAc);

        Ders = new DersServisi(new Depo<Ders>(veritabani.BaglamAc), new Depo<Konu>(veritabani.BaglamAc), sorular);
        Soru = new SoruServisi(sorular, sinavlar);
        Sinav = new SinavServisi(sinavlar, new Depo<SinavSonucu>(veritabani.BaglamAc));
        KonuTahminci = new KonuTahminci();
    }

    public DersServisi Ders { get; }
    public SoruServisi Soru { get; }
    public SinavServisi Sinav { get; }
    public IKonuTahminci KonuTahminci { get; }
}
