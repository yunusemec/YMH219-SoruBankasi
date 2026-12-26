namespace SoruBankasi.Is.Istisnalar;

/// <summary>
/// Uygulamanın kendi hatalarının ortak atası. Formlar yalnızca bu türü yakalayıp
/// mesajını kullanıcıya gösterir; beklenmeyen hatalar bundan ayrı ele alınır.
/// </summary>
public abstract class SoruBankasiIstisnasi : Exception
{
    protected SoruBankasiIstisnasi(string mesaj) : base(mesaj) { }
}

/// <summary>Girilen değer kurala uymuyor (boş metin, aralık dışı puan...).</summary>
public class DogrulamaIstisnasi : SoruBankasiIstisnasi
{
    public DogrulamaIstisnasi(string mesaj) : base(mesaj) { }
}

/// <summary>İşlem, kayıtlar arasındaki ilişki yüzünden yapılamaz.</summary>
public class IsKuraliIstisnasi : SoruBankasiIstisnasi
{
    public IsKuraliIstisnasi(string mesaj) : base(mesaj) { }
}
