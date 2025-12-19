# back-and-ogrenme ✅

Bu repo **StokTakipMVC** uygulamasının kaynak kodudur.

**Repo sahibi:** [ilyasbayar](https://github.com/ilyasbayar)

---

## Başlarken ✨
Kısa açıklama: proje .NET 10.0 ile hazırlanmıştır ve temel stok takibi işlevleri içerir.

### Gereksinimler
- .NET 10 SDK
- Visual Studio 2022/2023 veya VS Code
- (Opsiyonel) SQL Server / SQLite - proje migration'lar ile çalışır

## Projeyi çalıştırma 🔧
1. Depoyu klonla veya zaten yerelse dizine gir:
```bash
# Zaten yerel klasörde iseniz bu adımı atlayın
git clone https://github.com/ilyasbayar/back-and-ogrenme.git
cd back-and-ogrenme
```
2. Paketleri geri yükle ve uygulamayı çalıştır:
```bash
dotnet restore
dotnet build
dotnet run --project StokTakipMVC.csproj
```
Visual Studio kullanıyorsanız projeyi açıp F5 ile çalıştırabilirsiniz.

## Veritabanı ve Migrationlar 🗄️
EF Core migration'ları proje içinde bulunmaktadır. Yeni bir migration uygulamak için:
```bash
# Uygulama dizininde
dotnet ef database update --project StokTakipMVC.csproj
```
Yeni migration eklemek için:
```bash
dotnet ef migrations add YeniMigrationAdi --project StokTakipMVC.csproj
```

> Not: Local geliştirme ayarları ve gizli değerler `appsettings.Development.json` dosyasında tutulmamalı; bu dosya `.gitignore` tarafından yoksayılmaktadır.

## Katkıda bulunma 🤝
- Fork → branch oluştur → değişiklik yap → pull request gönder
- Test eklemeleri ve düzenlemeler için küçük, anlaşılır commit mesajları kullanın

## README, CI veya başka yönergeler istiyorsanız...
İsterseniz CI (GitHub Actions) için basit bir build + test workflow ekleyebilirim.

---

## Lisans 📄
Bu proje MIT lisansı ile lisanslanmıştır. Detaylar için `LICENSE` dosyasına bakın.

---

**İletişim:** https://github.com/ilyasbayar