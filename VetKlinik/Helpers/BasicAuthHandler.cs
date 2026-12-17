using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace VetKlinik.Helpers
{
    // REST API ve MCP istemcileri (MCP Inspector, Claude Desktop...) tarayıcı çerezi kullanamaz.
    // Bu yüzden her istekte "Authorization: Basic base64(eposta:sifre)" başlığı ile kimlik doğrularız.
    // Kullanıcı, sitedeki hesabının e-posta ve şifresini kullanır; rolleri de aynen gelir.
    public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SemaAdi = "Basic";

        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public BasicAuthHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
            : base(options, logger, encoder)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string? baslik = Request.Headers.Authorization;
            if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();   // bu istek Basic kullanmıyor

            string cozulmus;
            try
            {
                cozulmus = Encoding.UTF8.GetString(Convert.FromBase64String(baslik.Substring(6).Trim()));
            }
            catch (FormatException)
            {
                return AuthenticateResult.Fail("Authorization başlığı geçersiz.");
            }

            int ayirac = cozulmus.IndexOf(':');
            if (ayirac < 0)
                return AuthenticateResult.Fail("Authorization başlığı geçersiz.");

            string email = cozulmus.Substring(0, ayirac);
            string sifre = cozulmus.Substring(ayirac + 1);

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, sifre))
                return AuthenticateResult.Fail("E-posta veya şifre hatalı.");

            // Sitedeki girişle aynı kimlik bilgilerini (Id, e-posta, roller) üret
            var principal = await _signInManager.CreateUserPrincipalAsync(user);
            return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
        }

        // Giriş yapılmamışsa 401 döndür ve istemciye Basic kullanmasını söyle
        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.Headers.WWWAuthenticate = "Basic realm=\"VetKlinik\", charset=\"UTF-8\"";
            return Task.CompletedTask;
        }
    }
}
