namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Dış kurum aktarımında barkod, depo adı/şehir ve kimlik doğrulamalarını tek sorguda çözen sözleşme.
/// </summary>
public interface IVeriReferansCozumleyici
{
    int? MalzemeIdBulBarkod(string barkod);
    int? DepoIdBul(string depoAdiVeyaSehir);
    bool MalzemeVarMi(int id);
    bool DepoVarMi(int id);
}
