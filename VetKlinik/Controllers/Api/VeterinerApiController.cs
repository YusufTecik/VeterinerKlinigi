using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    // Veteriner hekim sorguları -> herkese açık
    [ApiController]
    [Route("api/veterinerler")]
    public class VeterinerApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly RandevuService _randevuService;

        public VeterinerApiController(AppDbContext context, RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        // GET /api/veterinerler  -> tüm veteriner hekimler
        // GET /api/veterinerler?uzmanlik=cerrahi  -> uzmanlığa göre filtre
        [HttpGet]
        public async Task<ActionResult<List<VeterinerDto>>> Listele(string? uzmanlik)
        {
            var sorgu = _context.Veterinerler.AsQueryable();

            if (!string.IsNullOrWhiteSpace(uzmanlik))
                sorgu = sorgu.Where(v => v.Uzmanlik.ToLower().Contains(uzmanlik.ToLower()));

            var liste = await sorgu
                .OrderBy(v => v.AdSoyad)
                .Select(v => new VeterinerDto(
                    v.Id,
                    v.AdSoyad,
                    v.Uzmanlik,
                    v.Hizmetler.OrderBy(h => h.Ad).Select(h => h.Ad).ToList()))
                .ToListAsync();

            return Ok(liste);
        }

        // GET /api/veterinerler/uygun?hizmetId=1&tarih=2026-12-21
        // Seçilen tarihte, seçilen hizmet için boş saati olan hekimler
        [HttpGet("uygun")]
        public async Task<ActionResult<List<UygunVeterinerDto>>> UygunHekimler(int? hizmetId, DateTime? tarih)
        {
            if (hizmetId == null || tarih == null)
                return BadRequest(new HataDto("hizmetId ve tarih parametreleri zorunludur. Örnek: ?hizmetId=1&tarih=2026-12-21"));   // 400

            if (!await _context.Hizmetler.AnyAsync(h => h.Id == hizmetId))
                return NotFound(new HataDto($"{hizmetId} numaralı hizmet bulunamadı."));   // 404

            // Boş saatleri servis hesaplar (MVC ve MCP ile aynı kural)
            var saatler = await _randevuService.UygunSaatleriGetir(hizmetId.Value, tarih.Value);

            var veterinerler = await _context.Veterinerler.ToDictionaryAsync(v => v.Id);

            // LINQ GroupBy: boş saatleri veterinere göre grupla
            var sonuc = saatler
                .GroupBy(s => s.VeterinerId)
                .Select(g => new UygunVeterinerDto(
                    g.Key,
                    veterinerler[g.Key].AdSoyad,
                    veterinerler[g.Key].Uzmanlik,
                    g.Select(s => s.Baslangic.ToString("HH:mm")).ToList()))
                .ToList();

            return Ok(sonuc);
        }
    }
}
