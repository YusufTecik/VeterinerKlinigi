# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | |
|---|---|
| **Öğrenci No** | G231210013 |
| **Ad Soyad** | Yusuf Tecik |
| **Ders Grubu** | 1. Öğretim B Grubu |
| **GitHub** | https://github.com/YusufTecik/VeterinerKlinigi |

## Proje Hakkında

Sakarya Üniversitesi **Web Programlama** dersi (2026-2027 Güz) proje ödevidir.

VetKlinik; bir veteriner kliniğinin sunduğu hizmetleri, veteriner hekimleri ve çalışma saatlerini,
evcil hayvanların aşı ve muayene geçmişini ve hayvan sahiplerinin randevularını yöneten bir web uygulamasıdır.

- **Üye (hayvan sahibi):** Kayıt olur, evcil hayvanlarını ve aşı kayıtlarını ekler, uygun saatleri görüp randevu alır, randevusunu değiştirir veya iptal eder.
- **Veteriner:** Kendisine alınan randevuları onaylar/reddeder, muayene notu girer (randevu "Tamamlandı" olur), hayvanların aşı geçmişini görür.
- **Admin:** Hizmetleri, klinik çalışma saatlerini, veterinerleri ve müsaitliklerini yönetir; tüm randevuları ve raporları görür.

Randevu alınırken sistem; veterinerin o hizmeti verip vermediğini, çalışma saatlerini, **hizmet süresi dahil** diğer randevularla çakışmayı
ve hayvanın aynı saatte başka randevusu olup olmadığını kontrol eder; uygun değilse kullanıcıyı nedeniyle birlikte uyarır.
Yeni randevular **"Onay Bekliyor"** durumunda oluşur.

Uygulama ayrıca bir **MCP (Model Context Protocol) sunucusu** içerir. Böylece bir yapay zekâ asistanı
"Pamuk'un bir sonraki aşısı ne zaman?" veya "Pazartesi 10:30'a Pamuk için aşı randevusu al" gibi istekleri doğrudan bu uygulama üzerinden yerine getirebilir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10), C#
- Entity Framework Core 10 (Code First, Migration), LINQ, SQLite
- ASP.NET Core Identity (rol bazlı yetkilendirme: Admin, Veteriner, Üye)
- REST API (DTO + LINQ sorguları)
- ModelContextProtocol.AspNetCore 2.4 (MCP sunucusu, Streamable HTTP)
- Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery, jQuery Validation (istemci tarafı doğrulama)

## Kurulum ve Çalıştırma

1. Depoyu klonlayın ve `VetKlinik.sln` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK gerekir).
2. **F5** ile çalıştırın. Uygulama açılırken bekleyen migration'lar otomatik uygulanır, `vetklinik.db` oluşur;
   roller ve Admin hesabı otomatik eklenir.
3. Admin girişi: **G231210013@sakarya.edu.tr** / **sau**

## Proje Yapısı

| Klasör | İçerik |
|---|---|
| `Models/` | Entity sınıfları (Klinik, Hizmet, Veteriner, VeterinerMusaitlik, EvcilHayvan, AsiKaydi, Randevu) |
| `Data/` | `AppDbContext` (IdentityDbContext), `SeedData` (migration + roller + Admin) |
| `Services/RandevuService.cs` | **Randevu iş kuralları tek yerde**: uygun saatler, çakışma kontrolü, oluşturma, güncelleme, onay/red, muayene notu. MVC, REST API ve MCP aynı servisi kullanır. |
| `Helpers/YetkiFiltreleri.cs` | `KullaniciyaGore()` filtresi: Üye sadece kendi hayvanlarını/randevularını görür. Adres çubuğunda id değiştirilse bile başka üyenin kaydı bulunamaz (404). |
| `Controllers/` | MVC controller'ları |
| `Controllers/Api/` | REST API controller'ları |
| `Mcp/VetKlinikAraclari.cs` | MCP araçları |
| `Migrations/` | EF Core migration'ları |

## Veritabanı (ER Diyagramı)

```mermaid
erDiagram
    KLINIK {
        int Id PK
        string Ad
        string Adres
        string Telefon
        time AcilisSaati
        time KapanisSaati
    }
    HIZMET {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
        string Aciklama
    }
    VETERINER {
        int Id PK
        string AdSoyad
        string Uzmanlik
        string Telefon
        string KullaniciId FK
    }
    VETERINER_MUSAITLIK {
        int Id PK
        int VeterinerId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
    }
    HIZMET_VETERINER {
        int HizmetlerId FK
        int VeterinerlerId FK
    }
    KULLANICI {
        string Id PK
        string Email
        string Rol "Admin / Veteriner / Uye"
    }
    EVCIL_HAYVAN {
        int Id PK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        double Kilo
        string SahipId FK
    }
    ASI_KAYDI {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
    }
    RANDEVU {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        datetime BaslangicZamani
        int SureDakika
        decimal Ucret
        int Durum "Bekliyor / Onaylandi / Reddedildi / Tamamlandi"
        string MuayeneNotu
        datetime OlusturmaTarihi
    }

    HIZMET ||--o{ HIZMET_VETERINER : "verilir"
    VETERINER ||--o{ HIZMET_VETERINER : "verir"
    VETERINER ||--o{ VETERINER_MUSAITLIK : "çalışma saatleri"
    KULLANICI |o--o| VETERINER : "giriş hesabı"
    KULLANICI ||--o{ EVCIL_HAYVAN : "sahibi"
    EVCIL_HAYVAN ||--o{ ASI_KAYDI : "aşıları"
    EVCIL_HAYVAN ||--o{ RANDEVU : "randevuları"
    HIZMET ||--o{ RANDEVU : "hizmet"
    VETERINER ||--o{ RANDEVU : "hekim"
```

