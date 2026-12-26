using Microsoft.EntityFrameworkCore;

namespace SoruBankasi.Veri;

/// <summary>Veritabanı dosyasının yerini bilir, bağlam açar ve ilk çalıştırmada tabloları oluşturur.</summary>
public class Veritabani
{
    private readonly DbContextOptions<SoruBankasiContext> _secenekler;

    public Veritabani(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
        _secenekler = new DbContextOptionsBuilder<SoruBankasiContext>()
            .UseSqlite($"Data Source={dosyaYolu}",
                sqlite => sqlite.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .Options;
    }

    public string DosyaYolu { get; }

    /// <summary>C:\Users\(kullanıcı)\AppData\Local\SoruBankasi\sorubankasi.db</summary>
    public static string VarsayilanYol => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SoruBankasi", "sorubankasi.db");

    public SoruBankasiContext BaglamAc() => new(_secenekler);

    /// <summary>Dosya yoksa tabloları oluşturur ve istenirse örnek soruları ekler.</summary>
    public void Hazirla(bool ornekVeriEkle)
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);

        using SoruBankasiContext baglam = BaglamAc();
        bool yeniOlusturuldu = baglam.Database.EnsureCreated();

        if (yeniOlusturuldu && ornekVeriEkle) OrnekVeri.Ekle(baglam);
    }
}
