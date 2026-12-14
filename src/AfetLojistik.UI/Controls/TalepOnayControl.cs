using AfetLojistik.Entities.Enums;
using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Controls;

/// <summary>
/// Saha Talep ve Kademeli Onay Merkezi görsel kabuğu.
/// </summary>
public class TalepOnayControl : UserControl
{
    private TextBox _txtBolge = null!;
    private ComboBox _cmbMalzeme = null!;
    private ComboBox _cmbAciliyet = null!;
    private NumericUpDown _nudMiktar = null!;
    private DateTimePicker _dtpTalepTarihi = null!;
    private DataGridView _dgvTalepler = null!;

    public TalepOnayControl()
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
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var formKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 14)
        };

        var lblBaslik = KrizTema.EtiketOlustur("Saha Yardım Talebi ve Kademeli Onay Yönetimi", true);
        lblBaslik.Location = new Point(16, 12);

        var lblBolge = KrizTema.EtiketOlustur("Talep Eden Afet Bölgesi");
        lblBolge.Location = new Point(16, 48);
        _txtBolge = new TextBox { Location = new Point(16, 70), Width = 200, Text = "Hatay / Defne Sahra Merkezi" };
        KrizTema.GirdiStille(_txtBolge);

        var lblMalzeme = KrizTema.EtiketOlustur("Talep Edilen Malzeme");
        lblMalzeme.Location = new Point(232, 48);
        _cmbMalzeme = new ComboBox { Location = new Point(232, 70), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbMalzeme);
        _cmbMalzeme.Items.AddRange(
        [
            "Acil Tıbbi Müdahale Seti",
            "Kışlık Aile Çadırı",
            "Bebek Maması (0-6 Ay)",
            "Termal Battaniye",
            "İçme Suyu 5L x 4"
        ]);
        _cmbMalzeme.SelectedIndex = 0;

        var lblMiktar = KrizTema.EtiketOlustur("İstenen Koli Miktarı");
        lblMiktar.Location = new Point(458, 48);
        _nudMiktar = new NumericUpDown { Location = new Point(458, 70), Width = 130, Minimum = 1, Maximum = 10000, Value = 120 };
        KrizTema.GirdiStille(_nudMiktar);

        var lblAciliyet = KrizTema.EtiketOlustur("Aciliyet Seviyesi");
        lblAciliyet.Location = new Point(604, 48);
        _cmbAciliyet = new ComboBox { Location = new Point(604, 70), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        KrizTema.GirdiStille(_cmbAciliyet);
        _cmbAciliyet.DataSource = Enum.GetValues(typeof(AciliyetSeviyesi));

        var lblTarih = KrizTema.EtiketOlustur("Talep Tarihi");
        lblTarih.Location = new Point(760, 48);
        _dtpTalepTarihi = new DateTimePicker { Location = new Point(760, 70), Width = 150, Format = DateTimePickerFormat.Short };
        KrizTema.GirdiStille(_dtpTalepTarihi);

        var btnTalepOlustur = new Button { Text = "Yeni Talep Kaydet", Location = new Point(16, 122), Width = 170 };
        KrizTema.ButonStille(btnTalepOlustur, KrizTema.VurguMavi);
        btnTalepOlustur.Click += BtnTalepIslem_Click;

        var btnOnayla = new Button { Text = "Onay Zincirine Gönder", Location = new Point(200, 122), Width = 190 };
        KrizTema.ButonStille(btnOnayla, KrizTema.OnayYesil);
        btnOnayla.Click += BtnOnayla_Click;

        var btnReddet = new Button { Text = "Talebi Reddet", Location = new Point(404, 122), Width = 150 };
        KrizTema.ButonStille(btnReddet, KrizTema.KritikKirmizi);
        btnReddet.Click += BtnReddet_Click;

        formKarti.Controls.AddRange(
        [
            lblBaslik,
            lblBolge, _txtBolge,
            lblMalzeme, _cmbMalzeme,
            lblMiktar, _nudMiktar,
            lblAciliyet, _cmbAciliyet,
            lblTarih, _dtpTalepTarihi,
            btnTalepOlustur, btnOnayla, btnReddet
        ]);

        var tabloKarti = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(16)
        };

        var lblListeBaslik = KrizTema.EtiketOlustur("Gelen Saha Talepleri ve Onay Durumları", true);
        lblListeBaslik.Dock = DockStyle.Top;
        lblListeBaslik.Height = 32;

        _dgvTalepler = new DataGridView { Dock = DockStyle.Fill };
        KrizTema.TabloStille(_dgvTalepler);

        tabloKarti.Controls.Add(_dgvTalepler);
        tabloKarti.Controls.Add(lblListeBaslik);

        anaDuzen.Controls.Add(formKarti, 0, 0);
        anaDuzen.Controls.Add(tabloKarti, 0, 1);

        Controls.Add(anaDuzen);
    }

    private void OrnekVerileriYukle()
    {
        _dgvTalepler.Columns.Add("TalepId", "Talep No");
        _dgvTalepler.Columns.Add("Bolge", "Talep Eden Bölge");
        _dgvTalepler.Columns.Add("Malzeme", "Malzeme");
        _dgvTalepler.Columns.Add("Miktar", "Miktar");
        _dgvTalepler.Columns.Add("Aciliyet", "Aciliyet");
        _dgvTalepler.Columns.Add("OnayDurum", "Onay Durumu");
        _dgvTalepler.Columns.Add("Makam", "Son Yetkili Rol");

        _dgvTalepler.Rows.Add("TLP-501", "Hatay / Defne", "Acil Tıbbi Müdahale Seti", "320 Koli", "Kritik", "Bekliyor", "AfetKoordinatoru");
        _dgvTalepler.Rows.Add("TLP-502", "Adıyaman / Gölbaşı", "Kışlık Aile Çadırı", "140 Koli", "Yuksek", "UstMakamaAktarildi", "DepoMuduru");
        _dgvTalepler.Rows.Add("TLP-503", "Kahramanmaraş / Pazarcık", "Termal Battaniye", "40 Koli", "Normal", "Onaylandi", "SahaSorumlusu");
        _dgvTalepler.Rows.Add("TLP-504", "Malatya / Doğanşehir", "Bebek Maması (0-6 Ay)", "85 Koli", "Kritik", "Onaylandi", "DepoMuduru");
    }

    private void BtnTalepIslem_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Saha talebi oluşturma işlemi Adım 3'te BLL Facade üzerinden veritabanına kaydedilecektir.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnOnayla_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Talep onay akışı Adım 3'te Chain of Responsibility (Saha Sorumlusu -> Depo Müdürü -> Afet Koordinatörü) zincirine bağlanacaktır.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnReddet_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL Facade bağlanacak
        MessageBox.Show(
            "Talep reddetme işlemi Adım 3'te BLL Facade üzerinden işlenecektir.",
            "Bilgi (Adım 2 Mockup)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
