namespace ChatServer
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
            lstMesajlar = new ListBox();
            lblMesajlar = new Label();
            lstIstemciler = new ListBox();
            lblIstemciler = new Label();
            lblDurum = new Label();
            btnDurdur = new Button();
            btnBaslat = new Button();
            txtPort = new TextBox();
            lblPort = new Label();
            SuspendLayout();
            // 
            // lstMesajlar
            // 
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(280, 108);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(410, 304);
            lstMesajlar.TabIndex = 17;
            // 
            // lblMesajlar
            // 
            lblMesajlar.AutoSize = true;
            lblMesajlar.Location = new Point(280, 86);
            lblMesajlar.Name = "lblMesajlar";
            lblMesajlar.Size = new Size(68, 20);
            lblMesajlar.TabIndex = 16;
            lblMesajlar.Text = "Mesajlar:";
            // 
            // lstIstemciler
            // 
            lstIstemciler.FormattingEnabled = true;
            lstIstemciler.Location = new Point(12, 108);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(250, 304);
            lstIstemciler.TabIndex = 15;
            // 
            // lblIstemciler
            // 
            lblIstemciler.AutoSize = true;
            lblIstemciler.Location = new Point(12, 86);
            lblIstemciler.Name = "lblIstemciler";
            lblIstemciler.Size = new Size(114, 20);
            lblIstemciler.TabIndex = 14;
            lblIstemciler.Text = "Bağlı İstemciler:\t";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 54);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(154, 20);
            lblDurum.TabIndex = 13;
            lblDurum.Text = "Durum: Sunucu Kapalı";
            // 
            // btnDurdur
            // 
            btnDurdur.Enabled = false;
            btnDurdur.Location = new Point(310, 8);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(140, 32);
            btnDurdur.TabIndex = 12;
            btnDurdur.Text = "Sunucuyu Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(160, 8);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(140, 32);
            btnBaslat.TabIndex = 11;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(60, 11);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(80, 27);
            txtPort.TabIndex = 10;
            txtPort.Text = "5000";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 14);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 20);
            lblPort.TabIndex = 9;
            lblPort.Text = "Port";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 433);
            Controls.Add(lstMesajlar);
            Controls.Add(lblMesajlar);
            Controls.Add(lstIstemciler);
            Controls.Add(lblIstemciler);
            Controls.Add(lblDurum);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Name = "Form1";
            Text = "Chat Sunucusu ";
            Load += this.Form1_Load;
            Click += btnBaslat_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstMesajlar;
        private Label lblMesajlar;
        private ListBox lstIstemciler;
        private Label lblIstemciler;
        private Label lblDurum;
        private Button btnDurdur;
        private Button btnBaslat;
        private TextBox txtPort;
        private Label lblPort;
    }
}
