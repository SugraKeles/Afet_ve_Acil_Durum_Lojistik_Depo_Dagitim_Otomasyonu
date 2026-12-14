using AfetLojistik.BLL.Configuration;
using AfetLojistik.UI.Controls;
using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Forms;

/// <summary>
/// Sol sabit navigasyon menüsü ve sağ dinamik içerik alanına sahip ana yönetim ekranı.
/// </summary>
public class MainDashboardForm : Form
{
    private readonly string _kullaniciAdi;
    private readonly string _rolAdi;

    private Panel _pnlIcerik = null!;
    private Label _lblAktifSayfa = null!;
    private readonly List<Button> _menuButonlari = [];

    private DashboardControl? _dashboardControl;
    private StokYonetimiControl? _stokControl;
    private TalepOnayControl? _talepControl;
    private SevkiyatPlanlamaControl? _sevkiyatControl;
    private DisVeriAktarimiControl? _veriAktarimControl;

    public MainDashboardForm(string kullaniciAdi, string rolAdi)
    {
        _kullaniciAdi = kullaniciAdi;
        _rolAdi = rolAdi;
        BilesenleriOlustur();
        SayfaAc("Dashboard", () => _dashboardControl ??= new DashboardControl());
    }

    private void BilesenleriOlustur()
    {
        Text = "Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu";
        Size = new Size(1360, 820);
        MinimumSize = new Size(1150, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = KrizTema.ArkaPlanKoyu;
        ForeColor = KrizTema.MetinAna;

        // Sol Navigasyon Paneli
        var pnlSolMenu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 245,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(12)
        };

        var pnlLogo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 95,
            BackColor = KrizTema.ArkaPlanKoyu,
            Padding = new Padding(12)
        };

        var lblBrand = new Label
        {
            Text = "AFET LOJİSTİK",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = KrizTema.KritikKirmizi,
            Location = new Point(12, 14),
            AutoSize = true
        };

        var lblSubBrand = new Label
        {
            Text = "Kriz & Depo Kontrol Merkezi",
            Font = KrizTema.NormalFont,
            ForeColor = KrizTema.MetinIkincil,
            Location = new Point(12, 42),
            AutoSize = true
        };

        var lblDepoConfig = new Label
        {
            Text = $"Depo #{DepoKonfigurasyon.Instance.AktifDepoId} | SKT Eşik: {DepoKonfigurasyon.Instance.SktUyariGunEsigi} Gün",
            Font = new Font("Segoe UI", 8.2F, FontStyle.Regular),
            ForeColor = KrizTema.OnayYesil,
            Location = new Point(12, 66),
            AutoSize = true
        };

        pnlLogo.Controls.AddRange([lblBrand, lblSubBrand, lblDepoConfig]);

        var pnlMenuButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 16, 0, 0)
        };

        MenuButonuEkle(pnlMenuButonlar, "Dashboard", () => _dashboardControl ??= new DashboardControl());
        MenuButonuEkle(pnlMenuButonlar, "Stok Yönetimi", () => _stokControl ??= new StokYonetimiControl());
        MenuButonuEkle(pnlMenuButonlar, "Talep Onay Merkezi", () => _talepControl ??= new TalepOnayControl());
        MenuButonuEkle(pnlMenuButonlar, "Sevkiyat Planlama", () => _sevkiyatControl ??= new SevkiyatPlanlamaControl());
        MenuButonuEkle(pnlMenuButonlar, "Dış Veri Aktarımı", () => _veriAktarimControl ??= new DisVeriAktarimiControl());

        var btnCikis = new Button
        {
            Text = "Oturumu Kapat",
            Dock = DockStyle.Bottom,
            Height = 40
        };
        KrizTema.ButonStille(btnCikis, KrizTema.KenarlikVeGirdi, KrizTema.KritikKirmizi);
        btnCikis.Click += (_, _) => Close();

        pnlSolMenu.Controls.Add(pnlMenuButonlar);
        pnlSolMenu.Controls.Add(pnlLogo);
        pnlSolMenu.Controls.Add(btnCikis);

        // Sağ Ana Alan (Üst Header + İçerik Paneli)
        var pnlSagAna = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.ArkaPlanKoyu
        };

        var pnlUstBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(20, 0, 20, 0)
        };

        _lblAktifSayfa = new Label
        {
            Text = "Dashboard",
            Font = KrizTema.BaslikFont,
            ForeColor = KrizTema.MetinAna,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = true
        };

        var lblKullaniciBilgi = new Label
        {
            Text = $"Aktif Kullanıcı: {_kullaniciAdi}  |  Rol: {_rolAdi}",
            Font = KrizTema.KucukBoldFont,
            ForeColor = KrizTema.MetinIkincil,
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = true
        };

        pnlUstBar.Controls.Add(_lblAktifSayfa);
        pnlUstBar.Controls.Add(lblKullaniciBilgi);

        _pnlIcerik = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.ArkaPlanKoyu
        };

        pnlSagAna.Controls.Add(_pnlIcerik);
        pnlSagAna.Controls.Add(pnlUstBar);

        Controls.Add(pnlSagAna);
        Controls.Add(pnlSolMenu);
    }

    private void MenuButonuEkle(FlowLayoutPanel konteyner, string baslik, Func<UserControl> ekranOlusturucu)
    {
        var btn = new Button
        {
            Text = $"  {baslik}",
            Width = 218,
            Height = 44,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 0, 8),
            Tag = baslik
        };
        KrizTema.ButonStille(btn, KrizTema.KartYuzeyi);
        btn.Click += (_, _) => SayfaAc(baslik, ekranOlusturucu);

        _menuButonlari.Add(btn);
        konteyner.Controls.Add(btn);
    }

    private void SayfaAc(string baslik, Func<UserControl> ekranOlusturucu)
    {
        _lblAktifSayfa.Text = baslik;

        foreach (var btn in _menuButonlari)
        {
            bool aktif = string.Equals(btn.Tag?.ToString(), baslik, StringComparison.Ordinal);
            btn.BackColor = aktif ? KrizTema.VurguMavi : KrizTema.KartYuzeyi;
        }

        _pnlIcerik.Controls.Clear();
        var ekran = ekranOlusturucu();
        ekran.Dock = DockStyle.Fill;
        _pnlIcerik.Controls.Add(ekran);
    }
}
