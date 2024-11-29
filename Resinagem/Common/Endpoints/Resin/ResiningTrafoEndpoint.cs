using Microsoft.EntityFrameworkCore;
using Resinagem.Common.ViewModels;
using Resinagem.Models;
using UsuarioLogin.Common;

namespace Resinagem.Common.Endpoints.Resin;

public class ResiningTrafoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            ResiningTrafoViewModel model) =>
        {
            var smProduct = await context.SmProdutos.Where(p => p.SmPdNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smProduct == null)
                return Results.NotFound(new { Message = "Produto não encontrado." });

            if (!(bool)smProduct.SmPdCasModulo!)
                return Results.NotFound(new { Message = "Produto não realizou o Casamento de Modulos." });

            var product = model.MapTo(smProduct);

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            await context.SaveChangesAsync();
            return Results.Ok(new { Message = "Status de Resina atualizado com sucesso." });
        })
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .WithSummary("Realiza a Resinagem do Produto.")
        .WithDescription("Este Realiza a Resinagem do Produto. Se o Produto não realizou a Resinagem, retorna 404 ou 400.");
}