- `KULLANICI` tablosu ASP.NET Core Identity'nin `AspNetUsers` / `AspNetRoles` / `AspNetUserRoles` tablolarıdır.
- `Randevu`, hizmetin **süre ve ücretini randevu anında kopyalar**; hizmetin fiyatı sonradan değişse bile eski randevular bozulmaz.
- Randevusu olan bir hizmet veya veteriner silinemez (`DeleteBehavior.Restrict`).

## Ekran Görüntüleri

**Ana sayfa**

![Ana sayfa](docs/ekran/01-ana-sayfa.jpg)

**Randevu alma:** hizmet ve tarih seçilince veterinerin boş saatleri listelenir; bir saate tıklanınca form jQuery ile dolar.

![Randevu alma](docs/ekran/02-randevu-al.jpg)

**Çakışma uyarısı:** seçilen saat, hizmet süresiyle birlikte başka bir randevuyla çakışırsa kullanıcı nedeniyle uyarılır.

![Çakışma uyarısı](docs/ekran/03-cakisma-uyarisi.jpg)

**Evcil hayvan detayı:** aşı geçmişi, yaklaşan aşılar (7 günden az kalanlar kırmızı), randevu ve muayene geçmişi.

![Evcil hayvan detayı](docs/ekran/04-hayvan-detay.jpg)

**Veteriner ekranı:** kendisine alınan randevular, durum filtresi ve onay/red butonları.

![Veteriner randevuları](docs/ekran/05-veteriner-randevular.jpg)

**Admin paneli**

![Admin paneli](docs/ekran/06-admin-paneli.jpg)

**Veteriner hekimler ve haftalık çalışma saatleri**

![Veterinerler](docs/ekran/07-veterinerler.jpg)

## REST API

