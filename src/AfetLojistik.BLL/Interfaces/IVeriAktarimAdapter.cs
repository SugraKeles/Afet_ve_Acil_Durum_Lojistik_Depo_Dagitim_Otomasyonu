using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Adapter Deseni: Dış kurumlardan gelen CSV/JSON içeriğini sistem modellerine dönüştüren adaptör sözleşmesi.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Target Arayüzü)
/// NEDEN: Farklı dış kurum şemalarını (AFAD, Belediye, Kızılay) çağıran koda tek arayüz üzerinden sunar.
/// KULLANIM YERİ: VeriAktarimAdapterTabani; VeriAktarimAdapterSecici; VeriAktarimServisi.
/// İLKE: DIP, OCP.
/// </remarks>
public interface IVeriAktarimAdapter
{
    AktarimSonucu<StokPartisi> StokPartileriniDonustur(
        string icerik,
        IVeriReferansCozumleyici? cozumleyici = null);

    AktarimSonucu<YardimTalebi> TalepleriDonustur(
        string icerik,
        IVeriReferansCozumleyici? cozumleyici = null);
}
