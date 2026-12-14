using AfetLojistik.Entities.Enums;
using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Controls;

/// <summary>
/// Bağış ve Depo Stok Kabul Modülü görsel kabuğu.
/// </summary>
public class StokYonetimiControl : UserControl
{
    private TextBox _txtBarkod = null!;
    private TextBox _txtMalzemeAdi = null!;
    private TextBox _txtRafKodu = null!;
    private ComboBox _cmbKategori = null!;
    private ComboBox _cmbDepo = null!;
    private NumericUpDown _nudMiktar = null!;
    private NumericUpDown _nudBirimHacim = null!;
    private NumericUpDown _nudKritikEsik = null!;
    private DateTimePicker _dtpGirisTarihi = null!;
    private DateTimePicker _dtpSkt = null!;
    private DataGridView _dgvStok = null!;

    public StokYonetimiControl()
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

        var lblFormBaslik = KrizTema.EtiketOlustur("Yeni Stok Partisi Kabul ve Kapasite Kaydı", true);
        lblFormBaslik.Location = new Point(16, 12);

        // Satır 1
        var lblBarkod = KrizTema.EtiketOlustur("Barkod");
        lblBarkod.Location = new Point(16, 48);
        _txtBarkod = new TextBox { Location = new Point(16, 70), Width = 150, Text = "869012345001" };
        KrizTema.GirdiStille(_txtBarkod);

        var lblAd = KrizTema.EtiketOlustur("Malzeme Adı");
        lblAd.Location = new Point(182, 48);
        _txtMalzemeAdi = new TextBox { Location = new Point(182, 70), Width = 220, Text = "Acil Gıda Kumanyası" };
        KrizTema.GirdiStille(_txtMalzemeAdi);

        var lblKat = KrizTema.EtiketOlustur("Kategori");
        lblKat.Location = new Point(418, 48);
        _cmbKategori = new ComboBox { Location = new Point(418, 70), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbKategori);
        _cmbKategori.DataSource = Enum.GetValues(typeof(MalzemeKategorisi));

        var lblDepo = KrizTema.EtiketOlustur("Hedef Depo");
        lblDepo.Location = new Point(584, 48);
        _cmbDepo = new ComboBox { Location = new Point(584, 70), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbDepo);
        _cmbDepo.Items.AddRange(["Ankara Ana Lojistik", "Adana Bölge Deposu", "İstanbul Avrupa Hub"]);
        _cmbDepo.SelectedIndex = 0;

        var lblRaf = KrizTema.EtiketOlustur("Raf Kodu");
        lblRaf.Location = new Point(790, 48);
        _txtRafKodu = new TextBox { Location = new Point(790, 70), Width = 110, Text = "A-12" };
        KrizTema.GirdiStille(_txtRafKodu);

        // Satır 2
        var lblMiktar = KrizTema.EtiketOlustur("Miktar (Koli)");
        lblMiktar.Location = new Point(16, 110);
        _nudMiktar = new NumericUpDown { Location = new Point(16, 132), Width = 120, Minimum = 1, Maximum = 50000, Value = 150 };
        KrizTema.GirdiStille(_nudMiktar);

        var lblHacim = KrizTema.EtiketOlustur("Birim Hacim (m³)");
        lblHacim.Location = new Point(152, 110);
        _nudBirimHacim = new NumericUpDown { Location = new Point(152, 132), Width = 130, DecimalPlaces = 2, Increment = 0.05M, Minimum = 0.01M, Maximum = 100M, Value = 0.25M };
        KrizTema.GirdiStille(_nudBirimHacim);

        var lblEsik = KrizTema.EtiketOlustur("Kritik Eşik");
        lblEsik.Location = new Point(298, 110);
        _nudKritikEsik = new NumericUpDown { Location = new Point(298, 132), Width = 110, Minimum = 1, Maximum = 5000, Value = 50 };
        KrizTema.GirdiStille(_nudKritikEsik);

        var lblGiris = KrizTema.EtiketOlustur("Giriş Tarihi");
        lblGiris.Location = new Point(424, 110);
        _dtpGirisTarihi = new DateTimePicker { Location = new Point(424, 132), Width = 170, Format = DateTimePickerFormat.Short };
        KrizTema.GirdiStille(_dtpGirisTarihi);

