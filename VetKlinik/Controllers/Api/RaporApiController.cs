using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;

namespace VetKlinik.Controllers.Api
{
    // Raporlar -> sadece Admin
    [ApiController]
    [Route("api/raporlar")]
    [Authorize(AuthenticationSchemes = ApiYetki.Semalar, Roles = SeedData.RolAdmin)]
    public class RaporApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RaporApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/raporlar/hizmetler?baslangic=2026-12-01&bitis=2026-12-31
        // Hizmet türüne göre randevu sayısı ve ciro (reddedilenler hariç; ciro = onaylanan + tamamlanan)
        [HttpGet("hizmetler")]
        public async Task<ActionResult<List<HizmetRaporuDto>>> HizmetRaporu(DateTime? baslangic, DateTime? bitis)
        {
            if (baslangic != null && bitis != null && bitis < baslangic)
                return BadRequest(new HataDto("bitis tarihi baslangic tarihinden önce olamaz."));

            var sorgu = _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Durum != RandevuDurumu.Reddedildi);

            if (baslangic != null)
                sorgu = sorgu.Where(r => r.BaslangicZamani >= baslangic.Value.Date);
            if (bitis != null)
                sorgu = sorgu.Where(r => r.BaslangicZamani < bitis.Value.Date.AddDays(1));

            // SQLite decimal toplamayı desteklemediği için veriyi çekip LINQ to Objects ile grupluyoruz
            var randevular = await sorgu.ToListAsync();

            var rapor = randevular
                .GroupBy(r => r.Hizmet!.Ad)
                .Select(g => new HizmetRaporuDto(
                    g.Key,
                    g.Count(),
                    g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                    g.Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)))
                .OrderByDescending(x => x.Ciro)
                .ToList();

            return Ok(rapor);
        }
    }
}
