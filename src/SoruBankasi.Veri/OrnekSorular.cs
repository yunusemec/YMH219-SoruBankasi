using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Veri;

/// <summary>
/// Dersin haftalarına göre gruplanmış örnek sorular. Yapay zeka da konu tahminini
/// ilk olarak bu sorulardan öğrenir.
/// </summary>
internal class OrnekSorular
{
    private readonly Ders _ders = new("Nesne Tabanlı Programlama");
    private readonly List<Soru> _sorular = new();

    public List<Soru> Olustur()
    {
        TemelKavramlar(_ders.KonuEkle("C# ve .NET temelleri"));
        VeriTurleri(_ders.KonuEkle("Veri türleri ve değişkenler"));
        Donguler(_ders.KonuEkle("Operatörler, koşullar ve döngüler"));
        DizilerVeMetotlar(_ders.KonuEkle("Diziler ve metotlar"));
        Siniflar(_ders.KonuEkle("Sınıflar ve kapsülleme"));
        OperatorVeYapilar(_ders.KonuEkle("Operatör aşırı yükleme, struct ve enum"));
        StringIslemleri(_ders.KonuEkle("String işlemleri"));
        Kalitim(_ders.KonuEkle("Kalıtım ve çok biçimlilik"));
        Arayuzler(_ders.KonuEkle("Özet sınıflar ve arayüzler"));
        Istisnalar(_ders.KonuEkle("İstisna yönetimi"));
        TemsilciVeSablon(_ders.KonuEkle("Temsilci, olay ve şablon tipler"));
        return _sorular;
    }

    private static int PuanBul(Zorluk zorluk) => zorluk switch
    {
        Zorluk.Kolay => 5,
        Zorluk.Orta => 10,
        _ => 15
    };

    /// <param name="dogru">Doğru seçeneğin harfi.</param>
    private void Test(Konu konu, Zorluk zorluk, string metin, char dogru, params string[] secenekler)
    {
        var soru = new CoktanSecmeliSoru(metin, konu, zorluk, PuanBul(zorluk));
        for (int i = 0; i < secenekler.Length; i++)
            soru.SecenekEkle(secenekler[i], dogruMu: 'A' + i == dogru);
        _sorular.Add(soru);
    }

    private void Ifade(Konu konu, Zorluk zorluk, string metin, bool dogruMu)
        => _sorular.Add(new DogruYanlisSoru(metin, konu, dogruMu, zorluk, PuanBul(zorluk)));

    private void Bosluk(Konu konu, Zorluk zorluk, string metin, string cevap)
        => _sorular.Add(new BoslukDoldurmaSoru(metin, konu, cevap, zorluk, PuanBul(zorluk)));

    private void TemelKavramlar(Konu k)
    {
        Test(k, Zorluk.Kolay, "C# kaynak kodu derlendiğinde önce hangi ara dile çevrilir?", 'B',
            "Makine dili", "IL (MSIL)", "Assembly dili", "Java bytecode");
        Test(k, Zorluk.Orta, "IL kodunu çalışma anında işlemcinin anlayacağı makine koduna çeviren bileşen hangisidir?", 'A',
            "JIT derleyici", "Visual Studio", "NuGet", "CTS");
        Test(k, Zorluk.Orta, "Bellek yönetimi ve güvenlik gibi hizmetleri vererek .NET programlarını çalıştıran ortam hangisidir?", 'C',
            "CLS", "IDE", "CLR", "DLL");
        Test(k, Zorluk.Orta, "Farklı .NET dillerinin ortak veri tipleri kullanabilmesini sağlayan sistem hangisidir?", 'D',
            "GC", "JIT", "IDE", "CTS");
        Test(k, Zorluk.Zor, "DLL ile EXE dosyası arasındaki temel fark nedir?", 'C',
            "DLL yalnızca resim içerir", "DLL derlenmemiş kaynak koddur",
            "EXE'nin giriş noktası vardır, DLL tek başına çalıştırılamaz", "EXE içinde sınıf bulunamaz");
        Test(k, Zorluk.Orta, ".NET projesinin derlenmesiyle oluşan, sürüm bilgisi de taşıyan dağıtım birimine ne denir?", 'D',
            "Namespace", "Solution", "Pointer", "Assembly");
        Ifade(k, Zorluk.Kolay, "Bir C# konsol uygulaması çalışmaya Main metodundan başlar.", true);
        Ifade(k, Zorluk.Orta, "Çöp toplayıcı (garbage collector), kullanılmayan nesnelerin belleğini kendiliğinden geri alır.", true);
        Ifade(k, Zorluk.Kolay, "C# derleyicisi büyük küçük harf ayrımı yapmaz; Sayi ile sayi aynı isimdir.", false);
        Ifade(k, Zorluk.Zor, "C# ile yazılan bir program, VB.NET ile yazılmış bir kütüphanedeki sınıfı kullanabilir.", true);
        Bosluk(k, Zorluk.Kolay, "Konsola bir satır yazıp alt satıra geçen metot Console.___ metodudur.", "WriteLine");
        Bosluk(k, Zorluk.Orta, "Bir isim alanındaki sınıfları kısa adıyla kullanmak için dosyanın başına ___ anahtar sözcüğü yazılır.", "using");
    }

