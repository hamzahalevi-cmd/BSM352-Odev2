using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace Ödev2;

public partial class RenkPage : ContentPage
{
    private string renkKodu = "#283A8A";

    public RenkPage()
    {
        InitializeComponent();
        KirmiziSlider.Value = 40;
        YesilSlider.Value = 58;
        MaviSlider.Value = 138;
        GuncelleRenk();
    }

    // Renk kaydırıcıları değiştiğinde önizlemeyi güncelle.
    private void RenkDegisti(object? sender, ValueChangedEventArgs e)
    {
        if (KirmiziSlider is null || YesilSlider is null || MaviSlider is null || KirmiziLabel is null || YesilLabel is null || MaviLabel is null || RenkKoduLabel is null)
        {
            return;
        }

        GuncelleRenk();
    }

    // RGB kanallarından rengi ve HEX kodunu üret.
    private void GuncelleRenk()
    {
        int kirmizi = (int)Math.Round(KirmiziSlider.Value);
        int yesil = (int)Math.Round(YesilSlider.Value);
        int mavi = (int)Math.Round(MaviSlider.Value);

        renkKodu = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
        Color renk = Color.FromRgb(kirmizi, yesil, mavi);

        BackgroundColor = renk;
        KirmiziLabel.Text = kirmizi.ToString();
        YesilLabel.Text = yesil.ToString();
        MaviLabel.Text = mavi.ToString();
        RenkKoduLabel.Text = renkKodu;
    }

    // Oluşan HEX kodunu panoya kopyala.
    private async void Kopyala_Clicked(object? sender, EventArgs e)
    {
        try
        {
            await Clipboard.Default.SetTextAsync(renkKodu);
            await DisplayAlertAsync("Kopyalandı", $"{renkKodu} renk kodu panoya kopyalandı.", "Tamam");
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Kopyalanamadı", "Renk kodu panoya kopyalanırken bir sorun oluştu.", "Tamam");
        }
    }

    // Üç RGB kanalı için rastgele değer seç.
    private void RastgeleRenk_Clicked(object? sender, EventArgs e)
    {
        KirmiziSlider.Value = Random.Shared.Next(0, 256);
        YesilSlider.Value = Random.Shared.Next(0, 256);
        MaviSlider.Value = Random.Shared.Next(0, 256);
        GuncelleRenk();
    }
}
