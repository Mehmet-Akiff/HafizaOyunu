using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HafizaOyunu
{
    public partial class FormHafizaOyunu : Form
    {
        // --- Oyun verileri (designer tarafında form elemanları var) ---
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
            ilkSecim = null;
            ikinciSecim = null;
            aktifOyuncu = 1;
            oyuncu1Skor = oyuncu2Skor = bulunanCiftSayisi = 0;

            for (int i = 0; i < 40; i++)
            {
                var kart = new Button
                {
                    Text = kartIkonlari[i], // başlangıçta görünür; başlangıç timer'ı sonra kapatacak
                    Font = new Font("Webdings", 48, FontStyle.Bold),
                    Size = new Size(100, 100),
                    ForeColor = Color.White,
                    BackColor = Color.CornflowerBlue,
                    Tag = kartIkonlari[i],
                    Enabled = true
                };
                kart.Click += Kart_Click;
                panelKartlar.Controls.Add(kart);
            }

            panelKartlar.Enabled = false;
            baslangicGosterimTimer.Start();
        }

        private void baslangicGosterimTimer_Tick(object sender, EventArgs e)
        {
            baslangicGosterimTimer.Stop();
            foreach (Button kart in panelKartlar.Controls)
            {
                if (kart.Enabled) kart.Text = "?";
            }
            panelKartlar.Enabled = true;
            lblAktifOyuncu.Text = "Sıra 1. Oyuncuda";
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            Button tiklananKart = sender as Button;
            if (tiklananKart == null) return;
            if (!tiklananKart.Enabled) return;
            if (ilkSecim == tiklananKart) return;
            if (!panelKartlar.Enabled) return;

            tiklananKart.Text = tiklananKart.Tag.ToString();

            if (ilkSecim == null)
            {
                ilkSecim = tiklananKart;
                kartAcikKalmaTimer.Stop();
                kartAcikKalmaTimer.Start();
                return;
            }

            ikinciSecim = tiklananKart;
            kartAcikKalmaTimer.Stop();
            panelKartlar.Enabled = false;

            if (ilkSecim.Tag.ToString() == ikinciSecim.Tag.ToString())
            {
                ilkSecim.Enabled = false;
                ikinciSecim.Enabled = false;
                bulunanCiftSayisi++;

                if (aktifOyuncu == 1) oyuncu1Skor++;
                else oyuncu2Skor++;

                lblOyuncu1Skor.Text = $"1. Oyuncu: {oyuncu1Skor}";
                lblOyuncu2Skor.Text = $"2. Oyuncu: {oyuncu2Skor}";

                ilkSecim = null;
                ikinciSecim = null;
                panelKartlar.Enabled = true;

                OyunBittiMiKontrolEt();
            }
            else
            {
                hataliCiftTimer.Stop();
                hataliCiftTimer.Start();
            }
        }

        private void kartAcikKalmaTimer_Tick(object sender, EventArgs e)
        {
            kartAcikKalmaTimer.Stop();
            if (ilkSecim != null && ikinciSecim == null)
            {
                ilkSecim.Text = "?";
                ilkSecim = null;
                SiraDegistir();
            }
            panelKartlar.Enabled = true;
        }

        private void hataliCiftTimer_Tick(object sender, EventArgs e)
        {
            hataliCiftTimer.Stop();

            if (ilkSecim != null) ilkSecim.Text = "?";
            if (ikinciSecim != null) ikinciSecim.Text = "?";

            ilkSecim = null;
            ikinciSecim = null;

            SiraDegistir();
            panelKartlar.Enabled = true;
        }

        private void SiraDegistir()
        {
            aktifOyuncu = (aktifOyuncu == 1) ? 2 : 1;
            lblAktifOyuncu.Text = $"Sıra {aktifOyuncu}. Oyuncuda";
        }

        private void OyunBittiMiKontrolEt()
        {
            string kazananMesaji = "";
            if (oyuncu1Skor == 11) kazananMesaji = "1. Oyuncu 11 çifte ulaştı ve oyunu kazandı!";
            else if (oyuncu2Skor == 11) kazananMesaji = "2. Oyuncu 11 çifte ulaştı ve oyunu kazandı!";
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
