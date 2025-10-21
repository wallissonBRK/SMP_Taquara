using Microsoft.EntityFrameworkCore;
using Resinagem.Common.ViewModels;
using Resinagem.Models;

namespace Resinagem.Common.Endpoints.Resin;

public class ResiningTrafoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            ResiningTrafoViewModel model) =>
        {
            var smTrafo = await context.SmTransformadores.Where(p => p.SmTfNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smTrafo == null)
                return Results.NotFound(new { Message = "Produto não encontrado." });

            if (smTrafo.SmTfStsResin >= 10)
                return Results.BadRequest(new { Message = "Produto já realizou a Resinagem." });

            if (!(bool)smTrafo.SmTfCasModulo!)
                return Results.NotFound(new { Message = "Produto não realizou o Casamento de Modulos." });

            var product = model.MapTo(smTrafo);

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            await context.SaveChangesAsync();
            return Results.Ok(new { Message = "Status de Resina atualizado com sucesso." });
        })
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .WithSummary("Realiza a Resinagem do Transformador.")
        .WithDescription("Este Realiza a Resinagem do Transformador. Se o Transformador não realizou a Resinagem, retorna 404 ou 400.");
}
