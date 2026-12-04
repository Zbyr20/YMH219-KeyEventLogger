# YMH219 – Key Event Logger (Eğitsel Klavye Olayı Kaydedici)

Windows Forms'ta klavye olaylarının (**KeyDown, KeyUp, KeyPress**) nasıl yakalandığını ve olay bilgisinin uygulama içinde nasıl işlendiğini gösteren eğitsel bir uygulama. Basılan tuşlar zaman bilgisiyle listelenir, istenirse yerel bir `.txt` dosyasına kaydedilir.

> ⚠️ **Kapsam ve Güvenlik Sınırı:** Bu bir sistem keylogger'ı **değildir**. Olaylar yalnızca uygulamanın **kendi penceresi odaktayken** formun `KeyDown/KeyUp/KeyPress` olaylarından (`KeyPreview = true`) gelir. Global keyboard hook, gizli/arka plan çalışma, başlangıçta otomatik çalışma, parola yakalama, başka uygulamalardan veri toplama veya ağ üzerinden gönderim **yoktur**. Kayıtlar yalnızca kullanıcı "Kaydet" dediğinde, onun seçtiği dosyaya yazılır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows` |
| Windows Forms | ListBox, GroupBox, DateTimePicker, SaveFileDialog, StatusStrip |
| `System.IO` | `StreamWriter` ile UTF-8 dosya yazma |
| LINQ | İstatistik (gruplama, sıralama) ve tarih aralığı filtresi |
| NuGet paketi | **Yok** |

## Kurulum ve Çalıştırma

1. Visual Studio 2022 + .NET 8 SDK.
2. `YMH219-KeyEventLogger.sln` dosyasını açıp **F5**.

Komut satırından: `dotnet run --project KeyEventLogger`

## Temel Özellikler

- Pencere aktifken basılan **tuş adı ve zaman bilgisi** (milisaniye) `ListBox`'ta gösterilir; Shift/Ctrl/Alt değiştiricileri de yazılır.
- **Başlat / Durdur** butonları ile kayıt kontrolü.
- **Temizle** butonu (onay sorar).
- **Kaydet (.txt)**: kayıtlar kullanıcının seçtiği dosyaya yazılır (filtre açıksa yalnızca görüntülenenler).
- **Kayıt durumu göstergesi**: kırmızı "● KAYIT AKTİF" / gri "■ KAYIT DURDU" etiketi + pencere başlığında `[KAYITTA]`.
- Hangi olayların kaydedileceği seçilebilir (KeyDown / KeyUp / KeyPress).
- Alt bilgi çubuğunda pencerenin odakta olup olmadığı gösterilir.

### İsteğe bağlı geliştirmeler (yapıldı)

- ✅ **İstatistik:** toplam kayıt, olay türüne göre sayılar ve **en sık basılan 8 tuş**.
- ✅ **Tarih/saat aralığına göre filtreleme** (`DateTimePicker` ile başlangıç–bitiş). Aralık saniye hassasiyetindedir ve iki uç dahildir: bitiş `16:19:24` ise `16:19:24.999`'daki kayıt da listelenir.

## Sınıf Yapısı

```
KeyEventRecord        → tek bir olay: Time, Kind (enum KeyEventKind), KeyName, Modifiers; ToLogLine()
                         FromKeyEvent() / FromKeyPress() fabrika metotları
KeyEventLog           → kayıt listesi + kayıt durumu (IsRecording), Start/Stop/Add/Clear
                         Filter(from, to), TopKeys(n), CountOf(kind)
                         olaylar: RecordAdded, RecordingStateChanged, Cleared
KeyStat               → istatistik satırı (tuş, sayı)
LogFileWriter         → kayıtları StreamWriter ile .txt dosyasına yazar
LogFormat             → dosyadaki zaman biçimi ve önerilen dosya adı (her zaman InvariantCulture)
SecondRange           → filtre aralığı: uçları saniyeye yuvarlar, bitiş saniyesini tamamen dahil eder
MainForm              → arayüz; form olaylarını KeyEventLog'a iletir, log olaylarına göre ekranı günceller
```

Form, kayıt mantığını bilmez: yalnızca `KeyEventLog`'un metotlarını çağırır ve olaylarını dinler. Kayıt kapalıyken `Add()` çağrılsa bile hiçbir şey eklenmez (kural sınıfın içinde).

### Örnek dosya çıktısı

```
# YMH219 Key Event Logger - kayıt dosyası
# Oluşturulma: 2026-11-26 16:19:30
# Biçim: Zaman | Olay | Tuş | [Değiştiriciler]

2026-11-26 16:19:24.310  KeyDown   M  [Shift]
2026-11-26 16:19:24.346  KeyDown   E
2026-11-26 16:19:24.713  KeyDown   Space
...
# Toplam kayıt: 20
```

Dosyadaki zaman damgaları sistem dilinden bağımsızdır: Fince/Danca Windows'ta `16.19.24` ya da Tayca/Arapça/Farsça Windows'ta `2569`/`1448`/`1405` yılı yerine her zaman yukarıdaki biçim yazılır.

## Testler

`KeyEventLogger.Tests` NuGet paketi kullanmayan küçük bir konsol projesidir. `Logging` klasöründeki dosyaları bağlantı olarak derler; Windows Forms'tan kullanılan birkaç türün (`Keys`, `KeyEventArgs`…) küçük bir taklidi `WinFormsStubs.cs` içindedir. Bu yüzden Windows olmadan da çalışır.

```
dotnet run --project KeyEventLogger.Tests
```

Tüm testler geçerse çıkış kodu `0`'dır (`32 passed, 0 failed`).

## Ekran Görüntüleri

| Kayıt aktif | İstatistik ve filtre |
|---|---|
| ![Kayıt](screenshots/ekran1.png) | ![İstatistik](screenshots/ekran2.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca bu pencere odaktayken çalışır (bilinçli tasarım kararı).
- `Tab` ve ok tuşları gibi bazı "dialog key"ler, odaktaki kontrol tarafından tüketildiğinde `KeyDown`'a ulaşmayabilir.
- Kayıtlar bellekte tutulur; uygulama kapanınca kaydedilmemiş veriler kaybolur.

## Öğrenci

- **Ad Soyad:** Zübeyir Aslan
- **Öğrenci No:** 240541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
