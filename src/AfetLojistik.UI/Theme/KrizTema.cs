using System.Drawing;
using System.Windows.Forms;

namespace AfetLojistik.UI.Theme;

/// <summary>
/// Kriz yönetimi ve lojistik kontrol merkezi koyu renk paleti ile ortak UI bileşen stilleri.
/// </summary>
public static class KrizTema
{
    public static readonly Color ArkaPlanKoyu = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color KartYuzeyi = ColorTranslator.FromHtml("#1E293B");
    public static readonly Color KenarlikVeGirdi = ColorTranslator.FromHtml("#334155");
    public static readonly Color HoverYuzey = ColorTranslator.FromHtml("#293548");

    public static readonly Color MetinAna = ColorTranslator.FromHtml("#F8FAFC");
    public static readonly Color MetinIkincil = ColorTranslator.FromHtml("#94A3B8");

    public static readonly Color KritikKirmizi = ColorTranslator.FromHtml("#EF4444");
    public static readonly Color OncelikTuruncu = ColorTranslator.FromHtml("#F97316");
    public static readonly Color OnayYesil = ColorTranslator.FromHtml("#10B981");
    public static readonly Color VurguMavi = ColorTranslator.FromHtml("#3B82F6");

    public static readonly Font BaslikFont = new("Segoe UI", 15F, FontStyle.Bold);
    public static readonly Font AltBaslikFont = new("Segoe UI", 11F, FontStyle.Bold);
    public static readonly Font NormalFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font KucukBoldFont = new("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font KpiDegerFont = new("Segoe UI", 20F, FontStyle.Bold);

    public static void ButonStille(Button buton, Color arkaPlan, Color? yaziRengi = null)
    {
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.BackColor = arkaPlan;
        buton.ForeColor = yaziRengi ?? MetinAna;
        buton.Font = KucukBoldFont;
        buton.Cursor = Cursors.Hand;
        buton.Height = 36;
    }

    public static void GirdiStille(Control kontrol)
    {
        kontrol.BackColor = KenarlikVeGirdi;
        kontrol.ForeColor = MetinAna;
        kontrol.Font = NormalFont;
    }

    public static void TabloStille(DataGridView grid)
    {
        grid.BackgroundColor = KartYuzeyi;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = KenarlikVeGirdi;
        grid.EnableHeadersVisualStyles = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 34;

        grid.ColumnHeadersDefaultCellStyle.BackColor = ArkaPlanKoyu;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = MetinIkincil;
        grid.ColumnHeadersDefaultCellStyle.Font = KucukBoldFont;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ArkaPlanKoyu;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

        grid.DefaultCellStyle.BackColor = KartYuzeyi;
        grid.DefaultCellStyle.ForeColor = MetinAna;
        grid.DefaultCellStyle.Font = NormalFont;
        grid.DefaultCellStyle.SelectionBackColor = HoverYuzey;
        grid.DefaultCellStyle.SelectionForeColor = MetinAna;

        grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#172033");
    }

    public static Label EtiketOlustur(string metin, bool baslik = false)
    {
        return new Label
        {
            Text = metin,
            ForeColor = baslik ? MetinAna : MetinIkincil,
            Font = baslik ? AltBaslikFont : KucukBoldFont,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 4)
        };
    }
}
