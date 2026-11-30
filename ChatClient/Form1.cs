using System.Net.Sockets;
using System.Text;

namespace ChatClient;

public partial class Form1 : Form
{
    private TcpClient? _tcp;
    private StreamWriter? _yazici;

    public Form1()
    {
        InitializeComponent();
    }

    private async void btnBaglan_Click(object sender, EventArgs e)
    {
        string kullanici = txtKullaniciAdi.Text.Trim();
        if (kullanici == "")
        {
            MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Hata");
            return;
        }

        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Lütfen geçerli bir port numarası girin.", "Hata");
            return;
        }

        btnBaglan.Enabled = false;
        lblDurum.Text = "Durum: Bağlanıyor...";

        try
        {
            var tcp = new TcpClient();
            await tcp.ConnectAsync(txtSunucuIp.Text.Trim(), port);

            _tcp = tcp;
            _yazici = new StreamWriter(tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };

            await _yazici.WriteLineAsync(kullanici);

            ArayuzuAyarla(true);
            lblDurum.Text = $"Durum: Bağlı ({kullanici})";
            MesajEkle("Sunucuya bağlanıldı.");

            _ = MesajlariDinleAsync(tcp);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message, "Bağlantı Hatası");
            BaglantiyiTemizle();
            ArayuzuAyarla(false);
            lblDurum.Text = "Durum: Bağlı değil";
        }
    }

    private async Task MesajlariDinleAsync(TcpClient tcp)
    {
        try
        {
            using var okuyucu = new StreamReader(tcp.GetStream(), Encoding.UTF8);
            string? satir;
            while ((satir = await okuyucu.ReadLineAsync()) != null)
            {
                MesajEkle(satir);
            }
        }
        catch (Exception)
        {
          
        }

        if (_tcp == tcp)
        {
            BaglantiyiTemizle();
            ArayuzuAyarla(false);
            lblDurum.Text = "Durum: Bağlı değil";
            MesajEkle("Sunucu ile bağlantı koptu.");
        }
    }
    private async void btnGonder_Click(object sender, EventArgs e)
    {
        if (_yazici == null) return;

        string mesaj = txtMesaj.Text.Trim();
        if (mesaj == "") return;

        try
        {
            await _yazici.WriteLineAsync(mesaj);
            txtMesaj.Clear();
            txtMesaj.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Mesaj gönderilemedi: " + ex.Message, "Hata");
            BaglantiyiTemizle();
            ArayuzuAyarla(false);
            lblDurum.Text = "Durum: Bağlı değil";
        }
    }

    private void btnBaglantiyiKes_Click(object sender, EventArgs e)
    {
        BaglantiyiTemizle();
        ArayuzuAyarla(false);
        lblDurum.Text = "Durum: Bağlı değil";
        MesajEkle("Bağlantı kesildi.");
    }

    private void BaglantiyiTemizle()
    {
        _yazici?.Close();
        _tcp?.Close();
        _yazici = null;
        _tcp = null;
    }

    private void ArayuzuAyarla(bool bagli)
    {
        btnBaglan.Enabled = !bagli;
        btnBaglantiyiKes.Enabled = bagli;
        btnGonder.Enabled = bagli;
        txtMesaj.Enabled = bagli;
        txtSunucuIp.Enabled = !bagli;
        txtPort.Enabled = !bagli;
        txtKullaniciAdi.Enabled = !bagli;
    }

    private void MesajEkle(string metin)
    {
        lstMesajlar.Items.Add($"[{DateTime.Now:HH:mm:ss}] {metin}");
        lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        BaglantiyiTemizle();
        base.OnFormClosing(e);
    }
}