    private void VeriTurleri(Konu k)
    {
        Test(k, Zorluk.Kolay, "Aşağıdakilerden hangisi değer tipidir (value type)?", 'D',
            "string", "object", "int[]", "double");
        Test(k, Zorluk.Orta, "Değer tipindeki bir verinin object türüne dönüştürülmesine ne denir?", 'A',
            "Boxing", "Unboxing", "Overriding", "Parsing");
        Test(k, Zorluk.Orta, "int a = 5; int b = a; b = 9; satırlarından sonra a değişkeninin değeri kaçtır?", 'B',
            "9", "5", "0", "14");
        Test(k, Zorluk.Zor, "checked bloğundaki bir toplama, çalışma anında int türünün sınırını aşarsa ne olur?", 'C',
            "Sonuç sıfır olur", "Değer sessizce eksiye döner", "OverflowException oluşur", "Sonuç long türüne çevrilir");
        Test(k, Zorluk.Orta, "var ile tanımlanan bir değişkenin türü ne zaman belirlenir?", 'A',
            "Derleme anında", "Çalışma anında", "Değişken ilk okunduğunda", "Program kapanırken");
        Test(k, Zorluk.Kolay, "Yalnızca true veya false değerini tutan veri türü hangisidir?", 'C',
            "char", "byte", "bool", "short");
        Test(k, Zorluk.Orta, "(int)7.9 tür dönüşümünün sonucu kaçtır?", 'B',
            "8", "7", "7.9", "Derleme hatası");
        Ifade(k, Zorluk.Kolay, "const ile tanımlanan bir sabitin değeri program çalışırken değiştirilebilir.", false);
        Ifade(k, Zorluk.Orta, "string bir referans tipidir.", true);
        Ifade(k, Zorluk.Zor, "dynamic türündeki bir değişkenin üyeleri derleme anında denetlenir.", false);
        Bosluk(k, Zorluk.Kolay, "Para hesaplarında yuvarlama hatasını önlemek için tercih edilen 128 bitlik ondalıklı tür ___ türüdür.", "decimal");
        Bosluk(k, Zorluk.Orta, "object içindeki değerin yeniden değer tipine dönüştürülmesine ___ denir.", "unboxing");
    }

