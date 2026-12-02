# 🌍 Traversal – Seyahat ve Rezervasyon Platformu

Traversal; kullanıcıların seyahat rotalarını inceleyebildiği, destinasyonlar hakkında detay alabildiği ve online rezervasyon oluşturabildiği çok katmanlı bir web uygulamasıdır. Proje, **ASP.NET Core 5.0** kullanılarak **N-Tier Architecture (Çok Katmanlı Mimari)** yaklaşımıyla geliştirilmiştir.

---

## 🛠️ Kullanılan Teknolojiler ve Mimari

### Backend & Mimari Yaklaşımlar
- **Framework:** ASP.NET Core 5.0 MVC & RESTful Web API
- **Mimari & Desenler:** N-Tier Architecture, CQRS, MediatR, Repository Pattern, Unit of Work, Dependency Injection
- **Veritabanı & ORM:** Microsoft SQL Server, Entity Framework Core, LINQ
- **Kimlik & Güvenlik:** ASP.NET Core Identity, Authentication & Authorization, Session Management
- **Yardımcı Kütüphaneler:** AutoMapper (DTO & ViewModel dönüşümleri), FluentValidation, SignalR, Serilog / Logging

### Frontend
- HTML5, CSS3, Bootstrap
- JavaScript, jQuery, AJAX
- Razor View & ViewComponent

### Araçlar & Raporlama
- Swagger & Postman (API test ve dokümantasyon)
- EPPlus / iTextSharp (Excel ve PDF raporlama işlemleri)

---

## 🏗️ Proje Mimarisi

Proje, Separation of Concerns ilkesine uygun olarak katmanlı yapıda kurgulanmıştır:
- **EntityLayer:** Veritabanı varlıkları ve ilişkileri
- **DataAccessLayer:** Repository implementasyonları, DbContext ve veritabanı erişim işlemleri
- **BusinessLayer:** İş kuralları, servisler ve FluentValidation doğrulamaları
- **DTOLayer:** Katmanlar arası veri transfer nesneleri
- **SignalRApi:** Gerçek zamanlı veri iletişimi sağlayan Web API katmanı
- **TraversalCoreProje (UI):** MVC arayüzü, Areas (Admin / Member), CQRS yapıları ve ViewComponent'ler

---

## ✨ Öne Çıkan Özellikler

### 👤 Üye Paneli (Member Area)
- Üye kayıt, giriş ve profil güncelleme işlemleri
- Destinasyon listeleme, detay inceleme ve yorum yapma
- Aktif, geçmiş ve onay bekleyen rezervasyonların takibi
- Rehber başvurusu ve duyuru görüntüleme

### 🛠️ Yönetici Paneli (Admin Area)
- Dashboard üzerinden anlık istatistik ve grafik takibi
- Destinasyon, rehber, duyuru ve yorum yönetimi 
- Rezervasyon onay/iptal süreçleri
- Kullanıcı ve rol bazlı yetkilendirme
- Dinamik PDF ve Excel çıktı alma

### 🔧 Öne Çıkan Teknik Uygulamalar
- **CQRS & MediatR:** Okuma ve yazma işlemlerinin birbirinden ayrıştırılması
- **AJAX & Cascading Dropdown:** Sayfa yenilenmeden dinamik veri yükleme ve bağımlı açılır listeler
- **SignalR:** API üzerinden anlık veri akışı ve bildirim altyapısı

---

## 📸 Proje Ekran Görüntüleri

### 🗄️ Veri Tabanı Diyagramı
<div align="center">
  <img width="900" alt="Diagram" src="https://github.com/user-attachments/assets/9cae86c2-6960-4cdf-896c-b32abfdb3b26" />
</div>

<br/>

### 🔐 Giriş & Kayıt Ekranları
<details open>
<summary><b>Görselleri Görüntüle / Gizle (2 Ekran)</b></summary>
<br/>

| Giriş Yap (Login) | Kayıt Ol (Register) |
| :---: | :---: |
| <img alt="login" src="https://github.com/user-attachments/assets/52083ef4-8adb-48c9-859e-8838bf770d3f" /> | <img alt="register" src="https://github.com/user-attachments/assets/68d34efd-99b3-41de-8669-9ef21e79e97f" /> |

</details>

<br/>

### 🏠 Ana Sayfa ve Vitrin
<details>
<summary><b>Görselleri Görüntüle / Gizle (14 Ekran)</b></summary>
<br/>

