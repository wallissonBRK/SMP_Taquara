using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UsuarioLogin.Models;
using UsuarioLogin.Repositories;
using UsuarioLogin.Services;

namespace UsuarioLogin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _repository;
        private readonly string _secretKeyString;

        public UsuarioController(IUsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _secretKeyString = configuration["TokenJWT:Secret"];
        }
        

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(SmUsuario user)
        {
            try
            {
                SmUsuario smUsuario = new();

                PasswordHasher passwordHasher = new();

                var EncryptPassword = passwordHasher.HashPassword(user.SmUsSenha);

                smUsuario.SmUsUserName = user.SmUsUserName;
                smUsuario.SmUsSenha = EncryptPassword;
                smUsuario.SmUsSetor = user.SmUsSetor;
                smUsuario.SmUsCargo = user.SmUsCargo;
                smUsuario.SmUsNome = user.SmUsNome;
                smUsuario.SmUsPermissaoId = user.SmUsPermissaoId;
                smUsuario.SmUsId = user.SmUsId;

                var usuario = await _repository.AddUserCredentials(smUsuario);

                if (usuario != null)
                {
                    return Ok();
                }
                return BadRequest();
            }
            catch (MySqlException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public IActionResult LoginUser([FromBody] LoginModel loginModel)
        {
            string user = loginModel.User;
            string password = loginModel.Password;

            PasswordHasher passwordHasher = new();

            // Obtenha o hash da senha armazenado no banco de dados para este usuário
            string storedPasswordHash = _repository.GetStoredPasswordHash(user).Result;

            // Separar o hash e o salt
            var hashParts = storedPasswordHash.Split(',');
            string storedHash = hashParts[0];
            byte[] storedSalt = Convert.FromBase64String(hashParts[1]);

            // Verifique se a senha digitada pelo usuário corresponde ao hash armazenado
            bool passwordMatches = passwordHasher.VerifyPassword(password, storedHash, storedSalt);

            if (passwordMatches)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_secretKeyString);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim(ClaimTypes.Name, user),
                        // Outras reivindicações, se necessário
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);
                return Ok(new { Token = tokenString });
            }
            return BadRequest("Usuario ou senha incorreta.");
        }
    }
}
