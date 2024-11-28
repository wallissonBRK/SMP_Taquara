using Microsoft.EntityFrameworkCore;
using UsuarioLogin.Common.Extensions;
using UsuarioLogin.Common.ViewModels;
using UsuarioLogin.Services;
using UsuarioLogin.Models;
using UsuarioLogin.Extensions;

namespace UsuarioLogin.Common.Endpoints.Login;

public class ValidateLoginEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/", async (
            AppDbContext context,
            LoginViewModel model) =>
        {
            var user = await context.SmUsuarios.FirstOrDefaultAsync(u => u.SmUsUserName == model.Usuario);

            if (user == null)
                return Results.NotFound(new { Message = "Usuário não encontrado." });

            // Obtenha o hash da senha armazenado no banco de dados para este usuário
            string storedPasswordHash = user.SmUsSenha;

            // Separar o hash e o salt
            var hashParts = storedPasswordHash.Split(',');
            string storedHash = hashParts[0];
            byte[] storedSalt = Convert.FromBase64String(hashParts[1]);

            // Verifique se a senha digitada pelo usuário corresponde ao hash armazenado
            bool passwordMatches = PasswordHasher.VerifyPassword(model.Senha, storedHash, storedSalt);

            if (passwordMatches)
            {
                var token = TokenExtensions.GenerateToken(user);
                return Results.Ok(new { Token = token });
            }
            return Results.BadRequest(new { Message = "Senha inválida." });
        })
        .Produces(200)
        .Produces(404)
        .Produces(400)
        .WithSummary("Obtem o Token de autenticação.")
        .WithDescription("Este endpoint retorna o Token de autenticação se o login for valido. Se o login não for valido, retorna 400.");
}