| Slider Alanı | Popüler Rotalar - 1 |
| :---: | :---: |
| <img alt="1HPSlider" src="https://github.com/user-attachments/assets/0bd494e5-e94c-462a-921f-b55b33f60ff9" /> | <img alt="2HPPopular" src="https://github.com/user-attachments/assets/f1fa110f-fb7e-4042-a34f-d6017c08ea98" /> |
| **Popüler Rotalar - 2** | **İstatistikler ve Öne Çıkanlar** |
| <img alt="3HPPopular2" src="https://github.com/user-attachments/assets/e49b83cf-ab25-4c04-b4c8-da5052bdf061" /> | <img alt="4HPStat" src="https://github.com/user-attachments/assets/272237b5-12d2-4d6a-9c97-0878c9a6de02" /> |
| **Öne Çıkanlar** | **Müşteri Yorumları** |
| <img alt="5HPMore" src="https://github.com/user-attachments/assets/915c1dc9-d92e-42d2-9634-1e53f9a7c5cf" /> | <img alt="6HPComment" src="https://github.com/user-attachments/assets/484a2f03-0e8e-4d7d-82f6-3716eb1e1ee7" /> |
| **Footer Alanı** | **Tüm Rotalar - 1** |
| <img alt="7HPFooter" src="https://github.com/user-attachments/assets/4f824783-05ec-4ba4-b4d4-f43be00c1785" /> | <img alt="AllRoutes1" src="https://github.com/user-attachments/assets/20fcc25d-0900-4027-8dcf-72ff3d13cc9b" /> |
| **Tüm Rotalar - 2** | **Rota & Blog Detayı - 1** |
| <img alt="AllRoutes2" src="https://github.com/user-attachments/assets/8613b898-f5d3-4fec-bdda-944a0f41d042" /> | <img alt="BlogDetail1" src="https://github.com/user-attachments/assets/cd0680a0-305c-4eaa-b528-93e628c78cb8" /> |
| **Rota & Blog Detayı - 2** | **Rota & Blog Detayı - 3** |
| <img alt="BlogDetail2" src="https://github.com/user-attachments/assets/10d9a92f-9e22-4bc2-88a5-fa5aedda01ac" /> | <img alt="BlogDetail3" src="https://github.com/user-attachments/assets/333471e7-55e9-47e0-b3ee-d509d09d2f1c" /> |
| **Rehberlerimiz** | **İletişim Sayfası** |
| <img alt="Guides" src="https://github.com/user-attachments/assets/7dafb9a9-7426-424c-bbb7-73cb2b9f5e66" /> | <img alt="Contact" src="https://github.com/user-attachments/assets/78f5baca-f352-4d7e-8eb2-bd417fe82099" /> |

</details>

<br/>

### 🛠️ Yönetici Paneli (Admin Area)
<details>
<summary><b>Görselleri Görüntüle / Gizle (5 Ekran)</b></summary>
<br/>

| Admin Dashboard | Rota Yönetimi |
| :---: | :---: |
| <img alt="AdminDashboard" src="https://github.com/user-attachments/assets/fa067a49-ce73-4ff8-b348-c499642286dc" /> | <img alt="AdminRoutes" src="https://github.com/user-attachments/assets/f1c82ea8-f5a5-4eb6-837a-cc4ebd835a7d" /> |
| **Rehber Yönetimi** | **Gelen Mesajlar** |
| <img alt="AdminGuides" src="https://github.com/user-attachments/assets/ee9ccb71-2711-4941-9ed8-c572326ed958" /> | <img alt="AdminMessage" src="https://github.com/user-attachments/assets/4cc91559-578c-4fcc-950c-6233f23df7d8" /> |

<div align="center">
  <b>Rol Yönetimi</b><br/>
  <img width="750" alt="AdminRole" src="https://github.com/user-attachments/assets/102132fb-dfdc-4cb1-97d7-09733994724b" />
</div>

</details>

<br/>

### 👤 Üye Paneli (Member Area)
<details>
<summary><b>Görselleri Görüntüle / Gizle (6 Ekran)</b></summary>
<br/>

| Profil Bilgileri | Son Rotalar |
| :---: | :---: |
| <img alt="MemberProfile" src="https://github.com/user-attachments/assets/0e016205-941a-4d7c-bc03-2aff0631da53" /> | <img alt="LastRoutes" src="https://github.com/user-attachments/assets/2ee8cb01-5d3c-4ee1-85a5-e167e060631b" /> |
| **Aktif Rotalar** | **Yeni Rezervasyon Oluşturma** |
| <img alt="ActiveRoutes" src="https://github.com/user-attachments/assets/3843cbe6-cace-4b03-9304-fa2c71063104" /> | <img alt="NewReservation" src="https://github.com/user-attachments/assets/647a9941-107d-4c68-8038-1231d9dcc8fa" /> |
| **Onay Bekleyen Rezervasyonlar** | **Aktif Rezervasyonlar** |
| <img alt="Awaiting approval" src="https://github.com/user-attachments/assets/99813f71-a4f8-4a6a-9113-5dece60c358b" /> | <img alt="Active" src="https://github.com/user-attachments/assets/774d6dcb-9d6a-438f-b027-b4bf64c1b591" /> |

</details>

<br/>

### ⚠️ Hata Sayfası (404)
<div align="center">
  <img width="850" alt="ErrorPage" src="https://github.com/user-attachments/assets/18f329a9-eb5f-4dd0-a3a2-726e2e4ffe6e" />
</div>

---

## 🎓 Eğitim ve Kaynak
Bu proje, Murat Yücedağ tarafından hazırlanan **Traversal Rezervasyon Core Projesi** eğitim serisi temel alınarak ASP.NET Core ekosistemindeki kurumsal mimari yaklaşımları uygulamalı olarak deneyimlemek amacıyla geliştirilmiştir.
- **Eğitim Serisi:** [Traversal Projesi – YouTube](https://www.youtube.com/playlist?list=PLKnjBHu2xXNMK5MBogdXmsXVi3K_eEZT5)
