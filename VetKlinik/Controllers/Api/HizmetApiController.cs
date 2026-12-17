using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;

namespace VetKlinik.Controllers.Api
{
    // GET /api/hizmetler  -> herkese açık
    [ApiController]
    [Route("api/hizmetler")]
    public class HizmetApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HizmetApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<HizmetDto>>> Listele()
        {
            // LINQ Select ile entity -> DTO dönüşümü
            var hizmetler = await _context.Hizmetler
                .OrderBy(h => h.Ad)
                .Select(h => new HizmetDto(h.Id, h.Ad, h.SureDakika, h.Ucret))
                .ToListAsync();

            return Ok(hizmetler);   // 200
        }
    }
}
