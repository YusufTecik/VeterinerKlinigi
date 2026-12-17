namespace VetKlinik.Controllers.Api
{
    public static class ApiYetki
    {
        // API'ye hem sitedeki çerezle (tarayıcı) hem Basic başlığıyla (dış istemci) giriş yapılabilir
        public const string Semalar = "Identity.Application," + Helpers.BasicAuthHandler.SemaAdi;
    }
}
