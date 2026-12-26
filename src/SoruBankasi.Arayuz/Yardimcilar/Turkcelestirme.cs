using System.Globalization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>DevExpress'in hazır İngilizce metinlerini Türkçeye çevirir.</summary>
internal static class Turkcelestirme
{
    public static void Uygula()
    {
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        CultureInfo.CurrentCulture = turkce;
        CultureInfo.CurrentUICulture = turkce;

        Localizer.Active = new TurkceMetinler();
        GridLocalizer.Active = new TurkceTabloMetinleri();
    }

    private class TurkceMetinler : Localizer
    {
        public override string Language => "Türkçe";

        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
            StringId.OK => "Tamam",
            StringId.Cancel => "Vazgeç",
            StringId.LookUpEditValueIsNull => "",
            _ => base.GetLocalizedString(id)
        };
    }

    private class TurkceTabloMetinleri : GridLocalizer
    {
        public override string Language => "Türkçe";

        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.FindNullPrompt => "Ara...",
            GridStringId.FindControlFindButton => "Bul",
            GridStringId.FindControlClearButton => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }
}
