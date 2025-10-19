// Gerekli kütüphaneleri dahil ediyoruz
using System.Globalization;

namespace odev;

public partial class BilimselHesapMakinasiSayfasi : ContentPage
{
    private double ilkSayi = 0;
    private string mevcutOperator = string.Empty;
    private bool yeniGirisBaslangici = true;

    public BilimselHesapMakinasiSayfasi()
    {
        InitializeComponent();
        BilimselSonucGosterimAlani.Text = "0";
    }

    // Yardımcı Metot: Tüm değişkenleri sıfırlar
    private void CevapTemizle()
    {
        ilkSayi = 0;
        mevcutOperator = string.Empty;
        BilimselSonucGosterimAlani.Text = "0";
        yeniGirisBaslangici = true;
    }

    // Yardımcı Metot: Sonuç alanındaki değeri uluslararası formata çevirip okur (virgülü noktaya)
    private double MevcutDegeriOku()
    {
        // Operatör varsa, sadece ilk kısmı oku (örneğin "10 +" metninden sadece "10" u oku)
        string ekranMetni = BilimselSonucGosterimAlani.Text.Split(' ')[0];

        if (double.TryParse(ekranMetni.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double deger))
        {
            return deger;
        }
        DisplayAlert("Hata", "Geçersiz sayı formatı!", "Tamam");
        CevapTemizle();
        return 0;
    }

    // Yardımcı Metot: Sayıyı ekrana yazar (noktayı virgüle çevirir)
    private void SonucuYazdir(double sonuc)
    {
        BilimselSonucGosterimAlani.Text = sonuc.ToString().Replace(".", ",");
        yeniGirisBaslangici = true;
    }

    // A. Sayı ve Virgül Girişi
    private void Sayi_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        string giris = buton.Text;

        if (giris == ",")
        {
            if (!BilimselSonucGosterimAlani.Text.Contains(","))
            {
                BilimselSonucGosterimAlani.Text += ",";
            }
            yeniGirisBaslangici = false;
            return;
        }

        if (yeniGirisBaslangici || BilimselSonucGosterimAlani.Text == "0" || BilimselSonucGosterimAlani.Text.Contains(" "))
        {
            // Eğer yeni giriş başlangıcı ise VEYA ekranda "10 +" gibi bir ifade varsa
            BilimselSonucGosterimAlani.Text = giris;
            yeniGirisBaslangici = false;
        }
        else
        {
            BilimselSonucGosterimAlani.Text += giris;
        }
    }

    // B. Operatör Girişi (+, -, X, /, mod) -- GÜNCELLENDİ
    private void Operator_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        mevcutOperator = buton.Text;

        ilkSayi = MevcutDegeriOku();

        // YENİ KISIM: Ekrana sayı ve operatörü yazdır.
        string ilkSayiGosterim = ilkSayi.ToString().Replace(".", ",");
        BilimselSonucGosterimAlani.Text = $"{ilkSayiGosterim} {mevcutOperator}";

        yeniGirisBaslangici = true;
    }

    // C. Eşittir İşlemi (=)
    private void Esittir_Clicked(object sender, EventArgs e)
    {
        if (mevcutOperator == string.Empty)
            return;

        // Ekranda sadece ikinci sayı veya işlem ifadesi var. İkinci sayıyı al.
        string ekranMetni = BilimselSonucGosterimAlani.Text;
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
                case "mod":
                    sonuc = ilkSayi % ikinciSayi;
                    break;
            }

            SonucuYazdir(sonuc);
            ilkSayi = sonuc;
            mevcutOperator = string.Empty;
        }
    }

    // D. Tek Girişli Bilimsel Fonksiyonlar (√x, sin, cos, log, x², 1/x, n!)
    private void TekliFonksiyon_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        string islem = buton.Text;
        double sayi = MevcutDegeriOku();
        double sonuc = sayi;

        switch (islem)
        {
            case "√x":
                if (sayi < 0)
                {
                    DisplayAlert("Hata", "Negatif sayının karekökü alınamaz!", "Tamam");
                    CevapTemizle();
                    return;
                }
                sonuc = Math.Sqrt(sayi);
                break;
            case "x²": sonuc = Math.Pow(sayi, 2); break;
            case "1/x":
                if (sayi == 0)
                {
                    DisplayAlert("Hata", "Sıfıra bölme yapılamaz!", "Tamam");
                    CevapTemizle();
                    return;
                }
                sonuc = 1.0 / sayi;
                break;
            case "sin": sonuc = Math.Sin(sayi); break;
            case "cos": sonuc = Math.Cos(sayi); break;
            case "log":
                if (sayi <= 0)
                {
                    DisplayAlert("Hata", "Logaritma için pozitif sayı girin!", "Tamam");
                    CevapTemizle();
                    return;
                }
                sonuc = Math.Log10(sayi);
                break;
            case "ln":
                if (sayi <= 0)
                {
                    DisplayAlert("Hata", "Doğal logaritma için pozitif sayı girin!", "Tamam");
                    CevapTemizle();
                    return;
                }
                sonuc = Math.Log(sayi);
                break;
            case "π": sonuc = Math.PI; break;
            case "exp": sonuc = Math.Exp(sayi); break;
        }

        SonucuYazdir(sonuc);
        ilkSayi = sonuc;
    }

    // E. Kontrol Tuşları (C, CE, ⌫, +/-, %)
    private void Kontrol_Clicked(object sender, EventArgs e)
    {
        Button buton = (Button)sender;
        string islem = buton.Text;

        switch (islem)
        {
            case "C": CevapTemizle(); break;
            case "CE": BilimselSonucGosterimAlani.Text = "0"; yeniGirisBaslangici = true; break;
            case "⌫":
                if (BilimselSonucGosterimAlani.Text.Contains(" "))
                {
                    string[] parcalar = BilimselSonucGosterimAlani.Text.Split(' ');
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
                        BilimselSonucGosterimAlani.Text = $"{parcalar[0]} {parcalar[1]}";
                    }
                }
                else if (BilimselSonucGosterimAlani.Text.Length > 1)
                {
                    BilimselSonucGosterimAlani.Text = BilimselSonucGosterimAlani.Text.Substring(0, BilimselSonucGosterimAlani.Text.Length - 1);
                }
                else
                {
                    BilimselSonucGosterimAlani.Text = "0";
                }
                yeniGirisBaslangici = false;
                break;
            case "+/-":
                double pozitifNegatifSayi = MevcutDegeriOku();
                pozitifNegatifSayi *= -1;
                BilimselSonucGosterimAlani.Text = pozitifNegatifSayi.ToString().Replace(".", ",");
                break;
            case "%":
                double yuzdeSayi = MevcutDegeriOku();
                double yuzdeSonuc = yuzdeSayi / 100.0;
                SonucuYazdir(yuzdeSonuc);
                break;
        }
    }
}