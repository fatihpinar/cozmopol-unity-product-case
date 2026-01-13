# Cozmopol – Unity Product Case

Bu proje, Cozmopol Product Case için hazırlanmıştır. Proje kapsamında Unity üzerinden REST API tüketilerek ürün listeleme, ürün oluşturma, güncelleme ve silme akışları uygulanmıştır. Arayüz mobil landscape uyumludur ve farklı çözünürlüklerde bozulmayacak şekilde tasarlanmıştır.

---

## 1. Amaç

- Unity ile REST API entegrasyonu
- Product CRUD akışları
- Mobil landscape UI
- Responsive layout + safe area dikkate alınması
- Liste + Form + Silme onayı popup akışı

---

## 2. Teknolojiler

- Unity 2022.3+
- C#
- UnityWebRequest (HTTP)
- TextMeshPro
- Mockoon (Backend simülasyonu)

---

## 3. Model

id : string
name : string
companyName : string
imageUrl : string
price : number
isActive : boolean

---

## 4. API

Base URL:
http://localhost:3001


GET /products
GET /products/:id
POST /products
PUT /products/:id
DELETE /products/:id


## 5. Backend (Mockoon)

Projede gerçek backend yoktur. Mockoon ile simüle edilir.

- Mockoon persistent değildir, POST/PUT/DELETE işlemleri hafızada tutulmaz
- Uygulama akışları gerçekçi şekilde test edilir fakat değişiklikler Mockoon üzerinde kalıcı olmadığı için işlemlerin sonucu görüntülenemiyor. (Mockoon dosyasını revize etmedim olduğu gibi kullandım)

---

## 6. UI / UX

- Landscape çalışır
- Mobil ekranlarda test edilmiştir
- Safe Area uygulanmıştır (çentikli ekran desteği)
- Scrollable product list
- Inline form ile edit/create
- Popup ile delete confirmation

---

## 7. Kullanım Akışı

Uygulama açıldığında:

1. `/products` çağrılır, liste doldurulur
2. “Yeni Ürün” ile ürün ekleme formu açılır
3. Listedeki ürüne tıklayınca düzenleme formu açılır
4. “Sil” → “Onayla” ile ürün silme akışı tamamlanır
5. İşlemler sonrası liste yenilenir 

---

## 8. Kurulum

1. İletilen dosyayı import ederek Mockoon server’ı `3001` portunda çalıştırın
4. Unity projeyi açın
5. `Assets/Scenes/SampleScene.unity` sahnesini çalıştırın

---