    private void Donguler(Konu k)
    {
        Test(k, Zorluk.Kolay, "17 % 5 işleminin sonucu kaçtır?", 'C', "3", "3.4", "2", "5");
        Test(k, Zorluk.Orta, "int x = 5; int y = x++; satırlarından sonra x ve y kaç olur?", 'A',
            "x = 6, y = 5", "x = 6, y = 6", "x = 5, y = 5", "x = 5, y = 6");
        Test(k, Zorluk.Orta, "Koşulu baştan yanlış olsa bile gövdesi en az bir kez çalışan döngü hangisidir?", 'D',
            "for", "while", "foreach", "do-while");
        Test(k, Zorluk.Kolay, "Bir döngüyü tamamen sonlandıran deyim hangisidir?", 'B',
            "continue", "break", "skip", "default");
        Test(k, Zorluk.Zor, "for (int i = 1; i < 20; i *= 3) döngüsünün gövdesi kaç kez çalışır?", 'A',
            "3", "4", "6", "19");
        Test(k, Zorluk.Zor, "6 & 3 bit işleminin sonucu kaçtır?", 'D', "7", "5", "9", "2");
        Test(k, Zorluk.Orta, "new Random().Next(1, 7) çağrısı hangi aralıkta sayı üretir?", 'B',
            "1 ile 7 arası, 7 dahil", "1 ile 6 arası, 6 dahil", "0 ile 6 arası", "2 ile 7 arası");
        Ifade(k, Zorluk.Orta, "a && b koşulunda a yanlışsa b hiç değerlendirilmez.", true);
        Ifade(k, Zorluk.Orta, "foreach döngüsünün gövdesinde döngü değişkenine yeni değer atanabilir.", false);
        Ifade(k, Zorluk.Kolay, "C#'ta 7 / 2 işleminin sonucu 3.5 olur.", false);
        Bosluk(k, Zorluk.Kolay, "Döngünün o anki adımını atlayıp sonraki adıma geçiren deyim ___ deyimidir.", "continue");
        Bosluk(k, Zorluk.Orta, "switch deyiminde hiçbir case eşleşmezse ___ bölümü çalışır.", "default");
    }

    private void DizilerVeMetotlar(Konu k)
    {
        Test(k, Zorluk.Kolay, "int[] dizi = new int[5]; dizisinin son elemanının indeksi kaçtır?", 'C', "5", "6", "4", "1");
        Test(k, Zorluk.Orta, "int[,] matris = new int[3, 4]; için matris.GetLength(1) kaç döndürür?", 'B', "3", "4", "12", "2");
        Test(k, Zorluk.Orta, "Satırları farklı uzunlukta olabilen diziye ne denir?", 'A',
            "Düzensiz (jagged) dizi", "Matris", "Sabit dizi", "Tek boyutlu dizi");
        Test(k, Zorluk.Orta, "Metodun, gönderilen parametreye değer atamasını zorunlu kılan anahtar sözcük hangisidir?", 'D',
            "ref", "params", "in", "out");
        Test(k, Zorluk.Zor, "static int F(int n) => n <= 1 ? 1 : n * F(n - 1); rekürsif metodu için F(5) kaç döndürür?", 'C',
            "15", "24", "120", "5");
        Test(k, Zorluk.Zor, "Array.BinarySearch metodunun doğru sonuç vermesi için dizi nasıl olmalıdır?", 'A',
            "Sıralı", "Çift sayıda elemanlı", "Tekrarsız ve ters sıralı", "Yalnızca pozitif sayılardan oluşan");
        Test(k, Zorluk.Orta, "ArrayList yerine List<int> kullanmanın başlıca faydası nedir?", 'B',
            "Elemanları kendiliğinden sıralaması", "Yalnızca int kabul etmesi ve boxing yapmaması",
            "Sınırsız bellek kullanması", "İndeksle erişimi engellemesi");
        Ifade(k, Zorluk.Kolay, "Aynı sınıfta adı aynı, parametreleri farklı iki metot yazılabilir.", true);
        Ifade(k, Zorluk.Zor, "Yalnızca dönüş tipi farklı olan iki metot, metot aşırı yükleme sayılır ve derlenir.", false);
        Ifade(k, Zorluk.Orta, "ref ile gönderilen değişkene, metot çağrılmadan önce değer verilmiş olmalıdır.", true);
        Bosluk(k, Zorluk.Orta, "Metodun değişken sayıda parametre almasını sağlayan anahtar sözcük ___ sözcüğüdür.", "params");
        Bosluk(k, Zorluk.Kolay, "Bir dizinin eleman sayısını veren özellik ___ özelliğidir.", "Length");
        Bosluk(k, Zorluk.Orta, "Array sınıfının diziyi küçükten büyüğe sıralayan metodu ___ metodudur.", "Sort");
    }

