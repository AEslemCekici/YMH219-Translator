# 🌐 YMH219-Translator — Çok Dilli Sözlük ve Çeviri

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![API](https://img.shields.io/badge/API-MyMemory-4F46E5?style=for-the-badge)
![Durum](https://img.shields.io/badge/Durum-Tamamlandı-22C55E?style=for-the-badge)

Kullanıcının yazdığı metni bir çeviri web servisine (API) göndererek seçilen dile çeviren Windows Forms uygulaması. İstekler **HttpClient** ile **asenkron** gönderilir, böylece çeviri sürerken arayüz donmaz. Servisten gelen **JSON** cevabı çözümlenerek çeviri ekranda gösterilir.

> 📘 Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

---

## 📸 Ekran Görüntüleri

| Çeviri ekranı | İnternet yokken hata mesajı |
|:---:|:---:|
| ![Çeviri](screenshots/ceviri.png) | ![Hata mesajı](screenshots/hata-mesaji.png) |

| Dosyaya kaydedilen çeviri geçmişi |
|:---:|
| ![Geçmiş dosyası](screenshots/gecmis-dosyasi.png) |

---

## ✨ Temel Özellikler

- 🔤 Kaynak ve hedef dili **hazır dil menüsünden** seçme (13 dil)
- ⚡ **Asenkron (async/await)** çeviri — istek sürerken arayüz donmaz
- ⇄ Tek tıkla kaynak ve hedef dili (ve metinleri) yer değiştirme
- 🟢 Durum rozeti: Hazır / Çevriliyor / Çevrildi (eşleşme oranı) / Hata
- 🔢 Canlı bayt sayacı (servis sınırı 500 bayt) — sınır aşılınca kırmızıya döner
- ⌨️ **Ctrl + Enter** ile hızlı çeviri
- 📋 Çeviriyi panoya kopyalama
- 🔊 Çevrilen metni **sesli okutma** (hedef dile uygun Windows sesi seçilir)
- 🕘 **Çeviri geçmişi**: liste hâlinde gösterilir, uygulama kapanınca da saklanır (JSON); çift tıklayınca kayıt geri getirilir
- 💾 Geçmişi **.txt dosyasına kaydetme**
- 🛡️ Ağ, zaman aşımı, kota ve servis hatalarında **anlaşılır mesaj** — uygulama kapanmaz

---

## 🔌 Kullanılan API

**MyMemory Translation API** — ücretsiz ve **API anahtarı gerektirmez**. Bu yüzden depoda gizli bir anahtar bulunmaz.

        GET https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en

Cevaptaki `responseData.translatedText` alanı çeviri, `responseData.match` alanı eşleşme oranı olarak kullanılır.

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 | Programlama dili ve çatı |
| Windows Forms | Masaüstü arayüz |
| `System.Net.Http.HttpClient` | Web API isteği |
| `System.Text.Json` | JSON cevabını çözümleme, geçmişi kaydetme |
| async / await | Arayüzü bloklamadan çalışma |
| **System.Speech** (NuGet) | Çevrilen metni sesli okuma |

---

## 🧱 Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Görevi |
|---|---|
| `Dil.cs` | `Dil` sınıfı (kod + ad) ve hazır dil listesi `Diller` |
| `CeviriServisi.cs` | API'ye asenkron istek, JSON çözümleme ve hata yönetimi |
| `CeviriSonucu.cs` | Başarılı / hatalı çeviri sonucunu taşıyan sınıf |
| `CeviriGecmisi.cs` | `GecmisKaydi` ve geçmişi JSON'a kaydetme, .txt'ye aktarma |
| `MetinOkuyucu.cs` | Dile uygun sesle metni okuma |
| `Form1.cs` | Arayüz olayları ve görünüm |

---

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:

        git clone https://github.com/AEslemCekici/YMH219-Translator.git

2. `YMH219-Translator.sln` dosyasını **Visual Studio** ile açın.
3. NuGet paketleri otomatik geri yüklenir (gerekirse: Çözüme sağ tık → NuGet Paketlerini Geri Yükle).
4. **F5** ile çalıştırın.
5. Kaynak ve hedef dili seçin, metni yazın, **Çevir**'e basın.

> ⚠️ Uygulama **internet bağlantısı** gerektirir. Bağlantı yoksa uygulama kapanmaz, kullanıcıya bilgi mesajı gösterir.

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory tek istekte en fazla **500 bayt** metin kabul eder (Türkçe karakterler 2 bayt sayılır).
- Ücretsiz kullanımın **günlük kotası** vardır; kota dolunca uygulama bunu bildirir.
- Sesli okuma için hedef dilin Windows ses paketi yüklü olmalıdır; yoksa varsayılan ses kullanılır ve durum rozetinde belirtilir.
- Otomatik dil algılama yoktur; kaynak dil elle seçilir.
- Geçmiş dosyası: `%AppData%\YMH219-Translator\gecmis.json`

---

## 👩‍💻 Geliştirici

**Ayşe Eslem Çekici** — 250541026
Nesne Tabanlı Programlama (YMH 219)