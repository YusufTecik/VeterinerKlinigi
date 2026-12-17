// Uygulamanın başlangıç noktası.
// 1) Servisleri kaydediyoruz  2) Uygulamayı oluşturuyoruz  3) İstek hattını (middleware) kuruyoruz.

using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı: bağlantı adresi appsettings.json içindeki "DefaultConnection"
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Identity: kullanıcı + rol yönetimi
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        // Ödevdeki Admin şifresi "sau" olduğu için şifre kurallarını gevşetiyoruz
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 3;

        options.User.RequireUniqueEmail = true;   // aynı e-posta ile iki hesap açılamaz
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Giriş yapılmamışsa / yetki yoksa yönlendirilecek sayfalar
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    // API isteklerinde giriş sayfasına yönlendirme yerine doğru HTTP kodunu döndür
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// REST API ve MCP istemcileri için "Basic" kimlik doğrulama (e-posta:şifre)
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, BasicAuthHandler>(BasicAuthHandler.SemaAdi, null);

// MCP araçlarının, isteği gönderen kullanıcıyı bilebilmesi için
builder.Services.AddHttpContextAccessor();

// MCP sunucusu: Mcp/VetKlinikAraclari.cs içindeki [McpServerTool] metotlarını araç olarak sunar
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

// Randevu iş kuralları servisi (MVC, API ve MCP aynı servisi kullanır)
builder.Services.AddScoped<RandevuService>();

// MVC: Controller + View yapısını kullanacağız
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Migration'ları uygula, rolleri ve Admin hesabını oluştur
await SeedData.InitializeAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Uygulama her bilgisayarda Türkçe kültürle çalışsın (tarih, para birimi, ondalık ayırıcı)
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = new List<CultureInfo> { trKultur },
    SupportedUICultures = new List<CultureInfo> { trKultur }
});

// 404 gibi hata kodlarında boş sayfa yerine /Home/Durum/404 sayfası gösterilir
// (API ve MCP istekleri hariç: onlar HTML değil, sadece durum kodu / JSON döndürür)
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api") && !context.Request.Path.StartsWithSegments("/mcp"),
    sayfaUygulamasi => sayfaUygulamasi.UseStatusCodePagesWithReExecute("/Home/Durum/{0}"));

app.UseHttpsRedirection();
app.UseStaticFiles();   // wwwroot klasöründeki css/js dosyalarını sunar
app.UseRouting();

app.UseAuthentication(); // Kim? (giriş yapmış kullanıcıyı tanır)
app.UseAuthorization();  // Ne yapabilir? (rol / yetki kontrolü)

// Varsayılan adres kalıbı: /Controller/Action/id  ->  /Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// MCP uç noktası: /mcp  (sadece Basic ile giriş yapmış kullanıcılar)
app.MapMcp("/mcp")
   .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = BasicAuthHandler.SemaAdi });

app.Run();
