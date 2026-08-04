# Location API — PostgreSQL & PostGIS

ASP.NET Core, PostgreSQL ve PostGIS kullanılarak geliştirilmiş konum yönetimi Web API projesidir.

Uygulama; enlem ve boylam bilgileriyle konum oluşturma, konumları listeleme, güncelleme ve silme işlemlerini destekler. Girilen koordinatlar ayrıca PostGIS uyumlu `Point` geometrisine ve WKT formatına dönüştürülerek veri tabanında saklanır.

## Özellikler

- Konum kayıtlarını listeleme
- Kimliğe göre konum getirme
- Yeni konum oluşturma
- Mevcut konumu güncelleme
- Konum silme
- Enlem ve boylamdan geometrik nokta oluşturma
- WKT formatında konum saklama
- PostgreSQL ve PostGIS entegrasyonu
- Entity Framework Core ile veri erişimi
- Swagger/OpenAPI desteği
- Asenkron CRUD işlemleri

## Kullanılan Teknolojiler

- .NET 8
- ASP.NET Core Web API
- C#
- Entity Framework Core
- PostgreSQL
- PostGIS
- Npgsql
- NetTopologySuite
- Swagger / OpenAPI

## Mekânsal Veri Yapısı

Yeni bir konum oluşturulduğunda enlem ve boylam değerleri kullanılarak bir `Point` geometrisi oluşturulur.

```csharp
new Point(longitude, latitude)
{
    SRID = 4326
};
```

Projede kullanılan `4326` SRID değeri, WGS 84 coğrafi koordinat sistemini temsil eder.

Konum verisi hem geometri hem de WKT biçiminde saklanır:

```text
POINT(32.8597 39.9334)
```

## Veri Modeli

`locations` tablosunda kullanılan temel alanlar:

| Alan | Açıklama |
|---|---|
| `id` | Konum kimliği |
| `name` | Konum adı |
| `latitude` | Enlem değeri |
| `longitude` | Boylam değeri |
| `created_at` | Oluşturulma tarihi |
| `wkt` | Well-Known Text konum gösterimi |
| `geom` | PostGIS Point geometrisi |

## API Endpointleri

Temel adres:

```text
/api/locations
```

| Metot | Endpoint | Açıklama |
|---|---|---|
| `GET` | `/api/locations` | Bütün konumları listeler |
| `GET` | `/api/locations/{id}` | Kimliğe göre konum getirir |
| `POST` | `/api/locations` | Yeni konum oluşturur |
| `PUT` | `/api/locations/{id}` | Konumu günceller |
| `DELETE` | `/api/locations/{id}` | Konumu siler |

## Örnek Konum Ekleme İsteği

```json
{
  "name": "Ankara",
  "latitude": 39.9334,
  "longitude": 32.8597
}
```

API, koordinatlardan otomatik olarak WKT ve PostGIS geometrisi üretir.

## Proje Yapısı

```text
LocationApi-PostgreSQL-PostGIS/
├── LocationApi/
│   ├── Controllers/
│   │   ├── LocationsController.cs
│   │   └── WeatherForecastController.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Models/
│   │   └── Location.cs
│   ├── Properties/
│   ├── Program.cs
│   ├── LocationApi.csproj
│   ├── appsettings.json
│   └── appsettings.Development.json
├── LocationApi.sln
├── .gitignore
└── README.md
```

## Gereksinimler

Projeyi çalıştırmak için:

- .NET 8 SDK
- PostgreSQL
- PostGIS eklentisi
- Git

## Kurulum

Projeyi klonlayın:

```powershell
git clone https://github.com/ilginbor/LocationApi-PostgreSQL-PostGIS.git
cd LocationApi-PostgreSQL-PostGIS
```

Bağımlılıkları yükleyin:

```powershell
dotnet restore .\LocationApi.sln
```

PostgreSQL veri tabanınızda PostGIS eklentisini etkinleştirin:

```sql
CREATE EXTENSION IF NOT EXISTS postgis;
```

`LocationApi/appsettings.json` dosyasındaki bağlantı bilgisini kendi PostgreSQL ayarlarınıza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=locationdb;Username=postgres;Password=PAROLANIZ"
  }
}
```

## Projeyi Çalıştırma

```powershell
dotnet run --project .\LocationApi\LocationApi.csproj
```

Uygulama çalıştığında terminalde gösterilen adres üzerinden Swagger arayüzünü açabilirsiniz:

```text
https://localhost:<PORT>/swagger
```

## Mimari Akış

```text
HTTP İsteği
     |
     v
LocationsController
     |
     v
Entity Framework Core
     |
     v
PostgreSQL + PostGIS
```

## Geliştirilebilecek Özellikler

- Belirli bir yarıçap içindeki konumları sorgulama
- En yakın konumu bulma
- Polygon içinde kalan noktaları listeleme
- GeoJSON desteği
- Sayfalama ve filtreleme
- DTO ve servis katmanı
- Global hata yönetimi
- Birim ve entegrasyon testleri
- Docker desteği
- JWT tabanlı kimlik doğrulama

## Hazırlayan

**Ilgın Bor**

Bilgisayar Mühendisliği öğrencisi  
Yapay zekâ, veri bilimi, siber güvenlik ve coğrafi bilgi sistemleri alanlarıyla ilgileniyorum.
