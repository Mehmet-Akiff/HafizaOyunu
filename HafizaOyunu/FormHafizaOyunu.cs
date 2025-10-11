using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HafizaOyunu
{
    public partial class FormHafizaOyunu : Form
    {
        Random rastgele = new Random();
        List<string> ikonlar = new List<string>()
        {
            "!", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
            "W", "X", "Y", "Z", "b", "c", "d", "e", "f", "g"
        };

        Button ilkSecim, ikinciSecim;
        int aktifOyuncu = 1;
        int oyuncu1Skor = 0;
        int oyuncu2Skor = 0;
        int bulunanCiftSayisi = 0;

        public FormHafizaOyunu()
        {
            InitializeComponent();
        }

        private void FormHafizaOyunu_Load(object sender, EventArgs e)
        {
            OyunuKur();
        }

        private void OyunuKur()
        {
            lblAktifOyuncu.Text = "Oyuna Başlamak İçin Bekleyin...";
            lblOyuncu1Skor.Text = "1. Oyuncu: 0";
            lblOyuncu2Skor.Text = "2. Oyuncu: 0";

            var kartIkonlari = ikonlar.Concat(ikonlar).OrderBy(x => rastgele.Next()).ToList();

            panelKartlar.Controls.Clear();
            for (int i = 0; i < 40; i++)
            {
                var kart = new Button
                {
                    Text = kartIkonlari[i], // Başlangıçta sembol göster
                    Font = new Font("Webdings", 48, FontStyle.Bold),
                    Size = new Size(80, 80),
                    ForeColor = Color.Black,
                    BackColor = Color.LightBlue,
                    Tag = kartIkonlari[i],
                    Margin = new Padding(5)
                };
                kart.Click += Kart_Click;
                panelKartlar.Controls.Add(kart);
            }

            baslangicGosterimTimer.Start(); // 5 saniye açık göster
        }

        private void baslangicGosterimTimer_Tick(object sender, EventArgs e)
        {
            baslangicGosterimTimer.Stop();

            // Kartları kapat
            foreach (Button kart in panelKartlar.Controls)
            {
                kart.Text = "";
                kart.BackColor = Color.Gray;
                kart.ForeColor = Color.Gray;
                kart.UseVisualStyleBackColor = false;
                kart.Enabled = true;
            }

            panelKartlar.Enabled = true;
            lblAktifOyuncu.Text = "Sıra 1. Oyuncuda";
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            Button tiklananKart = sender as Button;
            if (tiklananKart == null || ilkSecim == tiklananKart || !panelKartlar.Enabled) return;

            tiklananKart.Text = tiklananKart.Tag.ToString();
            tiklananKart.ForeColor = Color.Black;
            tiklananKart.BackColor = Color.LightBlue;

            if (ilkSecim == null)
            {
                ilkSecim = tiklananKart;
                kartAcikKalmaTimer.Start();
                return;
            }

            ikinciSecim = tiklananKart;
            kartAcikKalmaTimer.Stop();
            panelKartlar.Enabled = false;

            if (ilkSecim.Tag.ToString() == ikinciSecim.Tag.ToString())
            {
                // Eşleşti
                ilkSecim.Enabled = false;
                ikinciSecim.Enabled = false;
                bulunanCiftSayisi++;

                if (aktifOyuncu == 1) oyuncu1Skor++;
                else oyuncu2Skor++;

                lblOyuncu1Skor.Text = $"1. Oyuncu: {oyuncu1Skor}";
                lblOyuncu2Skor.Text = $"2. Oyuncu: {oyuncu2Skor}";

                SırayıSifirla();
                OyunBittiMiKontrolEt();
            }
            else
            {
                hataliCiftTimer.Start();
            }
        }

        private void kartAcikKalmaTimer_Tick(object sender, EventArgs e)
        {
            kartAcikKalmaTimer.Stop();
            if (ilkSecim != null && ikinciSecim == null)
            {
                ilkSecim.Text = "";
                ilkSecim.BackColor = Color.Gray;
                ilkSecim.ForeColor = Color.Gray;
                SırayıSifirla();
                SiraDegistir();
            }
        }

        private void hataliCiftTimer_Tick(object sender, EventArgs e)
        {
            hataliCiftTimer.Stop();

            if (ilkSecim != null)
            {
                ilkSecim.Text = "";
                ilkSecim.BackColor = Color.Gray;
                ilkSecim.ForeColor = Color.Gray;
            }

            if (ikinciSecim != null)
            {
                ikinciSecim.Text = "";
                ikinciSecim.BackColor = Color.Gray;
                ikinciSecim.ForeColor = Color.Gray;
            }

            SırayıSifirla();
            SiraDegistir();
        }

        private void SiraDegistir()
        {
            aktifOyuncu = (aktifOyuncu == 1) ? 2 : 1;
            lblAktifOyuncu.Text = $"Sıra {aktifOyuncu}. Oyuncuda";
            panelKartlar.Enabled = true;
        }

        private void SırayıSifirla()
        {
            ilkSecim = null;
            ikinciSecim = null;
            panelKartlar.Enabled = true;
        }

        private void OyunBittiMiKontrolEt()
        {
            string kazananMesaji = "";

            if (oyuncu1Skor == 11)
                kazananMesaji = "1. Oyuncu 11 çifte ulaştı ve oyunu kazandı!";
            else if (oyuncu2Skor == 11)
                kazananMesaji = "2. Oyuncu 11 çifte ulaştı ve oyunu kazandı!";
            else if (bulunanCiftSayisi == 20)
            {
                if (oyuncu1Skor > oyuncu2Skor) kazananMesaji = "Tüm çiftler bulundu! 1. Oyuncu kazandı!";
                else if (oyuncu2Skor > oyuncu1Skor) kazananMesaji = "Tüm çiftler bulundu! 2. Oyuncu kazandı!";
                else kazananMesaji = "Tüm çiftler bulundu! Oyun berabere!";
            }

            if (!string.IsNullOrEmpty(kazananMesaji))
            {
                panelKartlar.Enabled = false;
                MessageBox.Show(kazananMesaji, "Oyun Bitti");
            }
        }
    }
}
