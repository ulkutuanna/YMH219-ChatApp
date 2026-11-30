namespace ChatClient
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSunucu = new Label();
            txtSunucuIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblKullanici = new Label();
            txtKullaniciAdi = new TextBox();
            btnBaglan = new Button();
            btnBaglantiyiKes = new Button();
            lblDurum = new Label();
            lstMesajlar = new ListBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // lblSunucu
            // 
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(12, 18);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Size = new Size(75, 20);
            lblSunucu.TabIndex = 0;
            lblSunucu.Text = "Sunucu IP:";
            // 
            // txtSunucuIp
            // 
            txtSunucuIp.Location = new Point(95, 15);
            txtSunucuIp.Name = "txtSunucuIp";
            txtSunucuIp.Size = new Size(110, 27);
            txtSunucuIp.TabIndex = 1;
            txtSunucuIp.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(220, 18);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(265, 15);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(70, 27);
            txtPort.TabIndex = 3;
            txtPort.Text = "5000";
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(350, 18);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(93, 20);
            lblKullanici.TabIndex = 4;
            lblKullanici.Text = "Kullanıcı adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(445, 15);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(120, 27);
            txtKullaniciAdi.TabIndex = 5;
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(12, 50);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(120, 32);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;
            // 
            // btnBaglantiyiKes
            // 
            btnBaglantiyiKes.Location = new Point(140, 50);
            btnBaglantiyiKes.Name = "btnBaglantiyiKes";
            btnBaglantiyiKes.Size = new Size(140, 32);
            btnBaglantiyiKes.TabIndex = 7;
            btnBaglantiyiKes.Text = "Bağlantıyı Kes";
            btnBaglantiyiKes.UseVisualStyleBackColor = true;
            btnBaglantiyiKes.Click += btnBaglantiyiKes_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(300, 58);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(133, 20);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Durum: Bağlı değil";
            // 
            // lstMesajlar
            // 
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(12, 95);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(680, 264);
            lstMesajlar.TabIndex = 9;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(12, 390);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(590, 27);
            txtMesaj.TabIndex = 10;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(610, 388);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(82, 32);
            btnGonder.TabIndex = 11;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 433);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(lstMesajlar);
            Controls.Add(lblDurum);
            Controls.Add(btnBaglantiyiKes);
            Controls.Add(btnBaglan);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullanici);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtSunucuIp);
            Controls.Add(lblSunucu);
            Name = "Form1";
            Text = "Chat İstemcisi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucuIp;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblKullanici;
        private TextBox txtKullaniciAdi;
        private Button btnBaglan;
        private Button btnBaglantiyiKes;
        private Label lblDurum;
        private ListBox lstMesajlar;
        private TextBox txtMesaj;
        private Button btnGonder;
    }
}
