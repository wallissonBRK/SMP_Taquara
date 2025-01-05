using InspecaoFinal.Common.ViewModels;
using Microsoft.EntityFrameworkCore;
using MontagemEPM.Models;

namespace InspecaoFinal.Common.Endpoints.FinaInspect;

public class FinalnspectEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            FinalnspectViewModel model) =>
        {
            var smProduct = await context.SmProdutos.Where(p => p.SmPdNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smProduct == null)
                return Results.NotFound(new { Message = "Produto não encontrado." });

            if (smProduct.SmPdStsResina < 10)
                return Results.NotFound(new { Message = "Produto não realizou a Resinagem." });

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
        .WithSummary("Realiza a Inspeção Final do Produto.")
        .WithDescription("Este Realiza a Inspeção Final do Produto. Se não encontrar o produto, retorna 404 ou 400.");
}
