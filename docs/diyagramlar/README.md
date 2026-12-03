# Kullanıcı yönetimi: use case diyagramları

FR-001 … FR-005 kapsamındaki 5 use case'in uçtan uca akış diyagramları.
Her diyagram 6 kulvardan oluşur: Kullanıcı · Angular · Api · Application · Infrastructure · PostgreSQL.

| Use case | draw.io | Önizleme |
|---|---|---|
| UC-01 Kayıt ol (`POST /api/Auth/register`) | [UC-01-Kayit-ol.drawio](UC-01-Kayit-ol.drawio) | ![](UC-01-Kayit-ol.png) |
| UC-02 Giriş yap (`POST /api/Auth/login`) | [UC-02-Giris-yap.drawio](UC-02-Giris-yap.drawio) | ![](UC-02-Giris-yap.png) |
| UC-03 Oturumu yenile (`POST /api/Auth/refresh`) | [UC-03-Oturumu-yenile.drawio](UC-03-Oturumu-yenile.drawio) | ![](UC-03-Oturumu-yenile.png) |
| UC-04 Çıkış yap (`POST /api/Auth/logout`) | [UC-04-Cikis-yap.drawio](UC-04-Cikis-yap.drawio) | ![](UC-04-Cikis-yap.png) |
| UC-05 Profilimi görüntüle (`GET /api/Auth/me`) | [UC-05-Profilimi-goruntule.drawio](UC-05-Profilimi-goruntule.drawio) | ![](UC-05-Profilimi-goruntule.png) |

`Linkra-Kullanici-Yonetimi-Use-Caseler.drawio`: beş diyagram tek dosyada, her biri ayrı sayfada.

## Açmak ve düzenlemek

draw.io (masaüstü) ya da app.diagrams.net → **Dosya → Aç** → `.drawio` dosyası.
PNG/PDF için: **Dosya → Dışa aktar**.

Bu klasör sadece dokümantasyondur, uygulamanın derlenmesini ya da çalışmasını etkilemez.
