using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Strategy Deseni: Malzeme kategorisi ve aciliyet durumuna göre stok çıkış algoritması sözleşmesi.
/// </summary>
public interface IStokCikisStrategy
{
    List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet);
}
