using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Controls;

/// <summary>
/// Ana Dashboard görünümü: 4 özet KPI kartı, güncel durum tablosu ve canlı kritik uyarı paneli.
/// </summary>
public class DashboardControl : UserControl
{
    private DataGridView _dgvOzet = null!;
    private ListBox _lstKritikUyarilar = null!;

    public DashboardControl()
    {
        Dock = DockStyle.Fill;
        BackColor = KrizTema.ArkaPlanKoyu;
        Padding = new Padding(20);
        BilesenleriOlustur();
        OrnekVerileriYukle();
    }

    private void BilesenleriOlustur()
    {
        var anaDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Üst 4 KPI Kartı
        var kpiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 14)
        };
        for (int i = 0; i < 4; i++)
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kpiPanel.Controls.Add(KpiKartiOlustur("TOPLAM STOK", "14.280 Koli", "Depo Doluluğu: %68 m³", KrizTema.VurguMavi), 0, 0);
        kpiPanel.Controls.Add(KpiKartiOlustur("KRİTİK SEVİYEDEKİ ÜRÜNLER", "4 Kalem", "Kritik eşik altında", KrizTema.KritikKirmizi), 1, 0);
        kpiPanel.Controls.Add(KpiKartiOlustur("SKT < 7 GÜN ÜRÜNLER", "3 Parti", "Acil FEFO çıkışı gerekli", KrizTema.OncelikTuruncu), 2, 0);
        kpiPanel.Controls.Add(KpiKartiOlustur("AKTİF SEVKİYATLAR", "6 Araç", "4 Yolda / 2 Hazırlanıyor", KrizTema.OnayYesil), 3, 0);

        // Alt bölüm: Sol DataGridView, Sağ Canlı Kritik Uyarılar
        var altDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        altDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        altDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        var tabloKapsayici = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 12, 0)
        };

        var lblTabloBaslik = KrizTema.EtiketOlustur("Güncel Stok ve Sevkiyat Özeti", true);
        lblTabloBaslik.Dock = DockStyle.Top;
        lblTabloBaslik.Height = 32;

        _dgvOzet = new DataGridView { Dock = DockStyle.Fill };
        KrizTema.TabloStille(_dgvOzet);

        tabloKapsayici.Controls.Add(_dgvOzet);
        tabloKapsayici.Controls.Add(lblTabloBaslik);

        var uyariKapsayici = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16)
        };

        var lblUyariBaslik = new Label
        {
            Text = "CANLI KRİTİK UYARILAR (Observer)",
            ForeColor = KrizTema.KritikKirmizi,
            Font = KrizTema.AltBaslikFont,
            Dock = DockStyle.Top,
            Height = 32
        };

        _lstKritikUyarilar = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.ArkaPlanKoyu,
            ForeColor = KrizTema.MetinAna,
            BorderStyle = BorderStyle.None,
            Font = KrizTema.NormalFont,
            ItemHeight = 28
        };

        uyariKapsayici.Controls.Add(_lstKritikUyarilar);
        uyariKapsayici.Controls.Add(lblUyariBaslik);

        altDuzen.Controls.Add(tabloKapsayici, 0, 0);
        altDuzen.Controls.Add(uyariKapsayici, 1, 0);

        anaDuzen.Controls.Add(kpiPanel, 0, 0);
        anaDuzen.Controls.Add(altDuzen, 0, 1);

        Controls.Add(anaDuzen);
    }

    private static Panel KpiKartiOlustur(string baslik, string deger, string altMetin, Color vurguRengi)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16, 12, 16, 12)
        };

        var solSerit = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = vurguRengi
        };

        var lblBaslik = new Label
        {
            Text = baslik,
            ForeColor = KrizTema.MetinIkincil,
            Font = KrizTema.KucukBoldFont,
            Location = new Point(18, 12),
            AutoSize = true
        };

        var lblDeger = new Label
        {
            Text = deger,
            ForeColor = KrizTema.MetinAna,
            Font = KrizTema.KpiDegerFont,
            Location = new Point(16, 36),
            AutoSize = true
        };

        var lblAlt = new Label
        {
            Text = altMetin,
            ForeColor = vurguRengi,
            Font = KrizTema.NormalFont,
            Location = new Point(18, 78),
            AutoSize = true
        };

        kart.Controls.AddRange([solSerit, lblBaslik, lblDeger, lblAlt]);
        return kart;
    }

    private void OrnekVerileriYukle()
    {
        _dgvOzet.Columns.Add("Kod", "Sevkiyat / Parti");
        _dgvOzet.Columns.Add("Malzeme", "Malzeme Adı");
        _dgvOzet.Columns.Add("Hedef", "Bölge / Raf");
        _dgvOzet.Columns.Add("Miktar", "Miktar");
        _dgvOzet.Columns.Add("Durum", "Durum");

        _dgvOzet.Rows.Add("SVK-2041", "Acil Tıbbi Müdahale Seti", "Hatay / Antakya", "120 Koli", "Yolda");
        _dgvOzet.Rows.Add("PRT-1088", "Bebek Maması (0-6 Ay)", "Raf A-14", "45 Koli", "SKT < 5 Gün");
        _dgvOzet.Rows.Add("SVK-2042", "Kışlık Aile Çadırı", "Adıyaman / Merkez", "80 Adet", "Hazırlanıyor");
        _dgvOzet.Rows.Add("PRT-1095", "İçme Suyu (5L x 4)", "Raf B-02", "1.450 Koli", "Uygun");
        _dgvOzet.Rows.Add("SVK-2039", "Termal Battaniye & Uyku Tulumu", "Kahramanmaraş", "310 Koli", "Teslim Edildi");

        _lstKritikUyarilar.Items.Add("[KRİTİK] İnsülin Soğuk Zincir Kiti — Stok: 18 (Eşik: 50)");
        _lstKritikUyarilar.Items.Add("[SKT < 4 GÜN] Bebek Maması Parti #1088 — Raf A-14");
        _lstKritikUyarilar.Items.Add("[KRİTİK] Steril Gazlı Bez Seti — Stok: 25 (Eşik: 100)");
        _lstKritikUyarilar.Items.Add("[SKT < 6 GÜN] UHT Süt 1L Parti #1042 — Raf C-08");
        _lstKritikUyarilar.Items.Add("[YÜKSEK] Jeneratör Yakıt Bidonu — Stok: 32 (Eşik: 40)");
    }
}
