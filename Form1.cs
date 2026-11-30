using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ChatServer;

public class BagliIstemci
{
    public TcpClient Baglanti { get; }
    public StreamWriter Yazici { get; }
    public string KullaniciAdi { get; set; } = "";
    public string Adres { get; }
    public DateTime BaglanmaZamani { get; } = DateTime.Now;

    public BagliIstemci(TcpClient baglanti)
    {
        Baglanti = baglanti;
        Yazici = new StreamWriter(baglanti.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };
        Adres = baglanti.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";
    }

    public override string ToString()
    {
        return $"{KullaniciAdi} - {Adres} ({BaglanmaZamani:HH:mm:ss})";
    }
}

public partial class Form1 : Form
{
    private TcpListener? _listener;
    private bool _calisiyor = false;
    private readonly List<BagliIstemci> _istemciler = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
    }

    private async void btnBaslat_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Lütfen 1 ile 65535 arasında geçerli bir port numarası girin.", "Hata");
            return;
        }

        TcpListener listener;
        try
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata");
            return;
        }

        _listener = listener;
        _calisiyor = true;

        lblDurum.Text = $"Durum: Sunucu çalışıyor (Port {port})";
        btnBaslat.Enabled = false;
        txtPort.Enabled = false;
        btnDurdur.Enabled = true;
        MesajEkle("Sunucu başlatıldı.");

        while (_calisiyor)
        {
            try
            {
                TcpClient tcp = await listener.AcceptTcpClientAsync();
                var istemci = new BagliIstemci(tcp);
                _ = IstemciyiYonetAsync(istemci);
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException)
            {
                break;
            }
        }
    }

    private async Task IstemciyiYonetAsync(BagliIstemci istemci)
    {
        try
        {
            using var okuyucu = new StreamReader(istemci.Baglanti.GetStream(), Encoding.UTF8);

            string? ilkSatir = await okuyucu.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(ilkSatir))
            {
                return;
            }

            istemci.KullaniciAdi = ilkSatir.Trim();
            _istemciler.Add(istemci);
            lstIstemciler.Items.Add(istemci);
            MesajEkle($"{istemci.KullaniciAdi} bağlandı.");
            await HerkeseGonderAsync($"* {istemci.KullaniciAdi} sohbete katıldı.");

            string? satir;
            while ((satir = await okuyucu.ReadLineAsync()) != null)
            {
                MesajEkle($"{istemci.KullaniciAdi}: {satir}");
                await HerkeseGonderAsync($"{istemci.KullaniciAdi}: {satir}");
            }
        }
        catch (Exception)
        {
        }
        finally
        {
            if (_istemciler.Remove(istemci))
            {
                lstIstemciler.Items.Remove(istemci);
                MesajEkle($"{istemci.KullaniciAdi} ayrıldı.");
                await HerkeseGonderAsync($"* {istemci.KullaniciAdi} sohbetten ayrıldı.");
            }
            istemci.Baglanti.Close();
        }
    }

    private async Task HerkeseGonderAsync(string mesaj)
    {
        foreach (BagliIstemci istemci in _istemciler.ToList())
        {
            try
            {
                await istemci.Yazici.WriteLineAsync(mesaj);
            }
            catch (Exception)
            {
            }
        }
    }

    private void btnDurdur_Click(object sender, EventArgs e)
    {
        SunucuyuDurdur();
    }

    private void SunucuyuDurdur()
    {
        if (!_calisiyor) return;

        _calisiyor = false;
        _listener?.Stop();

        foreach (BagliIstemci istemci in _istemciler.ToList())
        {
            istemci.Baglanti.Close();
        }
        _istemciler.Clear();
        lstIstemciler.Items.Clear();

        lblDurum.Text = "Durum: Sunucu Kapalı";
        btnBaslat.Enabled = true;
        txtPort.Enabled = true;
        btnDurdur.Enabled = false;
        MesajEkle("Sunucu durduruldu.");
    }

    private void MesajEkle(string metin)
    {
        lstMesajlar.Items.Add($"[{DateTime.Now:HH:mm:ss}] {metin}");
        lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        SunucuyuDurdur();
        base.OnFormClosing(e);
    }
}