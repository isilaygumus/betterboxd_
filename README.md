# Google Drive Linki: https://drive.google.com/drive/folders/1E0VSMYm70SKKY5yhSfuC2n-smSPyk786?usp=sharing

# betterboxd

Letterboxd'den ilham alarak geliştirdiğimiz bir film sitesi. Filmlere göz atabilir, izlediğin filmleri işaretleyip puan ve yorum verebilir, favorilerini seçebilir, izleme listesi ve kendi film listelerini tutabilirsin. Site aynı zamanda mobil uygulamamıza ([betterboxd_ios](https://github.com/isilaygumus/betterboxd_ios)) REST API sağlıyor.

ASP.NET Core Razor Pages, Entity Framework Core ve PostgreSQL ile geliştirildi. Film bilgileri ve afişler TMDB'den geliyor.

## Kullanılan teknolojiler

- ASP.NET Core Razor Pages (.NET 10)
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- ASP.NET Core Identity (site girişi, çerez) ve JWT (mobil uygulama için API girişi)
- Swagger (API belgeleri, geliştirme ortamında)
- Bootstrap 5
- TMDB API (film bilgileri ve afişler)

## Kurulum

### 1. Gerekenler

- .NET 10 SDK
- PostgreSQL (yerelde, varsayılan port 5432)
- EF Core araçları: `dotnet tool install --global dotnet-ef`
- Bir TMDB API anahtarı (themoviedb.org hesabından ücretsiz alınıyor)

### 2. Gizli ayarlar (User Secrets)

Şifreler ve anahtarlar depoda tutulmuyor; her geliştirici kendi bilgisayarında User Secrets ile tanımlıyor. Proje klasöründe:

```
dotnet user-secrets set "ConnectionStrings:BetterboxdContext" "Host=localhost;Port=5432;Database=betterboxd;Username=postgres;Password=<postgres şifren>"
dotnet user-secrets set "Tmdb:ApiKey" "<TMDB anahtarın>"
dotnet user-secrets set "Jwt:Key" "<en az 32 karakterlik rastgele bir metin>"
dotnet user-secrets set "SeedAdmin:Email" "<admin e-postası>"
dotnet user-secrets set "SeedAdmin:Password" "<admin şifresi>"
```

- `Jwt:Key` 32 karakterden kısaysa uygulama açılmaz.
- `SeedAdmin` ile verilen hesap ilk açılışta otomatik oluşturulur ve Admin rolü alır.

### 3. Veritabanı ve çalıştırma

```
dotnet ef database update
dotnet run --launch-profile http
```

- Site http://localhost:5277 adresinde açılır, API belgeleri http://localhost:5277/swagger adresinde.
- Veritabanında hiç film yoksa ilk açılışta TMDB'den popüler filmler, ardından hazır listelerin filmleri otomatik aktarılır. TMDB anahtarı yoksa ya da internet kapalıysa site yine açılır, sadece filmler gelmez.
- Mobil uygulamayı Android emülatöründe denerken siteyi `http` profiliyle çalıştırın: `https` profilindeki yönlendirme emülatörün bağlantısını bozuyor.

## Özellikler

### Filmler

- **Ana sayfa:** En yüksek puanlı filmler, son eklenen filmler ve tüm filmlerin listesi. Filmler ortak bir kart bileşeniyle gösteriliyor. (Zeynep Nida Erdem)
- **Arama:** Her sayfanın üstündeki arama çubuğuyla film adına göre arama. (Zeynep Nida Erdem)
- **Film detay sayfası:** Afiş, açıklama, yönetmen, tür, puan ve yorumlar. (Berna Demirer) Altta aynı türden filmler var; telefonda tek satırda 4 film görünüyor, kalanlar yana kaydırılınca geliyor. (Zeynep Nida Erdem)
- **Yorumlar ve puan:** Yorum yazma ve silme. Film puanı, filme yorum yapıldıktan sonra yorumların ortalamasıyla güncelleniyor. (Berna Demirer, Işılay Gümüş) Bütün yorumlar silinince puan TMDB'den gelen (ya da adminin verdiği) puana geri dönüyor. (Zeynep Nida Erdem)
- **TMDB bağlantısı:** Film bilgileri ve afişler TMDB'den çekiliyor, boş veritabanı açılışta otomatik dolduruluyor. (Berna Demirer)

### Kullanıcı

