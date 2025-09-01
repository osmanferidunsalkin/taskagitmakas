using System;
using System.Windows.Forms;

namespace TasKagitMakasOyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSecim_Click(object sender, EventArgs e)
        {
            // Kullanıcının seçimini al
            string kullaniciSecimi = cmbSecim.Text;

            // Bilgisayarın seçimini belirle
            string bilgisayarSecimi = BilgisayarSeciminiYap();

            // Sonuçları kontrol et
            string sonuc = SonucuHesapla(kullaniciSecimi, bilgisayarSecimi);

            // Sonuçları ekranda göster
            MessageBox.Show($"Kullanıcı Seçimi: {kullaniciSecimi}\nBilgisayar Seçimi: {bilgisayarSecimi}\nSonuç: {sonuc}", "Sonuç");
        }

        private string BilgisayarSeciminiYap()
        {
            // Rastgele bir sayı üret (0, 1 veya 2)
            Random random = new Random();
            int rastgeleSayi = random.Next(3);

            // Sayıya karşılık gelen seçimi belirle
            switch (rastgeleSayi)
            {
                case 0:
                    return "Taş";
                case 1:
                    return "Kağıt";
                case 2:
                    return "Makas";
                default:
                    return "Hata";
            }
        }

        private string SonucuHesapla(string kullaniciSecimi, string bilgisayarSecimi)
        {
            // Kazananı belirle
            if (kullaniciSecimi == bilgisayarSecimi)
            {
                return "Berabere!";
            }
            else if ((kullaniciSecimi == "Taş" && bilgisayarSecimi == "Makas") ||
                     (kullaniciSecimi == "Kağıt" && bilgisayarSecimi == "Taş") ||
                     (kullaniciSecimi == "Makas" && bilgisayarSecimi == "Kağıt"))
            {
                return "Kazandınız!";
            }
            else
            {
                return "Kaybettiniz!";
            }
        }
    }
}