        var lblSkt = KrizTema.EtiketOlustur("Son Kullanma Tarihi");
        lblSkt.Location = new Point(610, 110);
        _dtpSkt = new DateTimePicker { Location = new Point(610, 132), Width = 170, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(6) };
        KrizTema.GirdiStille(_dtpSkt);

        // Aksiyon Butonları
        var btnEkle = new Button { Text = "Parti Stok Girişi Yap", Location = new Point(16, 178), Width = 180 };
        KrizTema.ButonStille(btnEkle, KrizTema.OnayYesil);
        btnEkle.Click += BtnStokGirisi_Click;

        var btnCikisOnizle = new Button { Text = "Stok Çıkış Stratejisi Önizle", Location = new Point(210, 178), Width = 210 };
        KrizTema.ButonStille(btnCikisOnizle, KrizTema.VurguMavi);
        btnCikisOnizle.Click += BtnCikisOnizle_Click;

        var btnTemizle = new Button { Text = "Formu Temizle", Location = new Point(434, 178), Width = 140 };
        KrizTema.ButonStille(btnTemizle, KrizTema.KenarlikVeGirdi);
        btnTemizle.Click += (_, _) =>
        {
            _txtBarkod.Clear();
            _txtMalzemeAdi.Clear();
            _txtRafKodu.Clear();
        };

        formKarti.Controls.AddRange(
        [
            lblFormBaslik,
            lblBarkod, _txtBarkod, lblAd, _txtMalzemeAdi, lblKat, _cmbKategori, lblDepo, _cmbDepo, lblRaf, _txtRafKodu,
            lblMiktar, _nudMiktar, lblHacim, _nudBirimHacim, lblEsik, _nudKritikEsik, lblGiris, _dtpGirisTarihi, lblSkt, _dtpSkt,
            btnEkle, btnCikisOnizle, btnTemizle
        ]);

        var tabloKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16)
        };

        var lblListeBaslik = KrizTema.EtiketOlustur("Depo Stok Partileri", true);
        lblListeBaslik.Dock = DockStyle.Top;
        lblListeBaslik.Height = 32;

        _dgvStok = new DataGridView { Dock = DockStyle.Fill };
        KrizTema.TabloStille(_dgvStok);

        tabloKarti.Controls.Add(_dgvStok);
        tabloKarti.Controls.Add(lblListeBaslik);

        anaDuzen.Controls.Add(formKarti, 0, 0);
        anaDuzen.Controls.Add(tabloKarti, 0, 1);

        Controls.Add(anaDuzen);
    }

    private void OrnekVerileriYukle()
    {
        _dgvStok.Columns.Add("PartiId", "Parti No");
        _dgvStok.Columns.Add("Barkod", "Barkod");
        _dgvStok.Columns.Add("Malzeme", "Malzeme Adı");
        _dgvStok.Columns.Add("Kategori", "Kategori");
        _dgvStok.Columns.Add("Miktar", "Miktar");
        _dgvStok.Columns.Add("Raf", "Raf Kodu");
        _dgvStok.Columns.Add("Skt", "SKT");

        _dgvStok.Rows.Add("PRT-1088", "8690001122", "Bebek Maması (0-6 Ay)", "Gida", "45 Koli", "A-14", DateTime.Today.AddDays(4).ToShortDateString());
        _dgvStok.Rows.Add("PRT-1091", "8690003344", "İnsülin Soğuk Zincir Kiti", "Tibbi", "18 Koli", "S-01", DateTime.Today.AddDays(19).ToShortDateString());
        _dgvStok.Rows.Add("PRT-1095", "8690005566", "İçme Suyu 5L x 4", "Gida", "1.450 Koli", "B-02", DateTime.Today.AddMonths(11).ToShortDateString());
        _dgvStok.Rows.Add("PRT-1102", "8690007788", "Kışlık Aile Çadırı", "Barinma", "210 Adet", "D-04", "-");
        _dgvStok.Rows.Add("PRT-1108", "8690009900", "Termal Battaniye", "Giyim", "640 Koli", "E-09", "-");
    }

    private void BtnStokGirisi_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Stok girişi arayüz önizlemesi hazır. Gerçek kayıt ve hacim kontrolü Adım 3'te BLL Facade üzerinden yapılacaktır.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnCikisOnizle_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Kategori bazlı Strategy (FEFO / Acil Öncelik / FIFO) stok çıkış algoritması Adım 3'te BLL üzerinden çalışacaktır.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
