using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace XoxGame;

public partial class Form1 : Form {
    private readonly Button[,] _izgaraButonlari = new Button[3, 3];
    private readonly char[,] _tahta = new char[3, 3];
    private OyunModu _gecerliMod = OyunModu.Yerel;
    private ZorlukSeviyesi _zorluk = ZorlukSeviyesi.Kolay;
    private char _aktifOyuncu = 'X';
    private char _localSembol = 'X';
    private char _bilgisayarSembol = 'O';
    private bool _oyunAktif;
    private bool _benimSirasi = true;

    private readonly System.Windows.Forms.Timer _hamleSayaci = new() { Interval = 1000 };
    private int _kalanSaniye = 10;

    private TcpListener? _dinleyici;
    private TcpClient? _istemci;
    private StreamReader? _okuyucu;
    private StreamWriter? _yazici;
    private CancellationTokenSource? _agIptalKaynak;

    public Form1() {
        InitializeComponent();
        IzgaraOlustur();
        comboMode.SelectedIndex = 0;
        comboDifficulty.SelectedIndex = 0;
        comboRole.SelectedIndex = 0;
        _hamleSayaci.Tick += SureTik;
        SureEtiketiniGuncelle();
        ZorlukGorunumunuGuncelle();
    }

    private void IzgaraOlustur() {
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                var btn = new Button {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point),
                    Tag = (r, c)
                };
                btn.Click += IzgaraButonTik;
                tableLayoutPanel1.Controls.Add(btn, c, r);
                _izgaraButonlari[r, c] = btn;
            }
        }
    }

    private void IzgaraButonTik(object? sender, EventArgs e) {
        if (!_oyunAktif) return;
        if (sender is not Button btn || btn.Tag is not ValueTuple<int, int> tuple) return;
        int r = tuple.Item1;
        int c = tuple.Item2;
        if (_tahta[r, c] != '\0') return;
        if ((_gecerliMod == OyunModu.Ag || _gecerliMod == OyunModu.Bilgisayar) && !_benimSirasi) {
            DurumYaz(_gecerliMod == OyunModu.Bilgisayar ? "AI'in sirasi" : "Sira rakipte.");
            return;
        }

        char symbol = _gecerliMod == OyunModu.Ag ? _localSembol : _aktifOyuncu;
        HamleYap(r, c, symbol, agUzerindenGonder: true);
    }

    private void HamleYap(int satir, int sutun, char sembol, bool agUzerindenGonder) {
        _tahta[satir, sutun] = sembol;
        _izgaraButonlari[satir, sutun].Text = sembol.ToString();
        _izgaraButonlari[satir, sutun].Enabled = false;

        if (agUzerindenGonder && _gecerliMod == OyunModu.Ag) {
            MesajGonder($"MOVE:{satir},{sutun}");
        }

        if (KazandiMi(sembol)) {
            OyunuBitir($"{sembol} kazandı.");
            if (_gecerliMod == OyunModu.Ag && sembol == _localSembol) {
                MesajGonder("RESULT:WIN");
            }
            else if (_gecerliMod == OyunModu.Ag && sembol != _localSembol) {
                MesajGonder("RESULT:LOSE");
            }
            return;
        }

        if (TahtaDoluMu()) {
            OyunuBitir("Berabere.");
            if (_gecerliMod == OyunModu.Ag) {
                MesajGonder("RESULT:DRAW");
            }
            return;
        }

        SiraDegistir();
    }

    private void SiraDegistir() {
        _aktifOyuncu = _aktifOyuncu == 'X' ? 'O' : 'X';
        _benimSirasi = _gecerliMod switch {
            OyunModu.Ag => _aktifOyuncu == _localSembol,
            OyunModu.Bilgisayar => _aktifOyuncu == _localSembol,
            _ => true
        };
        SayaciYenidenBaslat();
        SiraDurumunuGuncelle();

        if (_gecerliMod == OyunModu.Bilgisayar && _oyunAktif && !_benimSirasi) {
            BilgisayarHamleYap();
        }
    }

    private void BilgisayarHamleYap() {
        var hamleler = MusaitHamleleriAl();
        if (hamleler.Count == 0) return;

        (int r, int c) hamle;
        if (_zorluk == ZorlukSeviyesi.Kolay) {
            var rnd = new Random();
            hamle = hamleler[rnd.Next(hamleler.Count)];
        }
        else {
            hamle = EnIyiHamleyiBul(_bilgisayarSembol, _localSembol);
        }

        HamleYap(hamle.r, hamle.c, _bilgisayarSembol, agUzerindenGonder: false);
    }

    private (int r, int c) EnIyiHamleyiBul(char aiSembol, char insanSembol) {
        int bestScore = int.MinValue;
        (int r, int c) bestMove = (0, 0);

        foreach (var (r, c) in MusaitHamleleriAl()) {
            _tahta[r, c] = aiSembol;
            int score = Minimax(depth: 0, isMaximizing: false, aiSembol, insanSembol);
            _tahta[r, c] = '\0';
            if (score > bestScore) {
                bestScore = score;
                bestMove = (r, c);
            }
        }

        return bestMove;
    }

    private int Minimax(int depth, bool isMaximizing, char aiSembol, char insanSembol) {
        if (KazandiMi(aiSembol)) return 10 - depth;
        if (KazandiMi(insanSembol)) return depth - 10;
        if (TahtaDoluMu()) return 0;

        if (isMaximizing) {
            int best = int.MinValue;
            foreach (var (r, c) in MusaitHamleleriAl()) {
                _tahta[r, c] = aiSembol;
                best = Math.Max(best, Minimax(depth + 1, false, aiSembol, insanSembol));
                _tahta[r, c] = '\0';
            }
            return best;
        }
        else {
            int best = int.MaxValue;
            foreach (var (r, c) in MusaitHamleleriAl()) {
                _tahta[r, c] = insanSembol;
                best = Math.Min(best, Minimax(depth + 1, true, aiSembol, insanSembol));
                _tahta[r, c] = '\0';
            }
            return best;
        }
    }

    private List<(int r, int c)> MusaitHamleleriAl() {
        var list = new List<(int r, int c)>();
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                if (_tahta[r, c] == '\0') list.Add((r, c));
            }
        }
        return list;
    }

    private bool KazandiMi(char sembol) {
        for (int i = 0; i < 3; i++) {
            if (_tahta[i, 0] == sembol && _tahta[i, 1] == sembol && _tahta[i, 2] == sembol) return true;
            if (_tahta[0, i] == sembol && _tahta[1, i] == sembol && _tahta[2, i] == sembol) return true;
        }

        return (_tahta[0, 0] == sembol && _tahta[1, 1] == sembol && _tahta[2, 2] == sembol)
               || (_tahta[0, 2] == sembol && _tahta[1, 1] == sembol && _tahta[2, 0] == sembol);
    }

    private bool TahtaDoluMu() => MusaitHamleleriAl().Count == 0;

    private void YerelVeyaBilgisayarBaslat() {
        _gecerliMod = comboMode.SelectedIndex == 0 ? OyunModu.Yerel : OyunModu.Bilgisayar;
        _zorluk = comboDifficulty.SelectedIndex == 0 ? ZorlukSeviyesi.Kolay : ZorlukSeviyesi.Zor;
        _localSembol = 'X';
        _bilgisayarSembol = 'O';
        _benimSirasi = true;
        TahtayiSifirla('X');
        _oyunAktif = true;
        DurumYaz(_gecerliMod == OyunModu.Yerel ? "İki oyuncu aynı bilgisayarda." : "Bilgisayara karşı oyun başladı.");
    }

    private async void btnStart_Click(object sender, EventArgs e) {
        if (comboMode.SelectedIndex == 2) {
            await AgBaslatAsync();
        }
        else {
            YerelVeyaBilgisayarBaslat();
        }
    }

    private void TahtayiSifirla(char baslayanOyuncu) {
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                _tahta[r, c] = '\0';
                var btn = _izgaraButonlari[r, c];
                btn.Text = string.Empty;
                btn.Enabled = true;
            }
        }

        _aktifOyuncu = baslayanOyuncu;
        _benimSirasi = _gecerliMod != OyunModu.Ag || _aktifOyuncu == _localSembol;
        _oyunAktif = true;
        SayaciYenidenBaslat();
        SiraDurumunuGuncelle();
    }

    private void SiraDurumunuGuncelle() {
        string turnText = _gecerliMod switch {
            OyunModu.Ag => _benimSirasi ? "Sıra sende." : "Sıra rakipte.",
            OyunModu.Bilgisayar => _benimSirasi ? "Sıra sende." : "Bilgisayar düşünüyor...",
            _ => $"Sıra {_aktifOyuncu} oyuncusunda."
        };
        DurumYaz(turnText);
    }

    private void SayaciYenidenBaslat() {
        _kalanSaniye = 10;
        SureEtiketiniGuncelle();
        _hamleSayaci.Stop();
        if (_oyunAktif) {
            _hamleSayaci.Start();
        }
    }

    private void SureTik(object? sender, EventArgs e) {
        _kalanSaniye--;
        SureEtiketiniGuncelle();
        if (_kalanSaniye > 0) return;

        _hamleSayaci.Stop();
        if (_oyunAktif) {
            SureAsimiIsle();
        }
    }

    private void SureAsimiIsle() {
        _oyunAktif = false;
        string kaybeden = _gecerliMod == OyunModu.Ag
            ? (_benimSirasi ? "Sen" : "Rakip")
            : $"Oyuncu {_aktifOyuncu}";
        OyunuBitir($"{kaybeden} süreyi aştı, oyun bitti.");
        if (_gecerliMod == OyunModu.Ag && _benimSirasi) {
            MesajGonder("TIMEOUT");
        }
    }

    private void SureEtiketiniGuncelle() => lblTimer.Text = $"Süre: {_kalanSaniye}s";

    private void OyunuBitir(string mesaj) {
        _oyunAktif = false;
        _hamleSayaci.Stop();
        DurumYaz(mesaj);
    }

    private void DurumYaz(string text) => lblStatus.Text = text;

    private async Task AgBaslatAsync() {
        _gecerliMod = OyunModu.Ag;
        ZorlukGorunumunuGuncelle();
        _agIptalKaynak?.Cancel();
        _agIptalKaynak = new CancellationTokenSource();
        int port = int.TryParse(txtPort.Text, out var p) ? p : 5000;
        txtPort.Text = port.ToString();
        string role = comboRole.SelectedItem?.ToString() ?? "Sunucu";

        try {
            if (role == "Sunucu") {
                await SunucuBaslatAsync(port, _agIptalKaynak.Token);
            }
            else {
                await SunucuyaBaglanAsync(txtIp.Text.Trim(), port, _agIptalKaynak.Token);
            }
        }
        catch (Exception ex) {
            OyunuBitir($"Ağ hatası: {ex.Message}");
        }
    }

    private async Task SunucuBaslatAsync(int port, CancellationToken token) {
        _dinleyici?.Stop();
        _dinleyici = new TcpListener(IPAddress.Any, port);
        _dinleyici.Start();
        DurumYaz($"Sunucu açıldı, port {port}. Bağlantı bekleniyor...");
        _localSembol = 'X';

        _istemci = await _dinleyici.AcceptTcpClientAsync(token);
        AgAkimlariniHazirla(_istemci);
        DurumYaz("Istemci bağlandı. Oyun başlıyor.");
        _bilgisayarSembol = 'O';
        _benimSirasi = true;
        DinlemeDongusuBaslat(token);
        TahtayiSifirla('X');
        MesajGonder("RESET:X");
    }

    private async Task SunucuyaBaglanAsync(string ipText, int port, CancellationToken token) {
        _istemci?.Close();
        _istemci = new TcpClient();
        IPAddress ip = IPAddress.TryParse(ipText, out var parsed) ? parsed : IPAddress.Loopback;
        DurumYaz($"Sunucuya bağlanılıyor ({ip}:{port})...");
        await _istemci.ConnectAsync(ip, port, token);
        AgAkimlariniHazirla(_istemci);
        _localSembol = 'O';
        _bilgisayarSembol = 'X';
        _benimSirasi = false;
        DurumYaz("Sunucuya bağlanıldı. Rakip başlıyor.");
        DinlemeDongusuBaslat(token);
    }

    private void AgAkimlariniHazirla(TcpClient client) {
        _okuyucu = new StreamReader(client.GetStream());
        _yazici = new StreamWriter(client.GetStream()) { AutoFlush = true };
    }

    private void DinlemeDongusuBaslat(CancellationToken token) {
        Task.Run(async () => {
            try {
                while (!token.IsCancellationRequested && _okuyucu is not null) {
                    string? line = await _okuyucu.ReadLineAsync();
                    if (line == null) break;
                    AgMesajiniIsle(line);
                }
            }
            catch (Exception ex) {
                BeginInvoke(new Action(() => OyunuBitir($"Bağlantı koptu: {ex.Message}")));
            }
        }, token);
    }

    private void AgMesajiniIsle(string mesaj) {
        BeginInvoke(new Action(() => {
            if (mesaj.StartsWith("MOVE:")) {
                var parts = mesaj["MOVE:".Length..].Split(',');
                if (parts.Length == 2 && int.TryParse(parts[0], out int r) && int.TryParse(parts[1], out int c)) {
                    char sembol = _localSembol == 'X' ? 'O' : 'X';
                    if (_tahta[r, c] == '\0') {
                        HamleYap(r, c, sembol, agUzerindenGonder: false);
                    }
                }
            }
            else if (mesaj.StartsWith("RESET:")) {
                char baslayan = mesaj.Length > 6 ? mesaj[6] : 'X';
                TahtayiSifirla(baslayan);
            }
            else if (mesaj == "TIMEOUT") {
                OyunuBitir("Rakip süresi doldu. Kazandınız.");
            }
            else if (mesaj.StartsWith("RESULT:")) {
                var result = mesaj["RESULT:".Length..];
                string text = result switch {
                    "WIN" => "Rakip kazandı.",
                    "LOSE" => "Rakip kaybetti.",
                    "DRAW" => "Berabere.",
                    _ => "Oyun sonucu bildirildi."
                };
                OyunuBitir(text);
            }
        }));
    }

    private void MesajGonder(string mesaj) {
        try {
            _yazici?.WriteLine(mesaj);
        }
        catch (Exception ex) {
            OyunuBitir($"Mesaj gönderilemedi: {ex.Message}");
        }
    }

    private void btnReset_Click(object sender, EventArgs e) {
        if (_gecerliMod == OyunModu.Ag) {
            TahtayiSifirla('X');
            MesajGonder("RESET:X");
        }
        else {
            YerelVeyaBilgisayarBaslat();
        }
    }

    private void comboMode_SelectedIndexChanged(object sender, EventArgs e) {
        ZorlukGorunumunuGuncelle();
    }

    private void ZorlukGorunumunuGuncelle() {
        bool showDifficulty = comboMode.SelectedIndex == 1;
        comboDifficulty.Enabled = showDifficulty;
        labelDifficulty.Enabled = showDifficulty;
    }

    protected override void OnFormClosing(FormClosingEventArgs e) {
        base.OnFormClosing(e);
        _hamleSayaci.Stop();
        _agIptalKaynak?.Cancel();
        _dinleyici?.Stop();
        _istemci?.Close();
    }
}

public enum OyunModu {
    Yerel = 0,
    Bilgisayar = 1,
    Ag = 2
}

public enum ZorlukSeviyesi {
    Kolay = 0,
    Zor = 1
}
