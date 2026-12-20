using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AfetLojistik.BLL.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace AfetLojistik.API.Services;

/// <summary>
/// Doğrulanmış kullanıcı oturum bilgisinden HMAC-SHA256 imzalı JWT üretir.
/// </summary>
public class TokenUretici
{
    private readonly string _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _sureDakika;

    public TokenUretici(IConfiguration configuration)
    {
        _key = configuration["Jwt:Key"] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(_key) || _key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key yapılandırması boş olamaz ve en az 32 karakter olmalıdır.");
        }

        _issuer = configuration["Jwt:Issuer"] ?? "AfetLojistik.API";
        _audience = configuration["Jwt:Audience"] ?? "AfetLojistik.Client";
        _sureDakika = configuration.GetValue<int?>("Jwt:SureDakika") ?? 480;
    }

    public (string Token, DateTime BitisZamani) TokenOlustur(KullaniciOturumDto kullanici)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.KullaniciAdi),
            new(ClaimTypes.Role, kullanici.Rol.ToString())
        };

        if (kullanici.DepoId.HasValue)
        {
            claims.Add(new Claim("depoId", kullanici.DepoId.Value.ToString()));
        }

        var guvenlikAnahtari = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var imzaBilgisi = new SigningCredentials(guvenlikAnahtari, SecurityAlgorithms.HmacSha256);
        var bitisZamani = DateTime.UtcNow.AddMinutes(_sureDakika);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: bitisZamani,
            signingCredentials: imzaBilgisi);

        return (new JwtSecurityTokenHandler().WriteToken(token), bitisZamani);
    }
}
