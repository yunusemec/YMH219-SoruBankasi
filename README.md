# Soru Bankası

Dersin sorularını konu konu saklayan, bu sorulardan sınav hazırlayan ve sınavı ekranda çözdürüp puanlayan Windows masaüstü uygulaması. Fırat Üniversitesi Yazılım Mühendisliği, YMH219 Nesne Tabanlı Programlama dersinin dönem projesidir.

| | |
|---|---|
| ![Ana sayfa ve soru haritası](docs/gorseller/01-ana-sayfa.png) | ![Sorular sayfası](docs/gorseller/02-sorular.png) |
| ![Sınavlar sayfası](docs/gorseller/09-sinavlar.png) | ![Sonuçlar ve konu başarı grafiği](docs/gorseller/14-sonuclar.png) |
| ![Yeni soru ve konu önerisi](docs/gorseller/04-yeni-soru.png) | ![Sınav çözme](docs/gorseller/11-sinav-cozme.png) |

## Neler yapar?

- **Ana sayfa:** Soru haritasında her yuvarlak bir sorudur; hangi konuda kolay, orta ya da zor soru eksik, bir bakışta görülür. Hazır sınavlar ve son sonuçlar da buradadır.
- **Soru bankası:** Çoktan seçmeli, doğru/yanlış ve boşluk doldurma soruları ders ve konuya göre eklenir, aranır, düzenlenir, silinir. İlk açılışta 11 konuda 134 örnek NTP sorusu hazır gelir.
- **Konu önerisi (yapay zeka):** Yeni sorunun metnine bakıp en olası üç konuyu önerir. Model bilgisayarda çalışır, internet ya da API anahtarı istemez.
- **Sınav hazırlama:** Sorular elle işaretlenir ya da konu, zorluk ve adet verilerek rastgele seçilir. Çözülmemiş sınav sonradan düzenlenebilir.
- **Sınav çözme:** Geri sayım, optik forma benzeyen cevap kağıdı ve otomatik puanlama vardır; sınav klavyeyle de çözülebilir. Boşluk doldurmada tek harflik yazım hatasına yarım puan verilir.
- **Sonuçlar:** Öğrencinin her cevabı doğru cevapla yan yana görünür; grafik en çok zorlanılan konuyu en üstte gösterir.
- **PDF:** Dağıtılacak sınav kağıdı ve ayrı cevap anahtarı üretir.

## Kullanılan teknolojiler

| İş | Araç |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz, grafik ve PDF raporu | DevExpress WinForms 26.2 |
| Veritabanı | SQLite, Entity Framework Core 10 |
| Yapay zeka | ML.NET 5 |
| Test | xUnit |
| Kurulum dosyası | Inno Setup 6 |

## Çalıştırma

Gerekenler: Windows 10 veya 11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), isteğe bağlı Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü).

```powershell
git clone https://github.com/yunusemec/YMH219-SoruBankasi.git
cd YMH219-SoruBankasi
dotnet run --project src/SoruBankasi.Arayuz
```

Visual Studio 2026'da `SoruBankasi.slnx` açılır ve F5'e basılır; başlangıç projesi `SoruBankasi.Arayuz` olarak ayarlıdır.

DevExpress paketleri nuget.org'dan kendiliğinden iner. Lisans anahtarı yoksa deneme sürümü olarak çalışır: açılışta deneme penceresi, PDF'lerin üstünde deneme yazısı görünür. Lisans anahtarı repoya konmaz.

Veritabanı ilk açılışta `%LocalAppData%\SoruBankasi\sorubankasi.db` dosyasında oluşur. Örnek verilere dönmek için uygulama kapalıyken bu dosya silinir.

## Katmanlar

![Katmanlar](docs/diyagramlar/09-katmanlar.png)

| Proje | Görevi |
|---|---|
| `src/SoruBankasi.Is` | Varlık sınıfları, iş kuralları, servisler, konu tahmincisi. Veritabanını ve arayüzü bilmez. |
| `src/SoruBankasi.Veri` | EF Core bağlamı, depolar, örnek veriler. |
| `src/SoruBankasi.Arayuz` | DevExpress formları, sayfalar, kart şablonları ve PDF raporları. |
| `test/SoruBankasi.Testler` | 65 birim ve veritabanı testi. |

Nesne tabanlı yapının merkezi `Soru` sınıfıdır. Bu özet (abstract) sınıftan `CoktanSecmeliSoru`, `DogruYanlisSoru` ve `BoslukDoldurmaSoru` türer; sınav puanlanırken her soru kendi `Puanla` metodunu çalıştırır.

![Varlık sınıfları](docs/diyagramlar/02-sinif-varliklar.png)

Öteki UML diyagramları, ER diyagramı ve iş planı [docs/diyagramlar](docs/diyagramlar) klasöründedir.

## Testler

```powershell
dotnet test
```

Testler puanlama kurallarını, servisleri, veritabanı ilişkilerini ve konu tahminini denetler. Veritabanı testleri geçici bir SQLite dosyasında çalışır, uygulamanın verisine dokunmaz.

## Yapay zeka: konu önerisi nasıl çalışır?

1. Bankadaki soruların metni kelimelere ayrılır. Türkçe ekler tahmini zorlaştırdığı için her kelimenin ilk beş harfi alınır ("metodun", "metodu", "metodudur" → "metod").
2. Kelimeler TF-IDF ile sayıya çevrilir: az soruda geçen ayırt edici kelimelerin ağırlığı büyük olur.
3. ML.NET'in çok sınıflı sınıflandırıcısı (SDCA, maksimum entropi) hangi kelimelerin hangi konuya ait olduğunu öğrenir ve her konu için bir olasılık verir.

Beş parçalı çapraz doğrulamada, modelin hiç görmediği sorularda ilk tahmin %58, ilk üç öneri %88 doğru çıktı. On bir konuda rastgele seçim yaklaşık %9 tutturur. Bu yüzden uygulama tek cevap dayatmaz, üç öneri gösterir ve son kararı kullanıcıya bırakır.

## Kurulum dosyası

```powershell
powershell -ExecutionPolicy Bypass -File kurulum\setup-hazirla.ps1
```

[Inno Setup 6](https://jrsoftware.org/isdl.php) gerekir. Sonuç `kurulum\cikti\SoruBankasiKurulum.exe` dosyasıdır; .NET içinde geldiği için kurulan bilgisayarda ayrıca .NET istemez. DevExpress'in deneme lisansı kendi dosyalarının dağıtılmasına izin vermediği için hazır setup dosyası repoda bulunmaz.

## Geliştirme

Yunus Emeç. Kod, testler ve belgeler Claude Code yardımıyla yazıldı; ayrıntısı proje raporunda.
