using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Helpers;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    [ApiController]
    [Route("api/randevular")]
    [Authorize(AuthenticationSchemes = ApiYetki.Semalar)]
    public class RandevuApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly RandevuService _randevuService;

        public RandevuApiController(AppDbContext context, RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        // Entity -> DTO
        private static RandevuDto DtoYap(Randevu r) => new(
            r.Id, r.EvcilHayvan?.Ad ?? "", r.Hizmet?.Ad ?? "", r.Veteriner?.AdSoyad ?? "",
            r.BaslangicZamani, r.BitisZamani, r.Ucret, DurumGorunumu.Ad(r.Durum));

        // GET /api/randevular?durum=Bekliyor  -> kullanıcının görebildiği randevular
        [HttpGet]
        public async Task<ActionResult<List<RandevuDto>>> Listele(RandevuDurumu? durum)
        {
            var sorgu = _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .AsQueryable();

            if (durum != null)
                sorgu = sorgu.Where(r => r.Durum == durum);

            var liste = await sorgu.OrderBy(r => r.BaslangicZamani).ToListAsync();
            return Ok(liste.Select(DtoYap).ToList());
        }

        // GET /api/randevular/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RandevuDto>> Getir(int id)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
                return NotFound(new HataDto("Randevu bulunamadı."));

            return Ok(DtoYap(randevu));
        }

        // POST /api/randevular  -> yeni randevu (sadece üyeler, kendi hayvanı için)
        [HttpPost]
        [Authorize(AuthenticationSchemes = ApiYetki.Semalar, Roles = SeedData.RolUye)]
        public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturIstek istek)
        {
            string kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var sonuc = await _randevuService.RandevuOlustur(
                kullaniciId, istek.HayvanId, istek.HizmetId, istek.VeterinerId, istek.Baslangic);

            if (!sonuc.Basarili)
                return BadRequest(new HataDto(sonuc.Mesaj));   // 400 + nedeni (çakışma, mesai dışı...)

            var randevu = await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstAsync(r => r.Id == sonuc.Randevu!.Id);

            // 201 Created + Location: /api/randevular/{id}
            return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, DtoYap(randevu));
        }
    }
}
