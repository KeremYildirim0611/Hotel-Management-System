# 🏨 Hotel Management System (Otel Otomasyonu)

![C#](https://img.shields.io/badge/Language-C%23-239120) ![.NET](https://img.shields.io/badge/.NET-Framework-5C2D91) ![Database](https://img.shields.io/badge/Database-SQLite-003B57) ![Architecture](https://img.shields.io/badge/Architecture-WinForms-blue)

**Visual Programming** dersi kapsamında geliştirilmiş, modern otelcilik ihtiyaçlarını karşılayan, güvenli ve kullanıcı dostu bir masaüstü otomasyon projesidir.

---

## 📖 Proje Hakkında

Bu proje, C# ve SQLite kullanılarak geliştirilmiş kapsamlı bir **Otel Yönetim Sistemi**dir. Sistem, hiyerarşik bir kullanıcı yapısına (Admin ve Resepsiyonist) sahiptir ve otel içi operasyonların dijital ortamda hatasız yürütülmesini sağlar.

Projede **Panel Bazlı Navigasyon (Single Form - Multi Panel)** mimarisi kullanılarak, kullanıcıların form değiştirmeden (sayfa yenilemeden) tüm işlemleri tek bir pencere üzerinden hızlıca yapabilmesi sağlanmıştır. Ayrıca veri güvenliği için kullanıcı şifreleri veritabanında **SHA-256** algoritması ile hashlenerek saklanmaktadır.

---

## 🚀 Özellikler

### 🔐 Güvenlik & Mimari
- **SHA-256 Şifreleme:** Kullanıcı şifreleri veritabanında şifreli olarak tutulur.
- **Rol Bazlı Yetkilendirme:** Admin ve Resepsiyonist girişlerinde farklı arayüzler açılır.
- **Panel Mimarisi:** Akıcı ve hızlı kullanıcı deneyimi (UX) sağlayan tek form yapısı.

### 🛠 Yönetici (Admin) Paneli
Admin, sistemin tam kontrolüne sahiptir:
- **Personel Yönetimi:** Yeni resepsiyonist ekleme, düzenleme ve silme.
- **Oda Yönetimi:** Oda ekleme, fiyat güncelleme ve durum değiştirme.
- **Raporlama:** Tüm müşteri listesi ve rezervasyon geçmişini görüntüleme.
- **Ödeme Takibi:** Tarih aralığına göre yapılan ödemeleri filtreleme.

### 🛎 Resepsiyonist Paneli
Günlük operasyonlar için optimize edilmiştir:
- **Rezervasyon Yönetimi:** Yeni müşteri kaydı ve oda ataması.
- **Oda Durum Matrisi:** Renk kodları ile anlık doluluk takibi (🔴 Dolu, 🟢 Boş, 🟡 Kirli).
- **Check-In / Check-Out:** Giriş ve çıkış işlemlerinde otomatik fiyat hesaplama.
- **Müşteri Sorgulama:** Ad veya oda numarasına göre hızlı arama.

---

## 💻 Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1.  **Projeyi Klonlayın:**
    ```bash
    git clone [https://github.com/KeremYildirim0611/Hotel-Management-System.git](https://github.com/KeremYildirim0611/Hotel-Management-System.git)
    ```
2.  **Visual Studio ile Açın:**
    `HotelManagementSystem.sln` dosyasını Visual Studio 2019 veya 2022 ile açın.
3.  **Veritabanı Bağlantısı:**
    Proje **SQLite** kullandığı için ek bir sunucu kurulumuna gerek yoktur. `Debug` klasörü içerisindeki veritabanı dosyası otomatik olarak tanınacaktır.
4.  **Projeyi Derleyin (Build):**
    `CTRL + SHIFT + B` tuşlarına basarak projeyi derleyin.
5.  **Çalıştırın:**
    `F5` tuşuna basarak uygulamayı başlatın.

---

## 🧰 Kullanılan Teknolojiler

| Teknoloji | Açıklama |
| :--- | :--- |
| **C#** | Ana programlama dili |
| **Windows Forms** | Kullanıcı arayüzü (GUI) |
| **SQLite** | Yerel veritabanı yönetimi |
| **ADO.NET** | Veritabanı bağlantı mimarisi |
| **SHA-256** | Şifreleme algoritması |
| **Visual Studio** | Geliştirme ortamı (IDE) |

---

## 👤 Geliştirici

**Kerem YILDIRIM**
- **Bölüm:** Bilgisayar Mühendisliği (%30 İngilizce)
- **Ders:** Visual Programming

---

> Bu proje eğitim amaçlı geliştirilmiştir. İzinsiz kopyalanması veya ticari amaçla kullanılması yasaktır.
