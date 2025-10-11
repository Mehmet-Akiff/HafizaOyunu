namespace HafizaOyunu
{
    partial class FormHafizaOyunu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel panelKartlar;
        private System.Windows.Forms.Label lblOyuncu1Skor;
        private System.Windows.Forms.Label lblOyuncu2Skor;
        private System.Windows.Forms.Label lblAktifOyuncu;
        private System.Windows.Forms.Timer baslangicGosterimTimer;
        private System.Windows.Forms.Timer kartAcikKalmaTimer;
        private System.Windows.Forms.Timer hataliCiftTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelKartlar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblOyuncu1Skor = new System.Windows.Forms.Label();
            this.lblOyuncu2Skor = new System.Windows.Forms.Label();
            this.lblAktifOyuncu = new System.Windows.Forms.Label();
            this.baslangicGosterimTimer = new System.Windows.Forms.Timer(this.components);
            this.kartAcikKalmaTimer = new System.Windows.Forms.Timer(this.components);
            this.hataliCiftTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // panelKartlar
            // 
            this.panelKartlar.Enabled = false;
            this.panelKartlar.Location = new System.Drawing.Point(12, 54);
            this.panelKartlar.Name = "panelKartlar";
            this.panelKartlar.Size = new System.Drawing.Size(880, 480);
            this.panelKartlar.TabIndex = 0;
            // 
            // lblOyuncu1Skor
            // 
            this.lblOyuncu1Skor.AutoSize = true;
            this.lblOyuncu1Skor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblOyuncu1Skor.Location = new System.Drawing.Point(12, 15);
            this.lblOyuncu1Skor.Name = "lblOyuncu1Skor";
            this.lblOyuncu1Skor.Size = new System.Drawing.Size(136, 25);
            this.lblOyuncu1Skor.TabIndex = 1;
            this.lblOyuncu1Skor.Text = "1. Oyuncu: 0";
            // 
            // lblOyuncu2Skor
            // 
            this.lblOyuncu2Skor.AutoSize = true;
            this.lblOyuncu2Skor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblOyuncu2Skor.Location = new System.Drawing.Point(760, 15);
            this.lblOyuncu2Skor.Name = "lblOyuncu2Skor";
            this.lblOyuncu2Skor.Size = new System.Drawing.Size(136, 25);
            this.lblOyuncu2Skor.TabIndex = 2;
            this.lblOyuncu2Skor.Text = "2. Oyuncu: 0";
            // 
            // lblAktifOyuncu
            // 
            this.lblAktifOyuncu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAktifOyuncu.Location = new System.Drawing.Point(154, 4);
            this.lblAktifOyuncu.Name = "lblAktifOyuncu";
            this.lblAktifOyuncu.Size = new System.Drawing.Size(600, 36);
            this.lblAktifOyuncu.TabIndex = 3;
            this.lblAktifOyuncu.Text = "Sıra 1. Oyuncuda";
            this.lblAktifOyuncu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // baslangicGosterimTimer
            // 
            this.baslangicGosterimTimer.Interval = 5000;
            this.baslangicGosterimTimer.Tick += new System.EventHandler(this.baslangicGosterimTimer_Tick);
            // 
            // kartAcikKalmaTimer
            // 
            this.kartAcikKalmaTimer.Interval = 5000;
            this.kartAcikKalmaTimer.Tick += new System.EventHandler(this.kartAcikKalmaTimer_Tick);
            // 
            // hataliCiftTimer
            // 
            this.hataliCiftTimer.Interval = 1000;
            this.hataliCiftTimer.Tick += new System.EventHandler(this.hataliCiftTimer_Tick);
            // 
            // FormHafizaOyunu
            // 
            this.ClientSize = new System.Drawing.Size(904, 550);
            this.Controls.Add(this.lblAktifOyuncu);
            this.Controls.Add(this.lblOyuncu2Skor);
            this.Controls.Add(this.lblOyuncu1Skor);
            this.Controls.Add(this.panelKartlar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormHafizaOyunu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hafıza Oyunu";
            this.Load += new System.EventHandler(this.FormHafizaOyunu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
