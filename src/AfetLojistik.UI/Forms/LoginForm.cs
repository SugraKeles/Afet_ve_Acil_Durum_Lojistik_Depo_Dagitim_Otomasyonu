using AfetLojistik.Entities.Enums;
using AfetLojistik.UI.Theme;

namespace AfetLojistik.UI.Forms;

/// <summary>
/// Rol tabanlı kullanıcı giriş ekranı (Adım 2 - Görsel Kabuk).
/// </summary>
public class LoginForm : Form
{
    private TextBox _txtKullaniciAdi = null!;
    private TextBox _txtSifre = null!;
    private ComboBox _cmbRol = null!;
    private Button _btnGiris = null!;

    public LoginForm()
    {
        BilesenleriOlustur();
    }

    private void BilesenleriOlustur()
    {
        Text = "Afet Lojistik Otomasyonu - Giriş";
        Size = new Size(460, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = KrizTema.ArkaPlanKoyu;
        ForeColor = KrizTema.MetinAna;

        var anaKart = new Panel
        {
            Size = new Size(370, 390),
            Location = new Point(37, 35),
            BackColor = KrizTema.KartYuzeyi,
            Padding = new Padding(24)
        };

        var ustVurgu = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = KrizTema.KritikKirmizi
        };
        anaKart.Controls.Add(ustVurgu);

        var lblBaslik = new Label
        {
            Text = "AFET LOJİSTİK MERKEZİ",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = KrizTema.MetinAna,
            Location = new Point(24, 24),
            AutoSize = true
        };

        var lblAltBaslik = new Label
        {
            Text = "Depo ve Acil Durum Dağıtım Otomasyonu",
            Font = KrizTema.NormalFont,
            ForeColor = KrizTema.MetinIkincil,
            Location = new Point(24, 54),
            AutoSize = true
        };

        var lblKullanici = new Label
        {
            Text = "Kullanıcı Adı",
            Font = KrizTema.KucukBoldFont,
            ForeColor = KrizTema.MetinIkincil,
            Location = new Point(24, 98),
            AutoSize = true
        };

        _txtKullaniciAdi = new TextBox
        {
            Location = new Point(24, 120),
            Width = 320,
            BorderStyle = BorderStyle.FixedSingle,
            Text = "koordinator.ahmet"
        };
        KrizTema.GirdiStille(_txtKullaniciAdi);

        var lblSifre = new Label
        {
            Text = "Şifre",
            Font = KrizTema.KucukBoldFont,
            ForeColor = KrizTema.MetinIkincil,
            Location = new Point(24, 162),
            AutoSize = true
        };

        _txtSifre = new TextBox
        {
            Location = new Point(24, 184),
            Width = 320,
            BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = true,
            Text = "123456"
        };
        KrizTema.GirdiStille(_txtSifre);

        var lblRol = new Label
        {
            Text = "Yetki Rolü",
            Font = KrizTema.KucukBoldFont,
            ForeColor = KrizTema.MetinIkincil,
            Location = new Point(24, 226),
            AutoSize = true
        };

        _cmbRol = new ComboBox
        {
            Location = new Point(24, 248),
            Width = 320,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        KrizTema.GirdiStille(_cmbRol);
        _cmbRol.DataSource = Enum.GetValues(typeof(KullaniciRolu));
        _cmbRol.SelectedItem = KullaniciRolu.AfetKoordinatoru;

        _btnGiris = new Button
        {
            Text = "SİSTEME GİRİŞ YAP",
            Location = new Point(24, 306),
            Width = 320,
            Height = 42
        };
        KrizTema.ButonStille(_btnGiris, KrizTema.VurguMavi);
        _btnGiris.Click += BtnGiris_Click;

        anaKart.Controls.AddRange(
        [
            lblBaslik, lblAltBaslik,
            lblKullanici, _txtKullaniciAdi,
            lblSifre, _txtSifre,
            lblRol, _cmbRol,
            _btnGiris
        ]);

        Controls.Add(anaKart);
        AcceptButton = _btnGiris;
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        // TODO: Adım 3 - BLL kimlik doğrulama servisi bağlanacak
        string kullanici = string.IsNullOrWhiteSpace(_txtKullaniciAdi.Text)
            ? "Operatör"
            : _txtKullaniciAdi.Text.Trim();
        string rol = _cmbRol.SelectedItem?.ToString() ?? nameof(KullaniciRolu.Operator);

        Hide();
        var anaEkran = new MainDashboardForm(kullanici, rol);
        anaEkran.FormClosed += (_, _) => Close();
        anaEkran.Show();
    }
}
