# YMH219 – Key Event Logger (Eğitsel)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Windows Forms ile geliştirilmiş, **yalnızca kendi penceresi aktifken** basılan tuşları
`KeyDown` / `KeyUp` olaylarıyla yakalayıp zaman bilgisiyle listeleyen eğitsel bir uygulamadır.
Amaç; klavye olaylarının nasıl yakalandığını, olay bilgisinin sınıflar arasında nasıl taşındığını
ve dosya işlemlerini (`StreamWriter`) göstermektir.

> **Bu uygulama gerçek bir keylogger değildir.** Global keyboard hook kullanmaz, arka planda veya
> gizli çalışmaz, Windows ile otomatik başlamaz, başka uygulamalardan veri toplamaz ve hiçbir veriyi
> ağ üzerinden göndermez. Kayıtlar yalnızca kullanıcı isterse yerel bir `.txt` dosyasına yazılır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz |
| `System.IO.StreamWriter` | Kayıtların .txt dosyasına yazılması |
| LINQ | Tuş istatistiklerinin hesaplanması |

Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme" iş yükü)
ya da .NET 8 (veya daha yeni) SDK.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. `F5` ile derleyip çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/erenmente/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

## Temel Özellikler

- **Başlat / Durdur:** Kayıt durumu butonlarla kontrol edilir; kayıt kapalıyken tuşlar yakalanmaz.
- **Kayıt durumu göstergesi:** Renkli gösterge, durum yazısı ve pencere başlığı kaydın açık olup
  olmadığını gösterir. Pencere odağı kaybedildiğinde "tuşlar yakalanmıyor" uyarısı verilir.
- **Olay listesi:** Her kayıt `zaman | olay türü | tuş | değiştirici tuşlar` biçiminde ListBox'ta gösterilir.
- **KeyUp seçeneği:** İstenirse tuş bırakma (`KeyUp`) olayları da listelenir.
- **Temizle:** Onay alınarak ekrandaki tüm kayıtlar silinir.
- **.txt olarak kaydet:** Kayıtlar `SaveFileDialog` ile seçilen dosyaya UTF-8 olarak yazılır.
- **İstatistik:** Toplam tuş basımı ve en sık kullanılan 5 tuş anlık olarak gösterilir.
- **Hata yönetimi:** Dosya yazma hataları (izin yok, dosya kullanımda vb.) uygulamayı kapatmadan
  kullanıcıya bildirilir.

## Proje Yapısı

```
KeyEventLogger/
├── Program.cs                  # Giriş noktası
├── Forms/
│   ├── MainForm.cs             # Arayüz olayları (KeyDown, KeyUp, buton tıklamaları)
│   └── MainForm.Designer.cs    # Visual Studio tasarımcı kodu
├── Models/
│   ├── KeyEventType.cs         # KeyDown / KeyUp enum'u
│   └── KeyLogEntry.cs          # Tek bir tuş olayı kaydı
└── Services/
    ├── KeyEventRecorder.cs     # Kayıt durumu + kayıt listesi, EntryAdded olayı
    ├── LogFileService.cs       # .txt dosyasına yazma
    └── KeyStatistics.cs        # Toplam ve en sık tuş istatistikleri
```

**Sınıf tasarımı:** Form yalnızca arayüzle ilgilenir. Kayıt mantığı `KeyEventRecorder` sınıfındadır ve
yeni kayıt eklendiğinde `EntryAdded` olayını (event) tetikler; form bu olayı dinleyerek listeyi günceller.
Dosya işlemleri `LogFileService`, istatistik hesapları `KeyStatistics` sınıfındadır.

## Ekran Görüntüleri

| Kayıt yapılırken | Kayıtların .txt dosyasına kaydedilmesi |
|------------------|----------------------------------------|
| ![Kayıt yapılırken](docs/screenshots/01-kayit.png) | ![Dosyaya kaydetme](docs/screenshots/02-kaydet.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Tasarım gereği yalnızca uygulama penceresi odaktayken çalışır; pencere arka plandayken tuş yakalanmaz.
- Tuş adları Windows sanal tuş kodlarından (`Keys` enum) üretilir. Türkçe Q klavyedeki ş, ğ, ü, ö, ç gibi
  tuşlar `Oem1`, `Oemcomma` gibi sanal tuş adlarıyla görünür.
- `Alt+F4`, `Win` tuşu gibi işletim sistemi kısayollarının bir kısmı Windows tarafından işlendiği için
  uygulamaya ulaşmayabilir.
- Kayıt sırasında tuşlar diğer kontrollere iletilmez (ör. `Space` ile buton tıklanmaz); butonlar fare ile kullanılır.
- Olası geliştirme: kayıtları tarih/saat aralığına göre filtreleme.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
