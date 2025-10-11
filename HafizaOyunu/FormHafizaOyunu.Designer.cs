using System;
using System.Windows.Forms;
using System.Drawing;

namespace HafizaOyunu
{
    partial class FormHafizaOyunu
    {
        /// <summary>
        /// Designer değişkenleri
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel panelKartlar;
        private Label lblOyuncu1Skor;
        private Label lblOyuncu2Skor;
        private Label lblAktifOyuncu;
        private Timer baslangicGosterimTimer;
        private Timer kartAcikKalmaTimer;
        private Timer hataliCiftTimer;

        /// <summary>
        /// Temizleme
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Designer tarafından gereken metot
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelKartlar = new FlowLayoutPanel();
            this.lblOyuncu1Skor = new Label();
            this.lblOyuncu2Skor = new Label();
            this.lblAktifOyuncu = new Label();
            this.baslangicGosterimTimer = new Timer(this.components);
            this.kartAcikKalmaTimer = new Timer(this.components);
            this.hataliCiftTimer = new Timer(this.components);

            this.SuspendLayout();
            // panelKartlar
            this.panelKartlar.Enabled = false;
            this.panelKartlar.Location = new System.Drawing.Point(12, 54);
            this.panelKartlar.Name = "panelKartlar";
            this.panelKartlar.Size = new System.Drawing.Size(1040, 420);
            this.panelKartlar.TabIndex = 0;
            // lblOyuncu1Skor
            this.lblOyuncu1Skor.AutoSize = true;
            this.lblOyuncu1Skor.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold);
            this.lblOyuncu1Skor.Location = new System.Drawing.Point(12, 13);
            this.lblOyuncu1Skor.Name = "lblOyuncu1Skor";
            this.lblOyuncu1Skor.Size = new System.Drawing.Size(126, 24);
            this.lblOyuncu1Skor.TabIndex = 1;
            this.lblOyuncu1Skor.Text = "1. Oyuncu: 0";
            // lblOyuncu2Skor
            this.lblOyuncu2Skor.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.lblOyuncu2Skor.AutoSize = true;
            this.lblOyuncu2Skor.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold);
            this.lblOyuncu2Skor.Location = new System.Drawing.Point(926, 13);
            this.lblOyuncu2Skor.Name = "lblOyuncu2Skor";
            this.lblOyuncu2Skor.Size = new System.Drawing.Size(126, 24);
            this.lblOyuncu2Skor.TabIndex = 2;
            this.lblOyuncu2Skor.Text = "2. Oyuncu: 0";
            // lblAktifOyuncu
            this.lblAktifOyuncu.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) | AnchorStyles.Right)));
            this.lblAktifOyuncu.Font = new Font("Microsoft Sans Serif", 14.25F);
            this.lblAktifOyuncu.Location = new System.Drawing.Point(250, 13);
            this.lblAktifOyuncu.Name = "lblAktifOyuncu";
            this.lblAktifOyuncu.Size = new System.Drawing.Size(550, 24);
            this.lblAktifOyuncu.TabIndex = 3;
            this.lblAktifOyuncu.Text = "Sıra 1. Oyuncuda";
            this.lblAktifOyuncu.TextAlign = ContentAlignment.MiddleCenter;
            // baslangicGosterimTimer
            this.baslangicGosterimTimer.Interval = 5000;
            this.baslangicGosterimTimer.Tick += new EventHandler(this.baslangicGosterimTimer_Tick);
            // kartAcikKalmaTimer
            this.kartAcikKalmaTimer.Interval = 5000;
            this.kartAcikKalmaTimer.Tick += new EventHandler(this.kartAcikKalmaTimer_Tick);
            // hataliCiftTimer
            this.hataliCiftTimer.Interval = 1000;
            this.hataliCiftTimer.Tick += new EventHandler(this.hataliCiftTimer_Tick);
            // FormHafizaOyunu
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 481);
            this.Controls.Add(this.lblAktifOyuncu);
            this.Controls.Add(this.lblOyuncu2Skor);
            this.Controls.Add(this.lblOyuncu1Skor);
            this.Controls.Add(this.panelKartlar);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormHafizaOyunu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hafıza Oyunu";
            this.Load += new EventHandler(this.FormHafizaOyunu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
