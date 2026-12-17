using IsBasvuruTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace IsBasvuruTakip.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Basvuru> Basvurular => Set<Basvuru>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Basvuru>(e =>
        {
            e.Property(b => b.Durum).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(b => b.Durum);
            e.HasIndex(b => b.BasvuruTarihi);
        });
    }
}

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Basvurular.Any()) return;

        db.Basvurular.AddRange(
            new Basvuru { Sirket = "Örnek Yazılım A.Ş.", Pozisyon = "Junior .NET Developer", Platform = "LinkedIn", Sehir = "İstanbul", BasvuruTarihi = DateTime.Today.AddDays(-12), Durum = BasvuruDurumu.Mulakat, Notlar = "Teknik mülakat: C#, SQL JOIN soruları." },
            new Basvuru { Sirket = "Demo Bilişim", Pozisyon = "IT Destek Uzmanı", Platform = "Kariyer.net", Sehir = "İstanbul", BasvuruTarihi = DateTime.Today.AddDays(-8), Durum = BasvuruDurumu.Inceleniyor },
            new Basvuru { Sirket = "Test Teknoloji", Pozisyon = "Bilgisayar Teknisyeni", Platform = "İstihdam Ofisi", Sehir = "İstanbul", BasvuruTarihi = DateTime.Today.AddDays(-5), Durum = BasvuruDurumu.Basvuruldu },
            new Basvuru { Sirket = "Kod Atölyesi", Pozisyon = "Stajyer Yazılım Geliştirici", Platform = "Şirket sitesi", Sehir = "Uzaktan", BasvuruTarihi = DateTime.Today.AddDays(-20), Durum = BasvuruDurumu.Reddedildi },
            new Basvuru { Sirket = "Veri Merkezi Ltd.", Pozisyon = "Veri Giriş Elemanı", Platform = "Kariyer.net", Sehir = "Ankara", BasvuruTarihi = DateTime.Today.AddDays(-2), Durum = BasvuruDurumu.Teklif }
        );
        db.SaveChanges();
    }
}
