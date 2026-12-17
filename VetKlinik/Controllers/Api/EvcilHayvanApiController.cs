using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Helpers;

namespace VetKlinik.Controllers.Api
{
    // Giriş gerekir. Üye sadece kendi hayvanını görür (MVC ile aynı KullaniciyaGore filtresi).
    [ApiController]
    [Route("api/evcilhayvanlar")]
    [Authorize(AuthenticationSchemes = ApiYetki.Semalar)]
    public class EvcilHayvanApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EvcilHayvanApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/evcilhayvanlar/1/asilar  -> aşı geçmişi ve yaklaşan aşılar
        [HttpGet("{id:int}/asilar")]
        public async Task<ActionResult<AsiTakvimiDto>> AsiTakvimi(int id)
        {
            var hayvan = await _context.EvcilHayvanlar
                .KullaniciyaGore(User)
                .Include(h => h.AsiKayitlari)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hayvan == null)
                return NotFound(new HataDto("Evcil hayvan bulunamadı."));   // 404 (başkasının hayvanı da 404)

            var bugun = DateTime.Today;

            var gecmis = hayvan.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDozTarihi))
                .ToList();

            // LINQ: sonraki dozu bugün veya sonrasında olanlar, en yakından uzağa
            var yaklasan = hayvan.AsiKayitlari
                .Where(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDozTarihi))
                .ToList();

            return Ok(new AsiTakvimiDto(hayvan.Id, hayvan.Ad, hayvan.Tur, gecmis, yaklasan));
        }
    }
}
