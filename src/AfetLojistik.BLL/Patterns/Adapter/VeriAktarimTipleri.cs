namespace AfetLojistik.BLL.Patterns.Adapter;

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
