using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Controls;

/// <summary>
/// Dış Kurum Veri Aktarımı (AFAD, Kızılay, Belediyeler CSV/JSON) görsel kabuğu.
/// </summary>
public class DisVeriAktarimiControl : UserControl
{
    private ComboBox _cmbKurum = null!;
    private ComboBox _cmbVeriTuru = null!;
    private TextBox _txtDosyaYolu = null!;
    private DateTimePicker _dtpAktarimTarihi = null!;
    private DataGridView _dgvOnizleme = null!;

    public DisVeriAktarimiControl()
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
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var formKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 14)
        };

        var lblBaslik = KrizTema.EtiketOlustur("Dış Kurum Veri Aktarımı (Adapter - CSV / JSON)", true);
        lblBaslik.Location = new Point(16, 12);

        var lblKurum = KrizTema.EtiketOlustur("Kaynak Kurum & Format");
        lblKurum.Location = new Point(16, 48);
        _cmbKurum = new ComboBox { Location = new Point(16, 70), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbKurum);
        _cmbKurum.Items.AddRange(["AFAD (JSON Şeması)", "Türk Kızılay (CSV Şeması)", "Belediye Lojistik (CSV)"]);
        _cmbKurum.SelectedIndex = 0;

        var lblTur = KrizTema.EtiketOlustur("Aktarılacak Veri Türü");
        lblTur.Location = new Point(242, 48);
        _cmbVeriTuru = new ComboBox { Location = new Point(242, 70), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbVeriTuru);
        _cmbVeriTuru.Items.AddRange(["Stok Partileri", "Saha Yardım Talepleri"]);
        _cmbVeriTuru.SelectedIndex = 0;

        var lblDosya = KrizTema.EtiketOlustur("Kaynak Dosya Yolu");
        lblDosya.Location = new Point(433, 48);
        _txtDosyaYolu = new TextBox { Location = new Point(433, 70), Width = 290, Text = @"C:\Veri\afad_stok_partileri.json" };
        KrizTema.GirdiStille(_txtDosyaYolu);

        var btnDosyaSec = new Button { Text = "Dosya Seç...", Location = new Point(732, 68), Width = 110, Height = 30 };
        KrizTema.ButonStille(btnDosyaSec, KrizTema.KenarlikVeGirdi);
        btnDosyaSec.Click += BtnDosyaSec_Click;

        var lblTarih = KrizTema.EtiketOlustur("Aktarım Tarihi");
        lblTarih.Location = new Point(856, 48);
        _dtpAktarimTarihi = new DateTimePicker { Location = new Point(856, 70), Width = 140, Format = DateTimePickerFormat.Short };
        KrizTema.GirdiStille(_dtpAktarimTarihi);

        var btnAktar = new Button { Text = "Verileri Dönüştür & İçe Aktar", Location = new Point(16, 124), Width = 240 };
        KrizTema.ButonStille(btnAktar, KrizTema.OnayYesil);
        btnAktar.Click += BtnIceAktar_Click;

        var btnDogrula = new Button { Text = "Şema Önizlemesi Yenile", Location = new Point(270, 124), Width = 190 };
        KrizTema.ButonStille(btnDogrula, KrizTema.VurguMavi);
        btnDogrula.Click += BtnIceAktar_Click;

        formKarti.Controls.AddRange(
        [
            lblBaslik,
            lblKurum, _cmbKurum,
            lblTur, _cmbVeriTuru,
            lblDosya, _txtDosyaYolu, btnDosyaSec,
            lblTarih, _dtpAktarimTarihi,
            btnAktar, btnDogrula
        ]);

        var tabloKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16)
        };

        var lblListeBaslik = KrizTema.EtiketOlustur("Dönüştürülen Kayıt Önizlemesi", true);
        lblListeBaslik.Dock = DockStyle.Top;
        lblListeBaslik.Height = 32;

        _dgvOnizleme = new DataGridView { Dock = DockStyle.Fill };
        KrizTema.TabloStille(_dgvOnizleme);

        tabloKarti.Controls.Add(_dgvOnizleme);
        tabloKarti.Controls.Add(lblListeBaslik);

        anaDuzen.Controls.Add(formKarti, 0, 0);
        anaDuzen.Controls.Add(tabloKarti, 0, 1);

        Controls.Add(anaDuzen);
    }

    private void OrnekVerileriYukle()
    {
        _dgvOnizleme.Columns.Add("Kaynak", "Dış Kurum");
        _dgvOnizleme.Columns.Add("Kod", "Kaynak Referans");
        _dgvOnizleme.Columns.Add("Malzeme", "Eşleşen Malzeme");
        _dgvOnizleme.Columns.Add("Miktar", "Miktar");
        _dgvOnizleme.Columns.Add("Skt", "SKT");
        _dgvOnizleme.Columns.Add("Durum", "Şema Uyumu");

        _dgvOnizleme.Rows.Add("AFAD (JSON)", "AFD-9921", "Jeneratör (5 kVA)", "24 Adet", "-", "Uyumlu");
        _dgvOnizleme.Rows.Add("Türk Kızılay (CSV)", "KZL-4410", "Kuru Bakliyat Paketi", "500 Koli", DateTime.Today.AddMonths(9).ToShortDateString(), "Uyumlu");
        _dgvOnizleme.Rows.Add("Belediye (CSV)", "BLD-1208", "Hijyen Seti", "320 Koli", DateTime.Today.AddMonths(18).ToShortDateString(), "Uyumlu");
    }

    private void BtnDosyaSec_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Dış Kurum Veri Dosyası Seç",
            Filter = "Veri Dosyaları (*.csv;*.json)|*.csv;*.json|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _txtDosyaYolu.Text = dialog.FileName;
        }
    }

    private void BtnIceAktar_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Dış kurum veri dönüşümü ve içe aktarma Adım 3'te IVeriAktarimAdapter (Adapter Deseni) ve BLL Facade üzerinden gerçekleştirilecektir.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
