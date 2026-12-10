using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data
{
    // Veritabanı ile konuşan sınıf.
    // IdentityDbContext'ten türettiğimiz için kullanıcı ve rol tabloları da otomatik oluşur.
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Her DbSet veritabanında bir tabloya karşılık gelir
        public DbSet<Klinik> Klinikler => Set<Klinik>();
        public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
        public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
        public DbSet<VeterinerMusaitlik> VeterinerMusaitlikleri => Set<VeterinerMusaitlik>();
        public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
        public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
        public DbSet<Randevu> Randevular => Set<Randevu>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tabloları için bu satır şart
            base.OnModelCreating(builder);

            // Bir hizmet ya da veteriner silinirse geçmiş randevular kaybolmasın:
            // Randevusu olan hizmet/veteriner silinemez (Restrict).
            builder.Entity<Randevu>()
                .HasOne(r => r.Hizmet)
                .WithMany()
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Veteriner)
                .WithMany()
                .HasForeignKey(r => r.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Başlangıç verileri (migration ile veritabanına eklenir)
            builder.Entity<Klinik>().HasData(new Klinik
            {
                Id = 1,
                Ad = "VetKlinik Sakarya",
                Adres = "Serdivan / Sakarya",
                Telefon = "0264 000 00 00",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            });

            builder.Entity<Hizmet>().HasData(
                new Hizmet { Id = 1, Ad = "Genel Muayene", SureDakika = 30, Ucret = 750, Aciklama = "Genel sağlık kontrolü" },
                new Hizmet { Id = 2, Ad = "Aşı", SureDakika = 15, Ucret = 500, Aciklama = "Karma, kuduz, iç-dış parazit aşıları" },
                new Hizmet { Id = 3, Ad = "Kısırlaştırma", SureDakika = 120, Ucret = 4000, Aciklama = "Cerrahi kısırlaştırma operasyonu" },
                new Hizmet { Id = 4, Ad = "Diş Temizliği", SureDakika = 60, Ucret = 2000, Aciklama = "Diş taşı temizliği" },
                new Hizmet { Id = 5, Ad = "Tıraş ve Bakım", SureDakika = 45, Ucret = 900, Aciklama = "Tüy kesimi, tırnak ve kulak bakımı" }
            );
        }
    }
}
