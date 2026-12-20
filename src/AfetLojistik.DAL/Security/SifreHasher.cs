using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AfetLojistik.DAL.Security;

/// <summary>
/// PBKDF2-SHA256 tabanlı şifre hash'leme ve sabit zamanlı doğrulama yardımcısı.
/// </summary>
public static class SifreHasher
{
    private const string AlgoritmaEtiketi = "pbkdf2";
    private const int VarsayilanIterasyon = 100_000;
    private const int SaltBoyutu = 16;
    private const int HashBoyutu = 32;

    public static string Hashle(string sifre)
    {
        ArgumentNullException.ThrowIfNull(sifre);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltBoyutu);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(sifre),
            salt,
            VarsayilanIterasyon,
            HashAlgorithmName.SHA256,
            HashBoyutu);

        return string.Join(
            '$',
            AlgoritmaEtiketi,
            VarsayilanIterasyon.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public static bool Dogrula(string sifre, string kayitliDeger)
    {
        if (string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(kayitliDeger))
            return false;

        string[] parcalar = kayitliDeger.Split('$');
        if (parcalar.Length != 4)
            return false;

        if (!string.Equals(parcalar[0], AlgoritmaEtiketi, StringComparison.Ordinal))
            return false;

        if (!int.TryParse(parcalar[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterasyon) || iterasyon <= 0)
            return false;

        byte[] salt;
        byte[] beklenenHash;
        try
        {
            salt = Convert.FromBase64String(parcalar[2]);
            beklenenHash = Convert.FromBase64String(parcalar[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length == 0 || beklenenHash.Length == 0)
            return false;

        byte[] hesaplananHash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(sifre),
            salt,
            iterasyon,
            HashAlgorithmName.SHA256,
            beklenenHash.Length);

        return CryptographicOperations.FixedTimeEquals(hesaplananHash, beklenenHash);
    }
}
