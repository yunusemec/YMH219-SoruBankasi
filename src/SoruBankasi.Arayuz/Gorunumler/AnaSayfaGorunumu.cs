using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

/// <summary>Haritanın bir satırı: konu ve o konudaki soruların zorluğa göre üç grubu.</summary>
public class HaritaSatiri
{
    public HaritaSatiri(string konu, List<Soru> sorular, bool renkliMi)
    {
        Konu = konu;
        Kolaylar = sorular.Where(soru => soru.Zorluk == Zorluk.Kolay).ToList();
        Ortalar = sorular.Where(soru => soru.Zorluk == Zorluk.Orta).ToList();
        Zorlar = sorular.Where(soru => soru.Zorluk == Zorluk.Zor).ToList();
        SoruSayisi = sorular.Count;
        RenkliMi = renkliMi;
    }

    public string Konu { get; }
    public List<Soru> Kolaylar { get; }
    public List<Soru> Ortalar { get; }
    public List<Soru> Zorlar { get; }
    public int SoruSayisi { get; }

    /// <summary>Satırlar kolay ayrılsın diye bir satır beyaz, bir satır açık mavi olur.</summary>
    public bool RenkliMi { get; }
}

/// <summary>Son sonuçlar listesinin satırı. NotRengi, etiketin stil dosyasındaki adıdır.</summary>
public record SonucSatiri(int Id, string Ogrenci, string Sinav, string Not, string NotRengi);

/// <summary>ana-sayfa.html şablonunda gösterilen veriler.</summary>
public class AnaSayfaGorunumu
{
    private const int EnCokSatir = 4; // sağdaki kartlarda listelenen kayıt sayısı

    public AnaSayfaGorunumu(List<Soru> sorular, List<Konu> konular, List<Sinav> sinavlar, List<SinavSonucu> sonuclar, bool darMi)
    {
        DarMi = darMi;
        Ozet = $"{sorular.Count} soru, {konular.Count} konu, {sinavlar.Count} sınav";
        KolaySayisi = sorular.Count(soru => soru.Zorluk == Zorluk.Kolay);
        OrtaSayisi = sorular.Count(soru => soru.Zorluk == Zorluk.Orta);
        ZorSayisi = sorular.Count(soru => soru.Zorluk == Zorluk.Zor);
        Harita = konular
            .Select((konu, i) => new HaritaSatiri(konu.Ad, sorular.Where(s => s.KonuId == konu.Id).ToList(), i % 2 == 0))
            .ToList();
        Sinavlar = sinavlar.Take(EnCokSatir).ToList();
        Sonuclar = sonuclar.Take(EnCokSatir)
            .Select(sonuc => new SonucSatiri(sonuc.Id, sonuc.OgrenciAdi, sonuc.Sinav!.Baslik, $"{sonuc.Not:0.#}",
                Tema.NotRengi(sonuc.Not).Sinif))
            .ToList();
    }

    /// <summary>Dar ekranda sağdaki kartlar haritanın altına geçer.</summary>
    public bool DarMi { get; set; }

    public string Ozet { get; }
    public int KolaySayisi { get; }
    public int OrtaSayisi { get; }
    public int ZorSayisi { get; }
    public List<HaritaSatiri> Harita { get; }
    public List<Sinav> Sinavlar { get; }
    public List<SonucSatiri> Sonuclar { get; }
    public bool SinavYokMu => Sinavlar.Count == 0;
    public bool SonucYokMu => Sonuclar.Count == 0;
}
