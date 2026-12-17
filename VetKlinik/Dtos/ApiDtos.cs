namespace VetKlinik.Dtos
{
    // DTO (Data Transfer Object): API'nin dışarıya döndürdüğü sade veri.
    // Entity'leri doğrudan döndürmüyoruz çünkü:
    //  - Gereksiz/gizli alanlar (ör. SahipId) dışarı sızmasın
    //  - İlişkiler (Veteriner -> Hizmet -> Veteriner...) sonsuz döngü oluşturmasın

    public record HizmetDto(int Id, string Ad, int SureDakika, decimal Ucret);

    public record VeterinerDto(int Id, string AdSoyad, string Uzmanlik, List<string> Hizmetler);

    public record UygunVeterinerDto(int VeterinerId, string AdSoyad, string Uzmanlik, List<string> BosSaatler);

    public record AsiDto(int Id, string AsiAdi, DateTime YapildigiTarih, DateTime? SonrakiDozTarihi);

    public record AsiTakvimiDto(int HayvanId, string HayvanAdi, string Tur, List<AsiDto> GecmisAsilar, List<AsiDto> YaklasanAsilar);

    public record HizmetRaporuDto(string Hizmet, int RandevuSayisi, int TamamlananSayisi, decimal Ciro);

    public record RandevuDto(int Id, string Hayvan, string Hizmet, string Veteriner,
                             DateTime Baslangic, DateTime Bitis, decimal Ucret, string Durum);

    // POST /api/randevular isteğinin gövdesi
    public record RandevuOlusturIstek(int HayvanId, int HizmetId, int VeterinerId, DateTime Baslangic);

    // Hata cevaplarında kullanılan basit gövde
    public record HataDto(string Mesaj);
}
