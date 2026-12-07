using System.Globalization;

namespace Ödev2;

public partial class KrediPage : ContentPage
{
    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");

    public KrediPage()
    {
        InitializeComponent();
        KrediTuruPicker.ItemsSource = new[]
        {
            "İhtiyaç Kredisi",
            "Konut Kredisi",
            "Taşıt Kredisi",
            "Ticari Kredi"
        };
        GuncelleVadeLabel();
    }

    private void VadeSlider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        GuncelleVadeLabel();
    }

    private void GuncelleVadeLabel()
    {
        if (VadeLabel is not null && VadeSlider is not null)
        {
            VadeLabel.Text = $"{(int)Math.Round(VadeSlider.Value)} ay";
        }
    }

    // Girilen bilgilere göre kredi ödeme planını hesaplar.
    private async void Hesapla_Clicked(object? sender, EventArgs e)
    {
        SonuclariTemizle();

        // Kredi türü seçimini ve temel girişleri doğrula.
        if (KrediTuruPicker.SelectedItem is not string krediTuru)
        {
            await DisplayAlertAsync("Eksik bilgi", "Lütfen bir kredi türü seçin.", "Tamam");
            return;
        }

        // Tutarı okuyup belirsiz ayırıcı kullanımlarını kullanıcıya bildir.
        bool tutarOkundu = SayiOku(KrediTutariEntry.Text, out double tutar, out bool tutarBelirsiz);
        if (tutarBelirsiz)
        {
            await DisplayAlertAsync("Belirsiz tutar", "Bu değer farklı biçimlerde yorumlanabilir. Ayırıcıları açıkça belirterek tekrar girin (ör. 1.234,56) veya binlik ayırıcı kullanmayın (1234,56).", "Tamam");
            return;
        }

        if (!tutarOkundu || tutar <= 0)
        {
            await DisplayAlertAsync("Geçersiz tutar", "Kredi tutarını sıfırdan büyük bir sayı olarak girin.", "Tamam");
            return;
        }
        // Yıllık faiz girişini doğrula; ayırıcı belirsizse açıklayıcı uyarı göster.
        bool faizOkundu = SayiOku(YillikFaizEntry.Text, out double yillikFaiz, out bool faizBelirsiz);
        if (faizBelirsiz)
        {
            await DisplayAlertAsync("Belirsiz faiz", "Bu değer farklı biçimlerde yorumlanabilir. Ayırıcıları açıkça belirterek tekrar girin (ör. 1.234,56) veya binlik ayırıcı kullanmayın (1234,56).", "Tamam");
            return;
        }

        if (!faizOkundu || yillikFaiz < 0)
        {
            await DisplayAlertAsync("Geçersiz faiz", "Yıllık faiz oranını sıfır veya daha büyük bir sayı olarak girin.", "Tamam");
            return;
        }
        // Kaydırıcıdan alınan vadenin en az bir ay olduğunu doğrula.
        int vade = (int)Math.Round(VadeSlider.Value);
        if (vade <= 0)
        {
            await DisplayAlertAsync("Geçersiz vade", "Vade en az 1 ay olmalıdır.", "Tamam");
            return;
        }

        // Seçilen kredi türüne ait vergi oranlarını uygula.
        (double kkdf, double bsmv) = krediTuru switch
        {
            "İhtiyaç Kredisi" => (0.15, 0.10),
            "Konut Kredisi" => (0, 0),
            "Taşıt Kredisi" => (0.15, 0.05),
            "Ticari Kredi" => (0, 0.05),
            _ => (0, 0)
        };

        // Vergiler dahil aylık faiz oranıyla taksit tutarını hesapla.
        double aylikOran = yillikFaiz / 12.0;
        double brutFaiz = (aylikOran + aylikOran * bsmv + aylikOran * kkdf) / 100.0;
        double taksit;

        if (brutFaiz == 0)
        {
            taksit = tutar / vade;
        }
        else
        {
            double kuvvet = Math.Pow(1 + brutFaiz, vade);
            taksit = tutar * brutFaiz * kuvvet / (kuvvet - 1);
        }

        // Vade boyunca ödenecek toplamı ve faiz kısmını bul.
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        // Sonuçların sonlu sayılar olduğunu kontrol et.
        if (!double.IsFinite(taksit) || !double.IsFinite(toplamOdeme) || !double.IsFinite(toplamFaiz))
        {
            await DisplayAlertAsync("Hesaplama yapılamadı", "Girilen değerlerle geçerli bir sonuç üretilemedi. Bilgileri kontrol edin.", "Tamam");
            return;
        }

        // Hesaplanan değerleri Türk lirası biçiminde göster.
        AylikTaksitLabel.Text = ParaYaz(taksit);
        ToplamOdemeLabel.Text = ParaYaz(toplamOdeme);
        ToplamFaizLabel.Text = ParaYaz(toplamFaiz);
    }

    // Sayı biçimini çözer; tek ayırıcının üçlü grup olabileceği durumları belirsiz sayar.
    private static bool SayiOku(string? metin, out double sayi, out bool belirsiz)
    {
        sayi = 0;
        belirsiz = false;
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }

        string temizMetin = metin.Trim().Replace(" ", string.Empty).Replace("\u00a0", string.Empty);
        string isaret = string.Empty;
        if (temizMetin[0] is '+' or '-')
        {
            isaret = temizMetin[..1];
            temizMetin = temizMetin[1..];
        }

        if (temizMetin.Length == 0 || temizMetin.Any(karakter =>
            !(karakter >= '0' && karakter <= '9') && karakter != ',' && karakter != '.'))
        {
            return false;
        }

        int virgulSayisi = temizMetin.Count(karakter => karakter == ',');
        int noktaSayisi = temizMetin.Count(karakter => karakter == '.');
        string sayiMetni;

        if (virgulSayisi > 0 && noktaSayisi > 0)
        {
            char ondalikAyiraci = temizMetin.LastIndexOf(',') > temizMetin.LastIndexOf('.') ? ',' : '.';
            char binlikAyiraci = ondalikAyiraci == ',' ? '.' : ',';
            int ondalikKonumu = temizMetin.LastIndexOf(ondalikAyiraci);
            string tamKisim = temizMetin[..ondalikKonumu];
            string ondalikKisim = temizMetin[(ondalikKonumu + 1)..];

            if (!RakamMi(ondalikKisim) || !GruplamaGecerli(tamKisim, binlikAyiraci))
            {
                return false;
            }

            sayiMetni = tamKisim.Replace(binlikAyiraci.ToString(), string.Empty) + "." + ondalikKisim;
        }
        else if (virgulSayisi > 0 || noktaSayisi > 0)
        {
            char ayirac = virgulSayisi > 0 ? ',' : '.';
            int ayiracSayisi = virgulSayisi + noktaSayisi;
            if (ayiracSayisi == 1)
            {
                int ayiracKonumu = temizMetin.IndexOf(ayirac);
                string tamKisim = temizMetin[..ayiracKonumu];
                string ondalikKisim = temizMetin[(ayiracKonumu + 1)..];
                if (!RakamMi(tamKisim) || !RakamMi(ondalikKisim))
                {
                    return false;
                }

                if (tamKisim.Length <= 3 && ondalikKisim.Length == 3 && tamKisim != "0")
                {
                    belirsiz = true;
                    return false;
                }

                sayiMetni = tamKisim + "." + ondalikKisim;
            }
            else
            {
                if (!GruplamaGecerli(temizMetin, ayirac))
                {
                    return false;
                }

                sayiMetni = temizMetin.Replace(ayirac.ToString(), string.Empty);
            }
        }
        else
        {
            if (!RakamMi(temizMetin))
            {
                return false;
            }

            sayiMetni = temizMetin;
        }

        return double.TryParse(isaret + sayiMetni, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out sayi)
            && double.IsFinite(sayi);
    }

    // Binlik gruplarında ilk bölümün 1–3, sonraki bölümlerin tam 3 basamak olduğunu denetler.
    private static bool GruplamaGecerli(string metin, char ayirac)
    {
        string[] gruplar = metin.Split(ayirac);
        if (gruplar.Length == 1)
        {
            return RakamMi(gruplar[0]);
        }

        if (gruplar[0].Length is < 1 or > 3 || !RakamMi(gruplar[0]))
        {
            return false;
        }

        for (int i = 1; i < gruplar.Length; i++)
        {
            if (gruplar[i].Length != 3 || !RakamMi(gruplar[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static bool RakamMi(string metin)
    {
        return metin.Length > 0 && metin.All(karakter => karakter >= '0' && karakter <= '9');
    }

    private static string ParaYaz(double tutar)
    {
        return $"{tutar.ToString("N2", TurkceKultur)} TL";
    }

    private void SonuclariTemizle()
    {
        AylikTaksitLabel.Text = "—";
        ToplamOdemeLabel.Text = "—";
        ToplamFaizLabel.Text = "—";
    }
}
