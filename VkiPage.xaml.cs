using System.Globalization;

namespace Ödev2;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();
        VkiHesapla();
    }

    // Slider değerleri değişince etiketleri ve VKİ sonucunu yenile.
    private void Degerler_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (KiloSlider is null || BoySlider is null || KiloLabel is null || BoyLabel is null || VkiSonucLabel is null)
        {
            return;
        }

        KiloLabel.Text = $"{KiloSlider.Value:F0} kg";
        BoyLabel.Text = $"{BoySlider.Value:F0} cm";
        VkiHesapla();
    }

    // Kilo ve boydan VKİ değerini hesapla ve sonucu göster.
    private void VkiHesapla()
    {
        double kilo = Math.Round(KiloSlider.Value);
        double boy = Math.Round(BoySlider.Value) / 100.0;

        if (boy <= 0)
        {
            VkiSonucLabel.Text = "—";
            return;
        }

        // VKİ formülü: kilo / boyun metre cinsinden karesi.
        double vki = kilo / (boy * boy);
        VkiSonucLabel.Text = vki.ToString("F2", CultureInfo.GetCultureInfo("tr-TR"));
    }
}
