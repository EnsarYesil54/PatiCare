# Son sürüm kontrol listesi

Bu liste yapılacak testleri belirtir; başarılı çalıştırıldığı iddiası değildir.

1. .NET 10 SDK ile README'deki build ve Tests komutlarını çalıştırın.
2. Temiz klasörde `dotnet run` ile açın. Admin: b241210101@sakarya.edu.tr / sau. Kendi öğrenci bilgilerinizi README, SABIS.txt ve appsettings.json içinde kontrol edin.
3. Admin ile yeni veteriner ve parola oluşturun; hizmet atayın, müsaitlik ekleyin. Örnek Deniz Kaya hesabının giriş parolası yoktur.
4. Hizmet seçmeden hekim oluşturmayı ve bitişi başlangıçtan önce olan müsaitliği kaydetmeyi deneyin: tarayıcı engellemeli. JavaScript kapalıyken sunucu da reddetmeli.
5. İki ayrı üye oluşturun. İlk üyede iki hayvan ekleyin. Irk boşken, gelecek doğum tarihiyle veya geçersiz kiloyla kaydı deneyin; reddedilmeli.
6. Aşı tarihinden önce/eşit sonraki doz veya gelecekte yapılmış aşı girmeyi deneyin; reddedilmeli. Geçerli kayıt ekleyip düzenleyin ve silin.
7. İlk üyeye randevu alın. Aynı hekime süreyle çakışan ikinci talep reddedilmeli. Bekleyen talebi düzenleyip silmeyi de deneyin.
8. Bekleyen talep varken Admin hekim saatini daraltsın veya hizmet atamasını kaldırsın. Onay reddedilmeli ve talep Bekliyor kalmalı. Ayarları geri getirince onaylanabilmeli.
9. Hizmetin süre/ücretini değiştirin: onay sırasında eski randevunun kayıtlı süre/ücreti korunmalı.
10. İkinci üye ile ilk üyeye ait hayvan, randevu ve aşı adreslerini açın: erişim reddedilmeli. İlgisiz veteriner randevuyu onaylayamamalı.
11. Başlamış onaylı muayeneyi notla tamamlayın; not üyenin ekranında, ücret ciro raporunda görünmeli.
12. Asistan ekranında üç aracı çağırın. randevu_olustur sonucunda Bekliyor kaydı oluşmalı; başka üyeye ait hayvanla çağrı başarısız olmalı.
13. MCP Inspector veya VS Code'u README'deki Bearer token ile bağlayın; tools/list ve üç araç çağrısını deneyin. Tokensız çağrı reddedilmeli. Gerçek başarılı çağrı ekran görüntülerini docs/ekranlar içine kaydedip README'ye bağlayın; mevcut görseller önceki sürümdendir.
14. GitHub deposunun görünürlüğünü, README'nin kökte olmasını ve gerçek commit tarihlerini kontrol edin. SABİS'e sadece kişiselleştirilmiş üç satırlık SABIS.txt yükleyin.
