# CoffeeApp API

Koppee temalı kahve dükkânı sitesinin ve admin panelinin kullandığı .NET 8 Web API projesi. JWT ile kimlik doğrulama ve rol bazlı yetkilendirme içerir.

Angular arayüzü: [CoffeeAppClient](https://github.com/nrglelml/CoffeeAppClient)

## Kullanılan teknolojiler

- .NET 8 Web API
- Entity Framework Core 8 ve SQL Server
- ASP.NET Core Identity
- JWT Bearer Authentication
- Mapster (entity ve DTO eşleme)
- Swagger

## Kurulum

Gerekenler: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) ve SQL Server (Express veya LocalDB yeterli).

### 1. Projeyi indirin

```bash
git clone https://github.com/nrglelml/CoffeeAppServer.git
cd CoffeeAppServer/CoffeeApp.API
```

### 2. Ayar dosyalarını oluşturun

Gerçek ayar dosyaları repoda yoktur. Örnek dosyaları kopyalayın:

```powershell
Copy-Item appsettings.Example.json appsettings.json
Copy-Item appsettings.Example.Development.json appsettings.Development.json
```

`appsettings.json` içinde şunları kendinize göre düzenleyin:

| Alan | Açıklama |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server bağlantınız |
| `AdminUser` | İlk açılışta oluşturulacak admin hesabı. Şifre en az 6 karakter olmalı; büyük harf, küçük harf, rakam ve sembol içermeli |
| `JwtOptions:Key` | Token imzalama anahtarı, en az 32 karakter |
| `CorsOrigins` | API'ye erişecek arayüzün adresi |

Örnek bağlantı:

```json
"DefaultConnection": "Server=localhost;Database=CoffeeAppDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Geliştirme ortamında `appsettings.Development.json` içindeki değerler önceliklidir. Örneğin token süresi (`ExpiredInMinutes`) oradan okunur.

### 3. Veritabanını oluşturun

```bash
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update
```

Visual Studio kullanıyorsanız Package Manager Console'da `Update-Database` yeterlidir.

### 4. Çalıştırın

```bash
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

API `https://localhost:7000`, Swagger `https://localhost:7000/swagger` adresinde açılır. `Admin` rolü ve `AdminUser` hesabı ilk açılışta kendiliğinden oluşur.

## Yetkilendirme

1. `POST /api/auth/login` ile giriş yapın, cevaptaki `token` değerini alın.
2. İsteklere `Authorization: Bearer {token}` başlığını ekleyin. Swagger'da **Authorize** düğmesine token'ı yapıştırmanız yeterlidir.

Token gönderilmezse veya geçersizse **401**, kullanıcı Admin değilse **403** döner.

Controller'lar `BaseAdminController`'dan türer ve varsayılan olarak yalnızca Admin'e açıktır. Herkese açık olanlar `[AllowAnonymous]` ile ayrıca işaretlenir.

## Endpoint'ler

### Vitrin içerikleri

`GET` ile listeleme herkese açıktır. `GET /{id}`, `POST`, `PUT` ve `DELETE /{id}` yalnızca Admin içindir.

| Adres | İçerik |
|---|---|
| `/api/categories` | Menü kategorileri |
| `/api/products` | Ürünler |
| `/api/banners` | Ana sayfa bannerları |
| `/api/abouts` | Hakkımızda |
| `/api/services` | Hizmetler |
| `/api/testimonials` | Müşteri yorumları |
| `/api/offers` | Kampanyalar |
| `/api/contactinfos` | İletişim bilgileri |
| `/api/workinghours` | Çalışma saatleri |
| `/api/socialmedias` | Sosyal medya hesapları |

### Ziyaretçi formları

`POST` herkese açıktır, diğer işlemler yalnızca Admin içindir.

| Adres | İçerik | Admin işlemleri |
|---|---|---|
| `/api/reservations` | Masa rezervasyonu | Listeleme, güncelleme, silme |
| `/api/contactmessages` | İletişim mesajı | Listeleme, okundu bilgisi, silme |
| `/api/subscribers` | Bülten aboneliği | Listeleme, silme |

### Diğer

| İstek | Yetki | Açıklama |
|---|---|---|
| `POST /api/auth/login` | Herkese açık | Token üretir |
| `PUT /api/auth/change-password` | Admin | Şifre değiştirir |
| `POST /api/images` | Admin | Görsel yükler (JPG, PNG, WEBP; en fazla 2 MB) ve adresini döner |

## Bilinmesi gerekenler

- İçinde ürün olan kategori silinemez, API **409** döner.
- Aynı e-posta bültene ikinci kez kaydedilemez, API **409** döner.
- Rezervasyon tarihi ileri bir tarih olmalıdır. Durum ve kayıt tarihi sunucuda belirlenir.
- Yüklenen görseller `wwwroot/images` klasöründe tutulur.
- Admin hesabı oluştuktan sonra `AdminUser` içindeki şifreyi değiştirmek hesabı etkilemez. Şifre admin panelinden değiştirilir.

## Klasör yapısı

```
CoffeeApp.API
├── Context       Veritabanı bağlamı
├── Controllers   Endpoint'ler
├── DTOs          İstek ve cevap modelleri, doğrulama kuralları
├── Entities      Veritabanı tabloları
├── Migrations    Veritabanı değişiklikleri
├── Options       JWT ayarları
├── Services      Token üretimi
└── wwwroot       Yüklenen görseller
```
