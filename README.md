# BSM352 Görsel Programlama Ödev 2

Bu proje, .NET MAUI ile Android ve Windows için hazırlanmış dört sayfalı bir eğitim uygulamasıdır. Shell menüsü üzerinden ana sayfa, kredi hesaplama, vücut kitle indeksi ve RGB renk seçici sayfaları açılır.

## Kullanılan teknolojiler

- C# ve .NET 10
- .NET MAUI
- XAML kullanıcı arayüzleri
- Shell ile sayfalar arası gezinme

## Sayfalar

- **Ana Sayfa:** Öğrenci bilgilerini ve profil görselini gösterir.
- **Kredi Hesaplama:** Kredi türü, tutar, yıllık faiz ve vadeye göre aylık taksit, toplam ödeme ve toplam faizi hesaplar. Vergi oranları ödevde verilen örnek oranlardır.
- **Vücut Kitle İndeksi:** Kilo ve boy kaydırıcıları değiştikçe matematiksel sonucu anında hesaplar.
- **Renk Seçici:** Kırmızı, yeşil ve mavi kanallarını ayarlayıp arka plan önizlemesini günceller; HEX kodunu kopyalayabilir veya rastgele renk oluşturabilirsiniz.

## Gereksinimler

- Visual Studio'da .NET MAUI geliştirme desteği
- .NET 10 SDK
- Windows çalıştırması için Windows hedefi
- Android çalıştırması için Android SDK ve bir emülatör veya bağlı cihaz

## Kurulum

1. Visual Studio Installer'da **.NET MAUI ile çok platformlu uygulama geliştirme** iş yükünün kurulu olduğunu doğrulayın.
2. Android üzerinde çalıştıracaksanız Visual Studio içinden Android SDK bileşenlerini ve bir emülatörü kurun.
3. `Odev2.slnx` çözümünü açıp NuGet paket geri yüklemesini tamamlayın.

## Visual Studio ile çalıştırma

1. Hedef olarak Windows makineyi veya kurulu bir Android emülatörünü seçin.
2. Çalıştır düğmesine basın. İlk sayfa Ana Sayfa'dır; diğer sayfalara sol üstteki menüden geçilir.

## Komut satırından derleme

Proje klasöründe aşağıdaki komutlardan hedef platforma uygun olanını çalıştırın:

```powershell
dotnet build .\Odev2.csproj -f net10.0-windows10.0.19041.0
dotnet build .\Odev2.csproj -f net10.0-android
```

Android uygulamasını komut satırından başlatmak için Android emülatörü veya cihazı bağlı olmalıdır. Visual Studio'dan hedefi seçip çalıştırmak başlangıç için daha kolaydır.

## Öğrenci bilgileri ve profil görseli

Ana sayfada gösterilen öğrenci bilgileri ve profil görseli `MainPage.xaml` üzerinden düzenlenir. Profil görseli `Resources/Images/profil.png` dosyasından yüklenir. Depoyu paylaşmadan önce kişisel bilgilerin yayımlanmasını gözden geçirin.
