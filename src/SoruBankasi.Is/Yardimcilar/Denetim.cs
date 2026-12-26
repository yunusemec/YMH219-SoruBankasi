using SoruBankasi.Is.Istisnalar;

namespace SoruBankasi.Is.Yardimcilar;

/// <summary>Property'lerin set bloklarında kullanılan ortak doğrulamalar.</summary>
public static class Denetim
{
    public static string BosOlamaz(string? deger, string alanAdi)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new DogrulamaIstisnasi($"{alanAdi} boş bırakılamaz.");
        return deger.Trim();
    }

    public static int AralikIcinde(int deger, int enAz, int enCok, string alanAdi)
    {
        if (deger < enAz || deger > enCok)
            throw new DogrulamaIstisnasi($"{alanAdi} {enAz} ile {enCok} arasında olmalıdır.");
        return deger;
    }
}
