namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Dış kurum aktarım sonuçlarını, satır hatalarını ve ayrıştırılmış ara kayıtları taşıyan ortak tipler.
/// </summary>
/// <remarks>
/// DESEN: Adapter + Template Method (Destekleyici Veri Tipleri ve Satır Hatası İstisnası)
/// NEDEN: Kısmi kabul ve satır bazlı hata raporlama çıktılarının tüm adaptörlerde tek şemayla taşınmasını sağlar.
/// KULLANIM YERİ: IVeriAktarimAdapter; VeriAktarimAdapterTabani; JsonVeriAktarimAdapter; CsvVeriAktarimAdapter; KizilayCsvVeriAktarimAdapter; AfadJsonOkuyucu; BelediyeCsvOkuyucu; KizilayCsvOkuyucu; VeriAktarimServisi.HariciVeriIceAktar.
/// İLKE: DRY, SRP.
/// </remarks>
public sealed record AktarimSatirHatasi(int SatirNo, string HamVeri, string Neden);

public sealed record AktarimKaydi<T>(int SatirNo, string HamVeri, T Veri);

public sealed record AktarimSonucu<T>(
    IReadOnlyList<AktarimKaydi<T>> Kayitlar,
    IReadOnlyList<AktarimSatirHatasi> Hatalar);

public sealed record HamKayit(
    int SatirNo,
    string HamMetin,
    IReadOnlyDictionary<string, string?> Alanlar);

public sealed class VeriSatiriGecersizException : Exception
{
    public VeriSatiriGecersizException(string mesaj)
        : base(mesaj)
    {
    }
}
