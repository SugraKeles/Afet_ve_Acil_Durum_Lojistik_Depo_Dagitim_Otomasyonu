using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Strategy Deseni: Malzeme kategorisi ve aciliyet durumuna göre stok çıkış algoritması sözleşmesi.
/// </summary>
/// <remarks>
/// DESEN: Strategy (Strategy Arayüzü)
/// NEDEN: Farklı stok çıkış algoritmalarını (FEFO, FIFO, Acil Öncelik) tek sözleşme altında değiştirilebilir kılar.
/// KULLANIM YERİ: StokCikisStratejisiTabani (FefoStrategy, FifoStrategy, AcilOncelikStrategy); StokCikisStrategySecici.
/// İLKE: OCP, DIP.
/// </remarks>
public interface IStokCikisStrategy
{
    List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet);
}
