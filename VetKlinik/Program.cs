// Uygulamanın başlangıç noktası.
// 1) Servisleri kaydediyoruz  2) Uygulamayı oluşturuyoruz  3) İstek hattını (middleware) kuruyoruz.

using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı: bağlantı adresi appsettings.json içindeki "DefaultConnection"
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// MVC: Controller + View yapısını kullanacağız
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // wwwroot klasöründeki css/js dosyalarını sunar
app.UseRouting();
app.UseAuthorization();

// Varsayılan adres kalıbı: /Controller/Action/id  ->  /Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