Tüm uç noktalar entity yerine **DTO** döndürür (`Dtos/ApiDtos.cs`) ve sorgular LINQ ile yapılır.
Giriş gereken uç noktalarda tarayıcı çerezi **veya** `Authorization: Basic base64(eposta:sifre)` başlığı kullanılabilir.
Örnek isteklerin tamamı `VetKlinik/VetKlinik.http` dosyasındadır (Visual Studio'dan doğrudan gönderilebilir).

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/hizmetler` | herkes | Hizmet listesi |
| GET | `/api/veterinerler?uzmanlik=cerrahi` | herkes | Veterinerler (uzmanlığa göre filtre) |
| GET | `/api/veterinerler/uygun?hizmetId=1&tarih=2026-12-21` | herkes | Seçilen tarihte, seçilen hizmet için boş saati olan hekimler |
| GET | `/api/evcilhayvanlar/{id}/asilar` | giriş | Bir hayvanın aşı geçmişi ve yaklaşan aşıları (üye sadece kendi hayvanı) |
| GET | `/api/randevular?durum=Bekliyor` | giriş | Kullanıcının görebildiği randevular |
| POST | `/api/randevular` | üye | Yeni randevu |
| GET | `/api/raporlar/hizmetler?baslangic=…&bitis=…` | Admin | Hizmet türüne göre randevu sayısı ve ciro |

Dönen durum kodları: **200** başarılı, **201** oluşturuldu, **400** hatalı istek / uygun olmayan saat,
**401** giriş yok, **403** yetki yok, **404** kayıt yok (başkasının kaydı da 404 döner).

**Örnek 1 – Aşı takvimi**

```http
GET /api/evcilhayvanlar/1/asilar
Authorization: Basic ZGVuZW1lQHRlc3QuY29tOio=
```

```json
200 OK
{
  "hayvanId": 1,
  "hayvanAdi": "Pamuk",
  "tur": "Kedi",
  "gecmisAsilar": [
    { "id": 1, "asiAdi": "Kuduz", "yapildigiTarih": "2026-01-15T00:00:00", "sonrakiDozTarihi": "2027-01-15T00:00:00" },
    { "id": 2, "asiAdi": "Karma (KC)", "yapildigiTarih": "2025-12-18T00:00:00", "sonrakiDozTarihi": "2026-12-18T00:00:00" }
  ],
  "yaklasanAsilar": [
    { "id": 2, "asiAdi": "Karma (KC)", "yapildigiTarih": "2025-12-18T00:00:00", "sonrakiDozTarihi": "2026-12-18T00:00:00" },
    { "id": 1, "asiAdi": "Kuduz", "yapildigiTarih": "2026-01-15T00:00:00", "sonrakiDozTarihi": "2027-01-15T00:00:00" }
  ]
}
```

**Örnek 2 – Randevu oluşturma (201) ve çakışma (400)**

```http
POST /api/randevular
Authorization: Basic ...
Content-Type: application/json

{ "hayvanId": 1, "hizmetId": 2, "veterinerId": 1, "baslangic": "2026-12-21T10:30:00" }
```

```json
201 Created
Location: https://localhost:7180/api/randevular/3

{ "id": 3, "hayvan": "Pamuk", "hizmet": "Aşı", "veteriner": "Dr. Ayşe Yılmaz",
  "baslangic": "2026-12-21T10:30:00", "bitis": "2026-12-21T10:45:00", "ucret": 500.0, "durum": "Onay Bekliyor" }
```

Aynı saatlere çakışan ikinci bir istek:

```json
400 Bad Request
{ "mesaj": "Dr. Ayşe Yılmaz 10:30-10:45 arasında başka bir randevuda. Lütfen listeden uygun bir saat seçin." }
```

## MCP Sunucusu

- **Adres:** `https://localhost:7180/mcp` (Streamable HTTP)
- **Kimlik doğrulama:** `Authorization: Basic base64(eposta:sifre)` – sitedeki hesap bilgileri. Girişsiz istekler **401** alır.
- Araçlar MVC ve REST API ile **aynı** `RandevuService` iş kurallarını ve `KullaniciyaGore` yetki filtresini kullanır;
  her kullanıcı yalnızca kendi verisini görür.

| Araç | Tür | Açıklama |
|---|---|---|
| `hizmetler` | okuma | Hizmetleri id, süre, ücret ve veren hekimlerle listeler |
| `uygun_saatler(hizmetId, tarih)` | okuma | Seçilen tarihte, seçilen hizmet için boş hekim ve saatler |
| `asi_takvimi(hayvanAdi)` | okuma | Kullanıcının hayvanının geçmiş ve yaklaşan aşıları |
| `randevularim()` | okuma | Kullanıcının yaklaşan randevuları ve durumları |
| `randevu_olustur(hayvanAdi, hizmetId, veterinerId, tarihSaat)` | **yazma** | "Onay Bekliyor" durumunda randevu oluşturur; uygun değilse nedenini söyler |

Örnek araç çağrıları ve cevapları:

```text
asi_takvimi("Pamuk")
→ Pamuk (Kedi) aşı takvimi:
  Yaklaşan aşılar:
  - Karma (KC): 18 Aralık 2026 (2 gün sonra)
  - Kuduz: 15 Ocak 2027 (30 gün sonra)

randevu_olustur("Pamuk", 2, 1, "2026-12-21 10:35")
→ Randevu oluşturulamadı: Dr. Ayşe Yılmaz 10:30-10:45 arasında başka bir randevuda.

randevu_olustur("Pamuk", 2, 1, "2026-12-22 11:00")
→ Tamam: Pamuk için 22.12.2026 11:00-11:15 Aşı randevusu oluşturuldu (onay bekliyor). Randevu no: #4.
```

**MCP istemcisinden çağrı (MCP Inspector):** sunucuya Basic kimlik doğrulamasıyla bağlanıldı; solda sunucunun 5 aracı, ortada `asi_takvimi("Pamuk")` çağrısı ve sonucu görülüyor.

![MCP istemcisi](docs/ekran/08-mcp-istemci.png)

### MCP istemcisine bağlanma

**MCP Inspector** (Node.js gerekir):

```bash
npx @modelcontextprotocol/inspector
```

Açılan sayfada *Transport Type* = **Streamable HTTP**, *URL* = `https://localhost:7180/mcp`,
*Authentication / Header* = `Authorization: Basic <base64(eposta:sifre)>` girilir ve **Connect** ile bağlanılır.

**VS Code (Copilot Chat – Agent modu)** için `.vscode/mcp.json`:

```json
{
  "inputs": [
    { "type": "promptString", "id": "vetklinik-basic", "description": "base64(eposta:sifre)", "password": true }
  ],
  "servers": {
    "vetklinik": {
      "type": "http",
      "url": "https://localhost:7180/mcp",
      "headers": { "Authorization": "Basic ${input:vetklinik-basic}" }
    }
  }
}
```

Base64 değeri PowerShell ile üretilebilir:

```powershell
[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("eposta@ornek.com:sifre"))
```

## Geliştirme Süreci (Commit Geçmişi)

1. Proje iskeleti ve README
2. Veritabanı modelleri, DbContext ve ilk migration
3. Identity: üyelik, roller ve Admin hesabı
4. Admin paneli, hizmet yönetimi (CRUD) ve klinik bilgileri
5. Veteriner yönetimi, hizmet seçimi ve haftalık müsaitlik saatleri
6. Evcil hayvan ve aşı kayıtları (CRUD) ile sahiplik kontrolü
7. Randevu alma, uygun saatler ve çakışma kontrolü (RandevuService)
8. Randevu onay/red, muayene notu ve yeniden planlama
9. REST API (DTO, LINQ, raporlar) ve MCP sunucusu
10. Proje raporu (README), ER diyagramı ve ekran görüntüleri
