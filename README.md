# Eğitim Portalı

Eğitim Portalı, öğrencilerin kurslara kayıt olabildiği, kendi eğitimlerini takip edebildiği ve yöneticinin tüm sistemi tek panelden yönetebildiği bir ASP.NET Core MVC uygulamasıdır. Proje, İnternet Programcılığı I dersi final ödevi olarak geliştirilmiştir.

Sistem iki ayrı arayüz sunar. Genel tarafta ziyaretçi kursları ve duyuruları inceleyebilir, üye olabilir ve giriş yapabilir. Giriş yapan öğrenci yalnızca kendi kayıtlı olduğu kursları görür. Yönetici paneli ise kurs, duyuru, kullanıcı, rol ve kurs kayıtlarının kontrol edildiği bölümdür.

## Proje Tanıtım Videosu
https://www.youtube.com/watch?v=jwtBI5Xlobg

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 7)
- SQL Server ve Entity Framework Core
- Code-First yaklaşımı ve Migration
- Repository deseni
- ViewModel ve Mapping yapısı
- ASP.NET Identity ile üyelik sistemi
- Cookie tabanlı oturum ve rol yetkilendirmesi
- SignalR ile canlı duyuru
- AJAX ile kurs arama
- Bootstrap tabanlı yönetim ve kullanıcı arayüzü

## Temel Özellikler

### Genel arayüz
- Anasayfa, kurs kataloğu ve duyuru listesi
- Üye olma ve giriş yapma
- Öğrencinin kursa kayıt olması

### Kullanıcı paneli
- Öğrenci menüsünde Panelim, Öğrenimim, Kurs Kataloğu, İlerlemem, Sertifikalarım, Duyurular ve Profilim
- Kayıtlı kursların yalnızca ilgili öğrenciye gösterilmesi
- Kurs ilerlemesinin kaydedilmesi ve tamamlanan kurs için sertifika
- Katalogda AJAX ile kurs arama
- Kayıt bırakma işlemi

### Yönetici paneli
- Kurs ekleme, güncelleme ve silme
- AJAX ile anlık kurs arama
- Duyuru ekleme ve silme
- Kullanıcı listeleme ve silme
- Rol yönetimi: kullanıcı hesabını yönetici veya kullanıcı olarak güncelleme
- **Kurs Kayıtları** ekranında hangi öğrencinin hangi kursa kayıtlı olduğunun ayrı ayrı görülmesi

## Proje Mimarisi

Uygulama katmanlı bir yapıdadır:

- `Models`: veritabanı varlıkları
- `ViewModels`: ekranlara giden veri modelleri
- `Mappings`: model ile ViewModel arasındaki dönüşümler
- `Repositories`: veri erişim işlemleri
- `Controllers`: iş kuralları ve yönlendirmeler
- `Views`: genel, kullanıcı ve yönetici sayfaları
- `Hubs`: SignalR canlı duyuru bağlantısı

Giriş işlemi ASP.NET Identity üzerinden yapılır. Oturum cookie ile tutulur. Yetkisiz bir kullanıcı yönetici sayfasına gitmek istediğinde sistem onu giriş sayfasına yönlendirir. Giriş başarılı olduktan sonra yönetici yönetim paneline, öğrenci ise kullanıcı paneline geçer.

## Kurulum

1. SQL Server Express üzerinde `EgitimPortali` veritabanının oluşabilmesi için bağlantının hazır olması gerekir.
2. `Internet-1/appsettings.json` içindeki bağlantı cümlesi:

```
Server=localhost\SQLEXPRESS;Database=EgitimPortali;Trusted_Connection=True;TrustServerCertificate=True;
```

3. Projeyi Visual Studio 2022 ile açın ve `Internet-1` projesini çalıştırın.

## Demo Hesapları

| Rol | E-posta | Şifre |
| --- | --- | --- |
| Yönetici | admin@mail.com | 1234 |
| Öğrenci | irem@gmail.com | 1234 |
| Öğrenci | ayse@mail.com | 1234 |
| Öğrenci | mehmet@mail.com | 1234 |
| Öğrenci | elif@mail.com | 1234 |
