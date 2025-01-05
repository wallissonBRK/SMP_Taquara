using UsuarioLogin.Common.ViewModels;
using UsuarioLogin.Models;
using UsuarioLogin.Services;

namespace UsuarioLogin.Common.Endpoints.Login;

public class CreateUserEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/Create", async (
            AppDbContext context,
            CreateUserViewModel model) =>
        {
            var user = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var encrypedPassword = PasswordHasher.HashPassword(user.SmUsSenha);
            user.SmUsSenha = encrypedPassword;

            context.SmUsuarios.Add(user);
            await context.SaveChangesAsync();

            return Results.Created($"/v1/login/{user.SmUsUserName}", user);
        })
        .Produces<SmUsuario>(201)
        .Produces(400)
        .WithSummary("Cria um Usuario no banco de dados.")
        .WithDescription("Este endpoint cria um novo Usuario no banco de dados. Se o formato estiver incorreto, retorna 400.");
}
