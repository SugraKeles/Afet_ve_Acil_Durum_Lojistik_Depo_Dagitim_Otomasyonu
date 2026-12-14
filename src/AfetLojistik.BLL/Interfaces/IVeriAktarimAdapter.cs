using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Adapter Deseni: Dış kurumlardan gelen CSV/JSON dosyalarını sistem modellerine dönüştüren adaptör sözleşmesi.
/// </summary>
public interface IVeriAktarimAdapter
{
    List<StokPartisi> VeriIceAktar(string dosyaYolu);
    List<YardimTalebi> TalepVerisiIceAktar(string dosyaYolu);
}
