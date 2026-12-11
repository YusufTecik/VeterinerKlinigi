using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VetKlinik.Data
{
    // Uygulama her açıldığında çalışır:
    // 1) Bekleyen migration varsa veritabanına uygular
    // 2) Rolleri oluşturur (yoksa)
    // 3) Admin hesabını oluşturur (yoksa)
    public static class SeedData
    {
        // Rol adlarını tek yerde tutuyoruz, kodda yazım hatası olmasın diye
        public const string RolAdmin = "Admin";
        public const string RolVeteriner = "Veteriner";
        public const string RolUye = "Uye";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Veritabanı yoksa oluşturur, varsa eksik migration'ları uygular
            await context.Database.MigrateAsync();

            // Rolleri oluştur
            string[] roller = { RolAdmin, RolVeteriner, RolUye };
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            // Admin hesabı (ödevde istenen: ogrencinumarasi@sakarya.edu.tr / sau)
            const string adminEmail = "G231210013@sakarya.edu.tr";
            const string adminSifre = "sau";

            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, adminSifre);
                await userManager.AddToRoleAsync(admin, RolAdmin);
            }
        }
    }
}
