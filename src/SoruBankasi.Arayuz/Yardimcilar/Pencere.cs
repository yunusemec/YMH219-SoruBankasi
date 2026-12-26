namespace SoruBankasi.Arayuz.Yardimcilar;

/// <summary>Projeksiyon gibi küçük ekranlarda pencerelerin ekrandan taşmasını önler.</summary>
internal static class Pencere
{
    /// <summary>
    /// Ekrana sığmayan pencereyi büyütülebiliyorsa tam ekran yapar, değilse ekran kadar
    /// küçültür. Pencerenin boyu belli olduktan sonra, OnLoad içinde çağrılır.
    /// </summary>
    public static void EkranaSigdir(Form form)
    {
        Rectangle alan = Screen.FromControl(form).WorkingArea;
        if (form.Width <= alan.Width && form.Height <= alan.Height) return;

        if (form.MaximizeBox)
        {
            form.WindowState = FormWindowState.Maximized;
            return;
        }
        form.Bounds = Rectangle.Intersect(form.Bounds, alan);
    }
}