    private void Siniflar(Konu k)
    {
        Test(k, Zorluk.Kolay, "Bir sınıftan nesne oluşturmak için hangi anahtar sözcük kullanılır?", 'A',
            "new", "this", "class", "static");
        Test(k, Zorluk.Orta, "Yapıcı metot (constructor) için hangisi doğrudur?", 'C',
            "Dönüş tipi void yazılır", "Sınıftan farklı bir ad alır",
            "Sınıfla aynı adı taşır ve dönüş tipi yazılmaz", "Bir sınıfta yalnızca bir tane olabilir");
        Test(k, Zorluk.Orta, "Yalnızca tanımlandığı sınıfın içinden erişilebilen alanlar hangi belirleyiciyle yazılır?", 'B',
            "public", "private", "internal", "protected");
        Test(k, Zorluk.Orta, "static bir metot için hangisi yanlıştır?", 'D',
            "Sınıf adıyla çağrılır", "Nesne oluşturmadan kullanılabilir",
            "Başka bir static metodu çağırabilir", "İçinde this kullanılabilir");
        Test(k, Zorluk.Zor, "Ogrenci bir sınıftır. Ogrenci a = new Ogrenci(); Ogrenci b = a; b.Ad = \"Ece\"; satırlarından sonra a.Ad nedir?", 'A',
            "Ece", "null", "Boş metin", "Derleme hatası oluşur");
        Test(k, Zorluk.Kolay, "Sınıf ile nesne ilişkisine en uygun benzetme hangisidir?", 'B',
            "Araba ve yol", "Ev planı ve o plana göre yapılan ev", "Kalem ve defter", "Kapı ve anahtar");
        Test(k, Zorluk.Zor, "Bir nesnenin Dispose metodunu blok bitince kendiliğinden çağıran yapı hangisidir?", 'C',
            "lock", "fixed", "using", "yield");
        Ifade(k, Zorluk.Kolay, "Erişim belirleyicisi yazılmayan sınıf üyeleri private kabul edilir.", true);
        Ifade(k, Zorluk.Orta, "readonly bir alana tanımlandığı yerde veya yapıcı metotta değer verilebilir.", true);
        Ifade(k, Zorluk.Orta, "Parametreli bir yapıcı metot yazılsa da derleyici parametresiz yapıcıyı kendisi ekler.", false);
        Bosluk(k, Zorluk.Kolay, "Metodun üzerinde çalıştığı nesnenin kendisini gösteren anahtar sözcük ___ sözcüğüdür.", "this");
        Bosluk(k, Zorluk.Orta, "Alanları private yapıp erişimi get ve set ile denetlemeye ___ denir.", "kapsülleme");
        Bosluk(k, Zorluk.Zor, "Bir özelliğin (property) set bloğunda, atanan değere ___ anahtar sözcüğüyle ulaşılır.", "value");
    }

    private void OperatorVeYapilar(Konu k)
    {
        Test(k, Zorluk.Orta, "İki nesneyi toplayan operator + metodu hangi belirleyicilerle yazılır?", 'B',
            "private static", "public static", "protected virtual", "public abstract");
        Test(k, Zorluk.Orta, "Bir nesneye dizi gibi köşeli parantezle erişmeyi sağlayan üye hangisidir?", 'A',
            "İndeksleyici (indexer)", "Temsilci (delegate)", "Yıkıcı metot", "Statik yapıcı");
        Test(k, Zorluk.Orta, "struct ile class arasındaki temel fark hangisidir?", 'D',
            "struct metot içeremez", "class alan içeremez",
            "struct yapıcı metot içeremez", "struct değer tipi, class referans tipidir");
        Test(k, Zorluk.Kolay, "enum Gun { Pzt, Sal, Car } tanımında Sal sabitinin sayısal değeri kaçtır?", 'C', "0", "2", "1", "3");
        Test(k, Zorluk.Zor, "== operatörü aşırı yüklenen bir sınıfta hangi operatörün de aşırı yüklenmesi zorunludur?", 'A',
            "!=", "<", "+", "=");
        Test(k, Zorluk.Zor, "enum Renk { Kirmizi = 5, Yesil, Mavi = 10, Siyah } tanımında Siyah kaçtır?", 'D', "3", "7", "8", "11");
        Test(k, Zorluk.Orta, "Bir struct değişkeni başka bir değişkene atandığında ne olur?", 'B',
            "İki değişken aynı nesneyi gösterir", "Bütün alanlar kopyalanır",
            "Derleme hatası oluşur", "İlk değişken null olur");
        Ifade(k, Zorluk.Orta, "Atama operatörü (=) aşırı yüklenebilir.", false);
        Ifade(k, Zorluk.Orta, "Bir struct başka bir struct'tan türetilebilir.", false);
        Ifade(k, Zorluk.Kolay, "enum sabitleri varsayılan olarak int türünde tutulur.", true);
        Bosluk(k, Zorluk.Orta, "İndeksleyici yazılırken metot adı yerine ___ anahtar sözcüğü ve köşeli parantez kullanılır.", "this");
        Bosluk(k, Zorluk.Zor, "Kendi tipimizi başka bir tipe gizli olarak dönüştüren operatör ___ anahtar sözcüğüyle tanımlanır.", "implicit");
    }

