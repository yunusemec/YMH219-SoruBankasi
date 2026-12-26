using Microsoft.EntityFrameworkCore;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri;

/// <summary>
/// Entity Framework Core bağlamı. Sınıfların hangi tabloya, nasıl yazılacağını
/// burada tarif ederiz; SQL cümlelerini EF Core üretir.
/// </summary>
public class SoruBankasiContext : DbContext
{
    public SoruBankasiContext(DbContextOptions<SoruBankasiContext> secenekler) : base(secenekler) { }

    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<Konu> Konular => Set<Konu>();
    public DbSet<Soru> Sorular => Set<Soru>();
    public DbSet<Sinav> Sinavlar => Set<Sinav>();
    public DbSet<SinavSonucu> SinavSonuclari => Set<SinavSonucu>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        DersVeKonu(model);
        SoruHiyerarsisi(model);
        SinavVeSonuc(model);
    }

    private static void DersVeKonu(ModelBuilder model)
    {
        model.Entity<Ders>(ders =>
        {
            ders.ToTable("Dersler");
            ders.HasIndex(d => d.Ad).IsUnique();
            ders.HasMany(d => d.Konular).WithOne(k => k.Ders).HasForeignKey(k => k.DersId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<Konu>(konu =>
        {
            konu.ToTable("Konular");
            konu.HasIndex(k => new { k.DersId, k.Ad }).IsUnique();
            konu.Navigation(k => k.Ders).AutoInclude();
        });
    }

    private static void SoruHiyerarsisi(ModelBuilder model)
    {
        // Üç soru türü tek tabloda durur (table per hierarchy); satırın hangi sınıfa
        // ait olduğunu "Tur" sütunu söyler.
        model.Entity<Soru>(soru =>
        {
            soru.ToTable("Sorular");
            soru.HasDiscriminator<string>("Tur")
                .HasValue<CoktanSecmeliSoru>("CoktanSecmeli")
                .HasValue<DogruYanlisSoru>("DogruYanlis")
                .HasValue<BoslukDoldurmaSoru>("BoslukDoldurma");
            soru.HasOne(s => s.Konu).WithMany().HasForeignKey(s => s.KonuId)
                .OnDelete(DeleteBehavior.Restrict);
            soru.Navigation(s => s.Konu).AutoInclude();
        });

        model.Entity<CoktanSecmeliSoru>(soru =>
        {
            soru.HasMany(s => s.Secenekler).WithOne().HasForeignKey(s => s.SoruId)
                .OnDelete(DeleteBehavior.Cascade);
            soru.Navigation(s => s.Secenekler).AutoInclude();
        });

        model.Entity<Secenek>().ToTable("Secenekler");
    }

    private static void SinavVeSonuc(ModelBuilder model)
    {
        model.Entity<Sinav>(sinav =>
        {
            sinav.ToTable("Sinavlar");
            sinav.HasMany(s => s.Sorular).WithOne().HasForeignKey(s => s.SinavId)
                .OnDelete(DeleteBehavior.Cascade);
            sinav.Navigation(s => s.Sorular).AutoInclude();
        });

        // Sınav ile soru arasındaki çoka çok ilişkinin ara tablosu
        model.Entity<SinavSorusu>(sinavSorusu =>
        {
            sinavSorusu.ToTable("SinavSorulari");
            sinavSorusu.HasIndex(s => new { s.SinavId, s.SoruId }).IsUnique();
            sinavSorusu.HasOne(s => s.Soru).WithMany().HasForeignKey(s => s.SoruId)
                .OnDelete(DeleteBehavior.Restrict);
            sinavSorusu.Navigation(s => s.Soru).AutoInclude();
        });

        model.Entity<SinavSonucu>(sonuc =>
        {
            sonuc.ToTable("SinavSonuclari");
            sonuc.HasOne(s => s.Sinav).WithMany().HasForeignKey(s => s.SinavId)
                .OnDelete(DeleteBehavior.Cascade);
            sonuc.HasMany(s => s.Cevaplar).WithOne().HasForeignKey(c => c.SinavSonucuId)
                .OnDelete(DeleteBehavior.Cascade);
            sonuc.Navigation(s => s.Sinav).AutoInclude();
            sonuc.Navigation(s => s.Cevaplar).AutoInclude();
        });

        model.Entity<VerilenCevap>(cevap =>
        {
            cevap.ToTable("VerilenCevaplar");
            cevap.HasOne(c => c.Soru).WithMany().HasForeignKey(c => c.SoruId)
                .OnDelete(DeleteBehavior.Restrict);
            cevap.Navigation(c => c.Soru).AutoInclude();
        });
    }
}
