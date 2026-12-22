namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Dış kurum aktarımında barkod, depo adı/şehir ve kimlik doğrulamalarını tek sorguda çözen sözleşme.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Destekleyici Referans Çözümleyici Sözleşmesi)
/// NEDEN: Adaptörlerin EF Core DbContext'e doğrudan bağımlı olmadan barkod ve depo eşlemesi yapabilmesini sağlar.
/// KULLANIM YERİ: VeriReferansCozumleyici; IVeriAktarimAdapter; VeriAktarimAdapterTabani; somut adaptörler; VeriAktarimAdapterTests (sahte sınıf).
/// İLKE: DIP (birim testlerde sahte çözümleyiciyle kolayca test edilir).
/// </remarks>
public interface IVeriReferansCozumleyici
{
    int? MalzemeIdBulBarkod(string barkod);
    int? DepoIdBul(string depoAdiVeyaSehir);
    bool MalzemeVarMi(int id);
    bool DepoVarMi(int id);
}
