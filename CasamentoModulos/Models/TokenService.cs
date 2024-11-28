using System.IdentityModel.Tokens.Jwt;

namespace CasamentoModulos.Models;

public class TokenService
{
    public short GetLoginFromToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadToken(token) as JwtSecurityToken;

        // Verifica se o token foi lido corretamente e se contém a claim 'login'
        if (jsonToken?.Claims.FirstOrDefault(claim => claim.Type == "unique_name")?.Value != null)
        {
            if (short.TryParse(jsonToken.Claims.First(claim => claim.Type == "unique_name").Value, out short login))
            {
                return login;
            }
        }

        return 0; // Valor padrão caso a conversão falhe ou o login não seja encontrado
    }
}

