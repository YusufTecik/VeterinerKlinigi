# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | |
|---|---|
| **Öğrenci No** | G231210013 |
| **Ad Soyad** | Yusuf Tecik |
| **Ders Grubu** | 1. Öğretim B Grubu |
| **GitHub** | https://github.com/YusufTecik/VeterinerKlinigi |

## Proje Hakkında

Sakarya Üniversitesi **Web Programlama** dersi (2026-2027 Güz) proje ödevidir.

VetKlinik; bir veteriner kliniğinin sunduğu hizmetleri, veteriner hekimleri, evcil hayvanların
aşı ve muayene geçmişini ve hayvan sahiplerinin randevularını yöneten bir web uygulamasıdır.
Uygulama ayrıca bir **MCP (Model Context Protocol) sunucusu** içerir; böylece bir yapay zekâ asistanı
"Pamuk'un bir sonraki aşısı ne zaman?" gibi soruların cevabını doğrudan bu uygulamadan alabilir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10), C#
- Entity Framework Core (Code First, Migration), LINQ, SQLite
- ASP.NET Core Identity (rol bazlı yetkilendirme: Admin, Veteriner, Üye)
- REST API (DTO + LINQ sorguları)
- ModelContextProtocol.AspNetCore (MCP sunucusu)
- Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Geliştirme Planı

1. Proje iskeleti ve README
2. Veritabanı modelleri, DbContext ve ilk migration
3. Identity: üyelik, roller ve Admin hesabı
4. Hizmet yönetimi (CRUD) ve Admin paneli
5. Veteriner hekim yönetimi ve müsaitlik saatleri
6. Evcil hayvan ve aşı kayıtları (sahiplik kontrolü)
7. Randevu alma ve çakışma kontrolü (servis katmanı)
8. Randevu onay/red ve muayene notu
9. REST API (LINQ sorguları, DTO, raporlar)
10. MCP sunucusu ve proje raporunun tamamlanması

> Rapor (ER diyagramı, ekran görüntüleri, API ve MCP örnekleri) proje tamamlandıkça bu dosyaya eklenecektir.
