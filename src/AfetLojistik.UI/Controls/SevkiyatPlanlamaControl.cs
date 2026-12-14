using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Controls;

/// <summary>
/// Akıllı Sevkiyat ve Araç Planlama Modülü görsel kabuğu.
/// </summary>
public class SevkiyatPlanlamaControl : UserControl
{
    private ComboBox _cmbTalep = null!;
    private ComboBox _cmbKaynakDepo = null!;
    private ComboBox _cmbAracTipi = null!;
    private TextBox _txtPlaka = null!;
    private TextBox _txtHedefBolge = null!;
    private NumericUpDown _nudKapasiteM3 = null!;
    private CheckBox _chkSogukZincir = null!;
    private DateTimePicker _dtpPlanTarihi = null!;
    private DataGridView _dgvSevkiyatlar = null!;

    public SevkiyatPlanlamaControl()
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
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 235));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var formKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 14)
        };

        var lblBaslik = KrizTema.EtiketOlustur("Sevkiyat Paketi Oluşturma ve Araç Yaşam Döngüsü", true);
        lblBaslik.Location = new Point(16, 12);

        // Satır 1
        var lblTalep = KrizTema.EtiketOlustur("Onaylı Yardım Talebi");
        lblTalep.Location = new Point(16, 48);
        _cmbTalep = new ComboBox { Location = new Point(16, 70), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbTalep);
        _cmbTalep.Items.AddRange(
        [
            "TLP-503 | K.Maraş - Battaniye (40 Koli)",
            "TLP-504 | Malatya - Bebek Maması (85 Koli)",
            "TLP-501 | Hatay - Tıbbi Set (320 Koli)"
        ]);
        _cmbTalep.SelectedIndex = 0;

        var lblDepo = KrizTema.EtiketOlustur("Çıkış Deposu");
        lblDepo.Location = new Point(262, 48);
        _cmbKaynakDepo = new ComboBox { Location = new Point(262, 70), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbKaynakDepo);
        _cmbKaynakDepo.Items.AddRange(["Ankara Ana Lojistik", "Adana Bölge Deposu", "İstanbul Avrupa Hub"]);
        _cmbKaynakDepo.SelectedIndex = 1;

        var lblHedef = KrizTema.EtiketOlustur("Hedef Afet Bölgesi");
        lblHedef.Location = new Point(468, 48);
        _txtHedefBolge = new TextBox { Location = new Point(468, 70), Width = 200, Text = "Kahramanmaraş / Pazarcık" };
        KrizTema.GirdiStille(_txtHedefBolge);

        var lblPlan = KrizTema.EtiketOlustur("Planlanan Çıkış Tarihi");
        lblPlan.Location = new Point(684, 48);
        _dtpPlanTarihi = new DateTimePicker { Location = new Point(684, 70), Width = 170, Format = DateTimePickerFormat.Short };
        KrizTema.GirdiStille(_dtpPlanTarihi);

        // Satır 2
        var lblAracTip = KrizTema.EtiketOlustur("Araç Tipi");
        lblAracTip.Location = new Point(16, 110);
        _cmbAracTipi = new ComboBox { Location = new Point(16, 132), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbAracTipi);
        _cmbAracTipi.Items.AddRange(["Tır", "Kamyon", "Soğuk Hava Aracı", "Panelvan"]);
        _cmbAracTipi.SelectedIndex = 0;

        var lblPlaka = KrizTema.EtiketOlustur("Araç Plakası");
        lblPlaka.Location = new Point(212, 110);
        _txtPlaka = new TextBox { Location = new Point(212, 132), Width = 140, Text = "06 AFD 402" };
        KrizTema.GirdiStille(_txtPlaka);

        var lblKapasite = KrizTema.EtiketOlustur("Araç Hacim Kapasitesi (m³)");
        lblKapasite.Location = new Point(368, 110);
        _nudKapasiteM3 = new NumericUpDown { Location = new Point(368, 132), Width = 150, DecimalPlaces = 1, Minimum = 5, Maximum = 120, Value = 85 };
        KrizTema.GirdiStille(_nudKapasiteM3);

        _chkSogukZincir = new CheckBox
        {
            Text = "Soğuk Zincir Gerekli (+2°C / +8°C)",
            Location = new Point(540, 134),
            AutoSize = true,
            ForeColor = KrizTema.OncelikTuruncu,
            Font = KrizTema.KucukBoldFont
        };

        // Aksiyon Butonları
        var btnOlustur = new Button { Text = "Sevkiyat Paketi Oluştur", Location = new Point(16, 178), Width = 200 };
        KrizTema.ButonStille(btnOlustur, KrizTema.VurguMavi);
        btnOlustur.Click += BtnSevkiyatOlustur_Click;

        var btnYolaCikar = new Button { Text = "Aracı Yola Çıkar", Location = new Point(230, 178), Width = 165 };
        KrizTema.ButonStille(btnYolaCikar, KrizTema.OncelikTuruncu);
        btnYolaCikar.Click += BtnDurumGecis_Click;

        var btnTeslimEt = new Button { Text = "Teslim Edildi İşaretle", Location = new Point(409, 178), Width = 185 };
        KrizTema.ButonStille(btnTeslimEt, KrizTema.OnayYesil);
        btnTeslimEt.Click += BtnDurumGecis_Click;

        formKarti.Controls.AddRange(
        [
            lblBaslik,
            lblTalep, _cmbTalep, lblDepo, _cmbKaynakDepo, lblHedef, _txtHedefBolge, lblPlan, _dtpPlanTarihi,
            lblAracTip, _cmbAracTipi, lblPlaka, _txtPlaka, lblKapasite, _nudKapasiteM3, _chkSogukZincir,
            btnOlustur, btnYolaCikar, btnTeslimEt
        ]);

        var tabloKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16)
        };

        var lblListeBaslik = KrizTema.EtiketOlustur("Planlanan ve Aktif Sevkiyatlar", true);
        lblListeBaslik.Dock = DockStyle.Top;
        lblListeBaslik.Height = 32;

        _dgvSevkiyatlar = new DataGridView { Dock = DockStyle.Fill };
        KrizTema.TabloStille(_dgvSevkiyatlar);

        tabloKarti.Controls.Add(_dgvSevkiyatlar);
        tabloKarti.Controls.Add(lblListeBaslik);

        anaDuzen.Controls.Add(formKarti, 0, 0);
        anaDuzen.Controls.Add(tabloKarti, 0, 1);

        Controls.Add(anaDuzen);
    }

    private void OrnekVerileriYukle()
    {
        _dgvSevkiyatlar.Columns.Add("SevkiyatId", "Sevkiyat No");
        _dgvSevkiyatlar.Columns.Add("TalepNo", "Talep No");
        _dgvSevkiyatlar.Columns.Add("AracTip", "Araç Tipi");
        _dgvSevkiyatlar.Columns.Add("Plaka", "Plaka");
        _dgvSevkiyatlar.Columns.Add("Durum", "Durum (State)");
        _dgvSevkiyatlar.Columns.Add("Tarih", "Oluşturma Tarihi");

        _dgvSevkiyatlar.Rows.Add("SVK-2041", "TLP-501", "Soğuk Hava Aracı", "06 AFD 118", "Yolda", DateTime.Today.ToShortDateString());
        _dgvSevkiyatlar.Rows.Add("SVK-2042", "TLP-502", "Tır", "01 KZL 904", "Hazirlaniyor", DateTime.Today.ToShortDateString());
        _dgvSevkiyatlar.Rows.Add("SVK-2039", "TLP-498", "Kamyon", "34 BLD 312", "TeslimEdildi", DateTime.Today.AddDays(-1).ToShortDateString());
        _dgvSevkiyatlar.Rows.Add("SVK-2038", "TLP-495", "Panelvan", "44 AFD 077", "TeslimEdildi", DateTime.Today.AddDays(-2).ToShortDateString());
    }

    private void BtnSevkiyatOlustur_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Sevkiyat paketi oluşturma işlemi Adım 3'te Builder + Facade desenleri üzerinden stok ve kapasite doğrulamasıyla çalışacaktır.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnDurumGecis_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Sevkiyat yaşam döngüsü geçişleri (Hazırlanıyor -> Yolda -> Teslim Edildi) Adım 3'te State deseni üzerinden yürütülecektir.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