    private void StringIslemleri(Konu k)
    {
        Test(k, Zorluk.Kolay, "\"kalem\".Length ifadesi kaç döndürür?", 'B', "4", "5", "6", "0");
        Test(k, Zorluk.Orta, "\"programlama\".Substring(3, 4) ifadesi hangi metni döndürür?", 'A', "gram", "ogra", "gramlam", "rogr");
        Test(k, Zorluk.Orta, "\"bilgisayar\".IndexOf('z') ifadesinin sonucu nedir?", 'C', "0", "null", "-1", "İstisna oluşur");
        Test(k, Zorluk.Orta, "Bir döngüde binlerce metni birleştirirken string yerine hangi sınıf kullanılmalıdır?", 'D',
            "Char", "Object", "Array", "StringBuilder");
        Test(k, Zorluk.Zor, "\"a,b,,c\".Split(',') çağrısı kaç parça metin döndürür?", 'B', "3", "4", "5", "2");
        Test(k, Zorluk.Kolay, "Bir metnin başındaki ve sonundaki boşlukları silen metot hangisidir?", 'C',
            "Replace", "Remove", "Trim", "PadLeft");
        Test(k, Zorluk.Zor, "string s = \"abc\"; s.ToUpper(); Console.Write(s); satırları ekrana hangi metni yazar?", 'A',
            "abc", "ABC", "Abc", "Hiçbir şey");
        Test(k, Zorluk.Orta, "string.Format(\"{0:F2}\", 3.14159) metninde ondalık kısım kaç basamak olur?", 'D', "5", "0", "1", "2");
        Ifade(k, Zorluk.Orta, "s[0] = 'X'; satırıyla string türündeki s metninin ilk harfi değiştirilebilir.", false);
        Ifade(k, Zorluk.Kolay, "İki string == ile karşılaştırıldığında metinlerin içeriğine bakılır.", true);
        Bosluk(k, Zorluk.Kolay, "Metindeki bir parçayı başka bir metinle değiştiren string metodu ___ metodudur.", "Replace");
        Bosluk(k, Zorluk.Orta, "Bir metnin içinde aranan parçanın olup olmadığını true veya false döndüren string metodu ___ metodudur.", "Contains");
    }

    private void Kalitim(Konu k)
    {
        Test(k, Zorluk.Kolay, "C#'ta bir sınıf doğrudan en fazla kaç sınıftan türetilebilir?", 'B', "Sınırsız", "1", "2", "3");
        Test(k, Zorluk.Orta, "Temel sınıftaki bir metodun türemiş sınıfta ezilebilmesi için metot nasıl işaretlenir?", 'C',
            "static", "sealed", "virtual", "readonly");
        Test(k, Zorluk.Orta, "Türemiş sınıfın yapıcısından temel sınıfın yapıcısını çağırmak için hangisi kullanılır?", 'A',
            "base", "this", "super", "parent");
        Test(k, Zorluk.Zor, "SesCikar metodu Hayvan'da virtual, Kedi'de override ise Hayvan h = new Kedi(); h.SesCikar(); hangi sınıfın metodunu çalıştırır?", 'C',
            "Hayvan", "object", "Kedi", "Derlenmez");
        Test(k, Zorluk.Zor, "Kedi, temel sınıfı Hayvan'ın SesCikar metodunu new ile gizlemiştir. Hayvan h = new Kedi(); h.SesCikar(); hangisini çalıştırır?", 'B',
            "Kedi'nin metodunu", "Hayvan'ın metodunu", "İkisini sırayla", "Hiçbirini");
        Test(k, Zorluk.Orta, "B sınıfı A'dan türemiştir. new B() yazıldığında yapıcı metotlar hangi sırayla çalışır?", 'A',
            "Önce A, sonra B", "Önce B, sonra A", "Yalnızca B", "Yalnızca A");
        Test(k, Zorluk.Orta, "Kalıtım için hangisi doğru bir \"bir türüdür\" (is-a) ilişkisidir?", 'D',
            "Araba bir motordur", "Ev bir odadır", "Kitap bir sayfadır", "Kedi bir hayvandır");
        Ifade(k, Zorluk.Kolay, "Türemiş sınıf, temel sınıfın private alanlarına doğrudan erişebilir.", false);
        Ifade(k, Zorluk.Orta, "sealed olarak işaretlenen bir sınıftan yeni sınıf türetilemez.", true);
        Bosluk(k, Zorluk.Orta, "Sanal bir metodu türemiş sınıfta yeniden yazarken kullanılan anahtar sözcük ___ sözcüğüdür.", "override");
        Bosluk(k, Zorluk.Kolay, "Temel sınıf referansının, gösterdiği nesneye göre farklı davranmasına çok ___ denir.", "biçimlilik");
        Bosluk(k, Zorluk.Orta, "Dışarıya kapalı ama türemiş sınıflara açık üyeler ___ erişim belirleyicisiyle yazılır.", "protected");
    }

