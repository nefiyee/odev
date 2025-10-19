// Gerekli kütüphaneleri dahil ediyoruz
using System.Globalization;

namespace odev;

public partial class StandartHesapMakinasiSayfasi : ContentPage
{
    private double ilkSayi = 0;
    private string mevcutOperator = string.Empty;
    private bool yeniGirisBaslangici = true;

    public StandartHesapMakinasiSayfasi()
    {
        InitializeComponent();
        SonucGosterimAlani.Text = "0";
    }

    // Sayı ve Virgül Girişi Metodu (0-9 ve ,)
    private void Sayi_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        string giris = buton.Text;

        if (giris == ",")
        {
            if (!SonucGosterimAlani.Text.Contains(","))
            {
                SonucGosterimAlani.Text += ",";
            }
            yeniGirisBaslangici = false;
            return;
        }

        if (yeniGirisBaslangici || SonucGosterimAlani.Text == "0")
        {
            SonucGosterimAlani.Text = giris;
            yeniGirisBaslangici = false;
        }
        else
        {
            // Eğer ekranda sadece bir işlem ifadesi varsa (örn: "10 + "),
            // yeni sayıya geçmeden önce ifadeyi temizle.
            if (SonucGosterimAlani.Text.Contains(" ") && !SonucGosterimAlani.Text.Contains(","))
            {
                SonucGosterimAlani.Text = giris;
            }
            else
            {
                SonucGosterimAlani.Text += giris;
            }
        }
    }

    // Operatör Girişi Metodu (+, -, X, /) -- GÜNCELLENDİ
    private void Operator_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        mevcutOperator = buton.Text;

        // Sayıyı al, virgülü noktaya çevirerek uluslararası formatta oku
        if (double.TryParse(SonucGosterimAlani.Text.Replace(",", ".").Split(' ')[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double geciciSayi))
        {
            ilkSayi = geciciSayi;

            // YENİ KISIM: Ekrana sayı ve operatörü yazdır.
            string ilkSayiGosterim = ilkSayi.ToString().Replace(".", ",");
            SonucGosterimAlani.Text = $"{ilkSayiGosterim} {mevcutOperator}";

            yeniGirisBaslangici = true; // Yeni sayı girişine başla
        }
        else
        {
            DisplayAlert("Hata", "Geçersiz sayı formatı!", "Tamam");
            CevapTemizle();
        }
    }

    // Eşittir İşlemi (=)
    private void Esittir_Clicked(object sender, EventArgs e)
    {
        if (mevcutOperator == string.Empty)
            return;

        // Ekranda sadece ikinci sayı veya işlem ifadesi var. İkinci sayıyı al.
        string ekranMetni = SonucGosterimAlani.Text;
        string ikinciSayiMetni = ekranMetni.Contains(" ") ? ekranMetni.Split(' ')[1] : ekranMetni;

        if (double.TryParse(ikinciSayiMetni.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double ikinciSayi))
        {
            double sonuc = 0;

            switch (mevcutOperator)
            {
                case "+": sonuc = ilkSayi + ikinciSayi; break;
                case "-": sonuc = ilkSayi - ikinciSayi; break;
                case "X": sonuc = ilkSayi * ikinciSayi; break;
                case "/":
                    if (ikinciSayi == 0)
                    {
                        DisplayAlert("Hata", "Sıfıra bölme yapılamaz!", "Tamam");
                        CevapTemizle();
                        return;
                    }
                    sonuc = ilkSayi / ikinciSayi;
                    break;
            }

            SonucGosterimAlani.Text = sonuc.ToString().Replace(".", ",");
            ilkSayi = sonuc;
            mevcutOperator = string.Empty;
            yeniGirisBaslangici = true;
        }
    }

    // Kontrol Tuşları (C, CE, ⌫, +/-, %)
    private void Kontrol_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        string islem = buton.Text;

        switch (islem)
        {
            case "C": CevapTemizle(); break;
            case "CE": SonucGosterimAlani.Text = "0"; yeniGirisBaslangici = true; break;
            case "⌫":
                if (SonucGosterimAlani.Text.Contains(" ")) // İşlem ifadesi varsa (örn: "10 + "), sadece ikinci sayıyı sil
                {
                    string[] parcalar = SonucGosterimAlani.Text.Split(' ');
                    if (parcalar.Length > 1)
                    {
                        if (parcalar[1].Length > 1)
                        {
                            parcalar[1] = parcalar[1].Substring(0, parcalar[1].Length - 1);
                        }
                        else
                        {
                            parcalar[1] = "0";
                        }
                        SonucGosterimAlani.Text = $"{parcalar[0]} {parcalar[1]}";
                    }
                }
                else if (SonucGosterimAlani.Text.Length > 1)
                {
                    SonucGosterimAlani.Text = SonucGosterimAlani.Text.Substring(0, SonucGosterimAlani.Text.Length - 1);
                }
                else
                {
                    SonucGosterimAlani.Text = "0";
                }
                yeniGirisBaslangici = false;
                break;
            case "+/-":
                if (double.TryParse(SonucGosterimAlani.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double pozitifNegatifSayi))
                {
                    pozitifNegatifSayi *= -1;
                    SonucGosterimAlani.Text = pozitifNegatifSayi.ToString().Replace(".", ",");
                }
                break;
            case "%":
                if (double.TryParse(SonucGosterimAlani.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double yuzdeSayi))
                {
                    double yuzdeSonuc = yuzdeSayi / 100.0;
                    SonucGosterimAlani.Text = yuzdeSonuc.ToString().Replace(".", ",");
                    yeniGirisBaslangici = true;
                }
                break;
        }
    }

    private void CevapTemizle()
    {
        ilkSayi = 0;
        mevcutOperator = string.Empty;
        SonucGosterimAlani.Text = "0";
        yeniGirisBaslangici = true;
    }
}