using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Commom;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.Product;

public class MatchingProductEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            string nroSerie,
            AppDbContext context,
            MatchingProductViewModel model) =>
        {
            var smProduct = await context.SmProdutos.Where(p => p.SmPdNroSerie == nroSerie).FirstOrDefaultAsync();

            if (smProduct == null)
                return Results.NotFound(new { Message = "Produto não encontrado." });

            var product = model.MapTo(smProduct);

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var epm = await context.SmEpms.Where(epm => epm.SmEpmNroSerie == model.NroEPM).FirstOrDefaultAsync();

            if (epm == null)
                return Results.NotFound(new { Message = "EPM fornecido não encontrado." });

            await context.SaveChangesAsync();
            return Results.Ok(new { Message = "Produto casado com sucesso." });
        })
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .WithSummary("Realiza o Casamento de EPM com o Produto.")
        .WithDescription("Este Realiza o Casamento de EPM com o Produto. Se o Produto não for encontrado, retorna 404.");
}