    private void Arayuzler(Konu k)
    {
        Test(k, Zorluk.Kolay, "Bir sınıf aynı anda kaç arayüz uygulayabilir?", 'D', "Yalnızca 1", "En fazla 2", "En fazla 5", "Sınır yoktur");
        Test(k, Zorluk.Orta, "Arayüzün (interface) asıl amacı hangisidir?", 'B',
            "Nesnenin bellekte kapladığı yeri azaltmak", "Sınıfın sunacağı üyeleri bir sözleşme olarak belirlemek",
            "Programı hızlandırmak", "private alanları dışarıya açmak");
        Test(k, Zorluk.Orta, "Özet (abstract) sınıflar için hangisi doğrudur?", 'C',
            "Gövdesi olan metot içeremez", "Yapıcı metodu olamaz",
            "new ile nesnesi oluşturulamaz", "Başka bir sınıftan türetilemez");
        Test(k, Zorluk.Orta, "Bir sınıf, uyguladığı arayüzdeki gövdesiz bir metodu yazmazsa ne olur?", 'A',
            "Derleme hatası oluşur", "Metot boş kabul edilir", "Çalışma anında istisna oluşur", "Arayüz yok sayılır");
        Test(k, Zorluk.Zor, "Alt sınıflarla ortak kod paylaşmak ve bazı metotları yazmaya zorlamak için en uygun yapı hangisidir?", 'D',
            "enum", "sealed sınıf", "struct", "Özet (abstract) sınıf");
        Test(k, Zorluk.Zor, "Kare ve Cember sınıf, IYazdir arayüzdür. Hangi tanım derlenir?", 'C',
            "class A : Kare, Cember", "class A : IYazdir, Kare", "class A : Kare, IYazdir", "class A extends Kare");
        Ifade(k, Zorluk.Kolay, "Bir arayüzden new ile doğrudan nesne oluşturulabilir.", false);
        Ifade(k, Zorluk.Orta, "Özet (abstract) bir sınıf, gövdesi olan metotlar da içerebilir.", true);
        Ifade(k, Zorluk.Zor, "Özet (abstract) bir metot private olarak tanımlanabilir.", false);
        Bosluk(k, Zorluk.Kolay, "C#'ta arayüz tanımlamak için ___ anahtar sözcüğü kullanılır.", "interface");
        Bosluk(k, Zorluk.Orta, "Gövdesi olmayan ve alt sınıfta yazılması zorunlu metotlar ___ anahtar sözcüğüyle tanımlanır.", "abstract");
        Bosluk(k, Zorluk.Kolay, "Geleneğe göre C#'ta arayüz adları büyük ___ harfiyle başlar.", "I");
    }

