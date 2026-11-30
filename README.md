# YMH219-ChatApp

TCP üzerinden çalışan, Windows Forms ile geliştirilmiş basit bir istemci-sunucu sohbet uygulaması. Aynı bilgisayarda ya da aynı yerel ağda, birden fazla istemci sunucuya bağlanıp birbirleriyle mesajlaşabilir. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevi olarak hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- `System.Net.Sockets` (`TcpListener`, `TcpClient`)
- `StreamReader` / `StreamWriter` ve `async/await`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/KULLANICIADI/YMH219-ChatApp.git`
2. Visual Studio 2026 ile `ChatApp.slnx` dosyasını açın.
3. Önce **ChatServer** projesini başlangıç projesi yapıp çalıştırın ve **Sunucuyu Başlat** düğmesine basın.
4. **ChatClient** projesine sağ tıklayıp **Hata Ayıkla → Yeni Örnek Başlat** ile bir ya da daha fazla istemci açın.
5. İstemcide sunucu IP (`127.0.0.1`), port (`5000`) ve kullanıcı adını girip **Bağlan**'a basın.
6. Mesajı yazıp **Gönder**'e basın ya da Enter tuşunu kullanın.

## Temel Özellikler

- Sunucu belirlenen portu dinler ve gelen bağlantıları kabul eder.
- İstemci kullanıcı adı ile bağlanır.
- Gönderilen ve alınan mesajlar zaman bilgisiyle gösterilir.
- Bağlan, Mesaj Gönder ve Bağlantıyı Kes işlevleri bulunur.
- Bir istemciden gelen mesaj bağlı tüm istemcilere dağıtılır.
- Sunucu tarafında bağlı istemcilerin kullanıcı adı, adresi ve bağlanma saati listelenir.
- Bağlantı hataları (sunucu kapalı, bağlantı kopması vb.) uygulama kapanmadan kullanıcıya bildirilir.
- Nesne tabanlı yapı: bağlanan her istemci `BagliIstemci` sınıfı ile temsil edilir.

## Ekran Görüntüleri

### Sunucu
![Sunucu ekranı](ekran-goruntuleri/sunucu.png)

### İstemciler
![İstemci ekranları](ekran-goruntuleri/istemciler.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar tüm bağlı kullanıcılara gider, özel mesaj yoktur.
- Mesaj geçmişi dosyaya kaydedilmez.
- Aynı kullanıcı adıyla birden fazla bağlantı engellenmemiştir.
- Sunucu portu ve IP adresi arayüzden girilir, ayar dosyası kullanılmaz.

## Öğrenci Bilgileri

- Ad Soyad: Ülkü Tuanna Kara 
- Öğrenci No: 250541077
