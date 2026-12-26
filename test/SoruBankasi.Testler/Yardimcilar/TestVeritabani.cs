using Microsoft.Data.Sqlite;
using SoruBankasi.Is.Varliklar;
using SoruBankasi.Veri;
using SoruBankasi.Veri.Depolar;

namespace SoruBankasi.Testler.Yardimcilar;

/// <summary>Her test için geçici bir SQLite dosyası açar, test bitince siler.</summary>
public sealed class TestVeritabani : IDisposable
{
    private readonly string _yol = Path.Combine(Path.GetTempPath(), $"sorubankasi-test-{Guid.NewGuid():N}.db");

    public TestVeritabani(bool ornekVeriEkle = false)
    {
        Veritabani = new Veritabani(_yol);
        Veritabani.Hazirla(ornekVeriEkle);
    }

    public Veritabani Veritabani { get; }

    public Depo<Ders> Dersler => new(Veritabani.BaglamAc);
    public Depo<Konu> Konular => new(Veritabani.BaglamAc);
    public SoruDeposu Sorular => new(Veritabani.BaglamAc);
    public SinavDeposu Sinavlar => new(Veritabani.BaglamAc);
    public Depo<SinavSonucu> Sonuclar => new(Veritabani.BaglamAc);

    public Konu KonuOlustur(string dersAdi = "NTP", string konuAdi = "Kalıtım")
    {
        var ders = new Ders(dersAdi);
        Konu konu = ders.KonuEkle(konuAdi);
        Dersler.Ekle(ders);
        return konu;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (string ek in new[] { "", "-shm", "-wal" }) File.Delete(_yol + ek);
    }
}