    private void Istisnalar(Konu k)
    {
        Test(k, Zorluk.Kolay, "Hata oluşturabilecek kod hangi bloğun içine yazılır?", 'B', "catch", "try", "finally", "throw");
        Test(k, Zorluk.Orta, "Hata oluşsa da oluşmasa da çalışan blok hangisidir?", 'A', "finally", "catch", "try", "default");
        Test(k, Zorluk.Orta, "int.Parse(\"abc\") çağrısı hangi istisnayı fırlatır?", 'C',
            "OverflowException", "NullReferenceException", "FormatException", "IndexOutOfRangeException");
        Test(k, Zorluk.Orta, "Birden fazla catch bloğu yazılırken sıra nasıl olmalıdır?", 'D',
            "Sıra önemli değildir", "Genel istisna önce", "Alfabetik", "Özel istisna önce, genel istisna sonra");
        Test(k, Zorluk.Zor, "Yakalanan istisnayı, oluştuğu yerin bilgisini (stack trace) koruyarak yeniden fırlatan ifade hangisidir?", 'B',
            "throw ex;", "throw;", "return ex;", "break;");
        Test(k, Zorluk.Orta, "3 elemanlı bir dizide dizi[3] okunursa hangi istisna oluşur?", 'A',
            "IndexOutOfRangeException", "ArgumentNullException", "DivideByZeroException", "FormatException");
        Test(k, Zorluk.Zor, "Değeri null olan bir değişkenin metodu çağrılırsa hangi istisna oluşur?", 'C',
            "InvalidCastException", "FormatException", "NullReferenceException", "OverflowException");
        Ifade(k, Zorluk.Kolay, "Kendi istisna sınıfımızı yazmak için Exception sınıfından türetiriz.", true);
        Ifade(k, Zorluk.Orta, "try bloğu, catch veya finally olmadan tek başına yazılabilir.", false);
        Ifade(k, Zorluk.Zor, "double türüyle yapılan 5.0 / 0 işlemi DivideByZeroException fırlatır.", false);
        Bosluk(k, Zorluk.Kolay, "Bir istisnayı kendimiz fırlatmak için ___ anahtar sözcüğü kullanılır.", "throw");
        Bosluk(k, Zorluk.Orta, "catch bloğunda yakalanan hatanın açıklaması istisnanın ___ özelliğinden okunur.", "Message");
    }

    private void TemsilciVeSablon(Konu k)
    {
        Test(k, Zorluk.Orta, "Bir metodu gösterebilen ve metotları parametre gibi göndermeyi sağlayan tip hangisidir?", 'D',
            "enum", "struct", "interface", "delegate");
        Test(k, Zorluk.Orta, "Bir temsilciye ikinci bir metot eklemek için hangi operatör kullanılır?", 'A', "+=", "=>", "&&", "??");
        Test(k, Zorluk.Orta, "Button nesnesinin Click üyesi nedir?", 'B', "Metot", "Olay (event)", "Alan", "İndeksleyici");
        Test(k, Zorluk.Zor, "class Kutu<T> where T : new() kısıtı ne anlama gelir?", 'C',
            "T değer tipi olmalıdır", "T bir arayüz olmalıdır",
            "T parametresiz yapıcıya sahip olmalıdır", "T null olabilir");
        Test(k, Zorluk.Orta, "Şablon tiplerin (generic) en önemli faydası hangisidir?", 'A',
            "Aynı kodu tür güvenliğiyle farklı tiplerde kullanabilmek", "Programı ağa açmak",
            "Kalıtımı engellemek", "Nesneleri diske kaydetmek");
        Test(k, Zorluk.Zor, "Func<int, int, bool> temsilcisinde bool neyi belirtir?", 'D',
            "İlk parametrenin tipini", "Şablon kısıtını", "Olayın adını", "Dönüş tipini");
        Ifade(k, Zorluk.Kolay, "List<string> şablon koleksiyonuna int değer eklenebilir.", false);
        Ifade(k, Zorluk.Orta, "Bir olay (event), tanımlandığı sınıfın dışından doğrudan tetiklenebilir.", false);
        Ifade(k, Zorluk.Orta, "Action temsilcisi, değer döndürmeyen metotları gösterir.", true);
        Bosluk(k, Zorluk.Zor, "Null alabilen int? x = null; için x ?? 5 ifadesinin sonucu ___ olur.", "5");
        Bosluk(k, Zorluk.Kolay, "Anahtar ve değer çiftlerini tutan şablon koleksiyon ___<TKey, TValue> sınıfıdır.", "Dictionary");
        Bosluk(k, Zorluk.Orta, "Şablon tipte T için kısıt yazarken ___ anahtar sözcüğü kullanılır.", "where");
    }
}