- **Kayıt ve giriş:** Identity ile e-posta ya da kullanıcı adıyla giriş, kayıt, çıkış ve form doğrulamaları. (Işılay Gümüş) Identity hata mesajları (kullanılan ad, zayıf şifre vb.) Türkçe. (Zeynep Nida Erdem)
- **Film eylem paneli:** Film sayfasında dört düğme:
  - **İzlendi:** İsteğe bağlı yarım yıldızlı puan ve yorumla kaydediliyor.
  - **Favori:** En fazla 4 film.
  - **İzleme listesi** ve **Listeye ekle:** Birden fazla liste seçilebiliyor.

  (Zeynep Nida Erdem; izleme listesi ve listeye ekle: Berna Demirer)
- **İzleme listesi sayfası:** İzlemek istediğin filmler. (Berna Demirer)
- **Profil:** Tasarım Berna Demirer. Gerçek verilerle (Zeynep Nida Erdem):
  - favori filmler
  - son izlenenler
  - son yorumlar
  - listeler
  - izleme listesi
  - izlenen, yorum ve liste sayıları
- **Profil düzenleme** (`/Profil/Duzenle`): Kullanıcı adı ve e-posta değiştirme, mevcut şifreyle şifre değiştirme. Profildeki "Profili düzenle" düğmesiyle açılıyor. (Zeynep Nida Erdem)
- **Listeler:** Kullanıcıların kendi listeleri (oluşturma, düzenleme, film ekleme/çıkarma, silme). Herkese açık hazır listeler de var: Oscar 2026 adayları, türler, yönetmenler, dönemler. (Zeynep Nida Erdem)

### Admin

- **Admin paneli:** Yalnızca Admin rolü girebiliyor. Film tablosu, TMDB'den film ekleme, düzenleme ve onay penceresiyle silme. (Işılay Gümüş)
- Admin her yorumu silebiliyor. (Işılay Gümüş)

### Tasarım

- Koyu tema ve renkler. (Berna Demirer, Işılay Gümüş)
- **Sol menü:** Her sayfada solda sabit duruyor ve bulunduğun sayfa işaretli görünüyor. Dar ekranda gizleniyor, üstteki ☰ düğmesiyle açılıyor. (Zeynep Nida Erdem)
- **Mobil uyum:** Profil, film detay ve liste sayfaları 375 px genişlikte düzenlendi. Afiş ızgaraları telefonda 2 sütuna iniyor, film eylem paneli alta geçiyor. (Zeynep Nida Erdem)

## API (mobil uygulama için)

Giriş isteyen uçlar JWT ister: `POST /api/users/login` ile alınan token, `Authorization: Bearer <token>` başlığıyla gönderilir. Bütün uçlar ve örnek istekler Swagger'da.

| Uç | Ne yapar |
|---|---|
| `POST /api/users/register`, `POST /api/users/login`, `GET /api/users/me` | Kayıt, giriş (token döner), oturumdaki kullanıcı |
| `GET /api/movies`, `GET /api/movies/{id}` | Filmler (`genreId` ile türe göre süzülebilir) |
| `POST/PUT/DELETE /api/movies` | Film ekleme, düzenleme, silme (Admin) |
| `GET /api/genres` | Türler (ekleme/düzenleme/silme Admin) |
| `GET /api/reviews` | Yorumlar; `movieId` verilmezse bütün yorumlar |
| `POST/PUT/DELETE /api/reviews` | Yorum ekleme, düzenleme, silme (sahibi; silmede Admin de) |
| `GET/POST/DELETE /api/watchlist` | İzleme listesi |
| `GET/POST/PUT/DELETE /api/lists` | Kullanıcının listeleri ve listelere film ekleme/çıkarma |
| `GET /api/lists/with-movie/{movieId}` | Filmin bulunduğu listeler |
| `GET /api/me/movies/{movieId}` | Filmin kullanıcıya göre durumu (izlendi, favori, izleme listesi, listede) |
| `POST/DELETE /api/me/movies/{movieId}/watched` | İzlendi işaretleme/kaldırma |
| `POST/DELETE /api/me/movies/{movieId}/favorite` | Favori ekleme/çıkarma (en fazla 4) |
| `GET /api/profile` | Profil verileri |
| `PUT /api/profile` | Kullanıcı adı ve e-posta değiştirme |
| `POST /api/profile/password` | Şifre değiştirme (mevcut şifre gerekli) |
| `POST /api/admin/import/tmdb` | TMDB'den film aktarma (Admin) |

Yazan: SQL Server'dan PostgreSQL'e geçiş, Movies ve Genres API'leri, Swagger: Berna Demirer. JWT, Reviews, Watchlist ve Lists API'leri: Işılay Gümüş. İzlendi, favori, profil ve profil düzenleme uçları: Zeynep Nida Erdem.
