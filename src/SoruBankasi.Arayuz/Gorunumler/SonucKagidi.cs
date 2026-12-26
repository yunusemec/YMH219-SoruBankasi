using SoruBankasi.Arayuz.Yardimcilar;
using SoruBankasi.Is.Varliklar;

namespace SoruBankasi.Arayuz.Gorunumler;

public enum CevapDurumu { Dogru, Yarim, Yanlis }

/// <summary>Okunmuş kağıttaki bir soru: öğrencinin cevabı, doğrusu ve aldığı puan.</summary>
public class SonucSorusu
{
    public SonucSorusu(int no, VerilenCevap cevap)
    {
        No = no;
        Metin = cevap.Soru?.Metin ?? "";
        Durum = cevap.AlinanPuan == 0 ? CevapDurumu.Yanlis
            : cevap.AlinanPuan < cevap.TamPuan ? CevapDurumu.Yarim : CevapDurumu.Dogru;
        Cevap = $"Cevabı: {cevap.CevapMetni}";
        DogrusuVarMi = Durum != CevapDurumu.Dogru;
        Dogrusu = $"Doğrusu: {cevap.DogruCevap}";
        Puan = $"{cevap.AlinanPuan:0.#} / {cevap.TamPuan}";
        RenkliMi = no % 2 == 1;
    }

    public int No { get; }
    public string Metin { get; }
    public CevapDurumu Durum { get; }
    public string Cevap { get; }
    public bool DogrusuVarMi { get; }
    public string Dogrusu { get; }
    public string Puan { get; }
    public bool RenkliMi { get; }
}

/// <summary>Bir öğrencinin okunmuş sınav kağıdı (sonuc-kagidi.html).</summary>
public class SonucKagidi
{
    public SonucKagidi(SinavSonucu sonuc)
    {
        Ogrenci = sonuc.OgrenciAdi;
        Sinav = sonuc.Sinav?.Baslik ?? "";
        Tarih = $"{sonuc.Tarih:d MMMM yyyy, HH:mm}";
        Not = $"{sonuc.Not:0.#}";
        NotSinifi = $"not-{Tema.NotRengi(sonuc.Not).Sinif}";
        Sorular = sonuc.Cevaplar.Select((cevap, i) => new SonucSorusu(i + 1, cevap)).ToList();
        DogruSayisi = $"{Say(CevapDurumu.Dogru)} doğru";
        YarimSayisi = $"{Say(CevapDurumu.Yarim)} yarım";
        YanlisSayisi = $"{Say(CevapDurumu.Yanlis)} yanlış ya da boş";
    }

    public string Ogrenci { get; }
    public string Sinav { get; }
    public string Tarih { get; }
    public string Not { get; }
    public string NotSinifi { get; }
    public string DogruSayisi { get; }
    public string YarimSayisi { get; }
    public string YanlisSayisi { get; }
    public List<SonucSorusu> Sorular { get; }

    private int Say(CevapDurumu durum) => Sorular.Count(soru => soru.Durum == durum);
}
