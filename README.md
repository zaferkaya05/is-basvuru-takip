# İş Başvuru Takip

İş başvurularını tek yerden takip etmek için geliştirilmiş bir **ASP.NET Core MVC** web uygulaması. Hangi şirkete, hangi platformdan, ne zaman başvurduğunu ve başvurunun hangi aşamada olduğunu kaydeder. Pano ekranında özet istatistikleri gösterir.

![Pano](docs/pano.png)

## Özellikler

- **CRUD işlemleri:** Başvuru ekleme, listeleme, detay görüntüleme, düzenleme ve silme
- **Arama, filtreleme ve sıralama:** Şirket, pozisyon veya şehre göre arama; duruma göre filtreleme; tarihe veya isme göre sıralama
- **Sayfalama:** Sorgu parametrelerini koruyan sayfa geçişleri
- **Pano (dashboard):** Toplam başvuru, son 7 gün, mülakat ve teklif sayısı, olumlu dönüş oranı; durum ve platform dağılımı (LINQ `GroupBy` ile)
- **CSV dışa aktarma:** Excel'de Türkçe karakterlerle doğru açılan UTF-8 (BOM'lu) CSV
- **Doğrulama:** Data Annotations ile sunucu ve istemci tarafında form doğrulama
- **Güvenlik:** Tüm POST işlemlerinde `ValidateAntiForgeryToken`, over-posting'e karşı `[Bind]`
- **Türkçe arayüz ve `tr-TR` kültürü** (tarih biçimleri, enum görünen adları)

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Dil / Çatı | C# 13, .NET 9, ASP.NET Core MVC |
| Veri erişimi | Entity Framework Core 9 (Code First) |
| Veritabanı | SQLite (connection string ile SQL Server'a geçirilebilir) |
| Arayüz | Razor Views, Bootstrap 5, partial view'lar |

## Proje Yapısı

```
Controllers/   HomeController (pano), BasvurularController (CRUD + CSV)
Data/          AppDbContext, örnek veri (SeedData)
Models/        Basvuru varlığı, BasvuruDurumu enum'u, ViewModel'ler
Helpers/       Enum görünen ad ve rozet rengi uzantıları
Views/         Razor sayfaları ve ortak partial'lar
```

## Çalıştırma

Gereksinim: [.NET 9 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/zaferkaya05/is-basvuru-takip.git
cd is-basvuru-takip
dotnet run
```

Uygulama ilk açılışta `basvurular.db` SQLite veritabanını oluşturur ve birkaç örnek kayıt ekler. Tarayıcıda konsolda yazan adresi açman yeterli.

## Ekran Görüntüleri

| Başvuru listesi | Yeni başvuru formu |
|---|---|
| ![Liste](docs/liste.png) | ![Form](docs/form.png) |

## Geliştirme Fikirleri

- Kullanıcı girişi (ASP.NET Core Identity) ile çok kullanıcılı yapı
- Mülakat tarihleri için hatırlatıcı
- REST API ve birim testleri
