using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UsuarioLogin.Models;

namespace UsuarioLogin.Extensions;

public static class TokenExtensions
{
    private static readonly IConfiguration _configuration = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json")
        .Build();
    public static string GenerateToken(SmUsuario usuario)
    {
        var key = Encoding.UTF8.GetBytes(_configuration["TokenJWT:Secret"]!);
        var issuer = _configuration["TokenJWT:Issuer"];
        var audience = _configuration["TokenJWT:Audience"];
        int expireTime = Convert.ToInt32(_configuration["TokenJWT:ExpireTime"]);

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = audience,
            Issuer = issuer,
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, usuario.SmUsUserName),
            new Claim(ClaimTypes.Role, usuario.SmUsCargo),
            new Claim(ClaimTypes.NameIdentifier, usuario.SmUsId.ToString())
            ]),
            NotBefore = DateTime.Now,
            Expires = DateTime.Now.AddHours(expireTime),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return tokenString;
    }
}
