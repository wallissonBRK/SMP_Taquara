using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Commom;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.Product;

public class MatchingProductEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            MatchingModelViewModel model) =>
        {
            var product = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var smProduct = await context.SmProdutos.Where(p => p.SmPdNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smProduct == null)
                return Results.NotFound(new { Message = "Produto não encontrado." });

            if ((bool)smProduct.SmPdCasModulo!)
                return Results.BadRequest(new { Message = $"Produto já casado com o EPM {smProduct.SmPdNroEpm}." });

            var epm = await context.SmEpms.Where(epm => epm.SmEpmNroSerie == model.NroModulo1).FirstOrDefaultAsync();

            if (epm == null)
                return Results.NotFound(new { Message = "EPM fornecido não encontrado." });

            var existEpm = await context.SmProdutos.Where(p => p.SmPdNroEpm == epm.SmEpmNroSerie).FirstOrDefaultAsync();

            if (existEpm != null)
                return Results.BadRequest(new { Message = $"EPM {existEpm.SmPdNroEpm} já casado com outro produto." });

            smProduct.SmPdNroEpm = epm.SmEpmNroSerie;
            smProduct.SmPdCasModulo = true;
            smProduct.SmPdDataHoraCm = model.DataHoraCM;
            smProduct.SmPdMatUsuarioCm = (short?)model.MatUsuarioCM;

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
