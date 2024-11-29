using CasamentoModulos.Commom;
using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.Trafo;

public class MatchingTrafoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            string nroSerie,
            AppDbContext context,
            MatchingTrafoViewModel model) =>
        {
            var smTrafo = await context.SmTransformadores.Where(t => t.SmTfNroSerie == nroSerie).FirstOrDefaultAsync();

            if (smTrafo == null)
                return Results.NotFound(new { Message = "Transformador não encontrado." });

            var trafo = model.MapTo(smTrafo);

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var core = await context.SmNucleos.Where(n => n.SmNcNroSerie == model.NroNucleo).FirstOrDefaultAsync();

            if (core == null)
                return Results.NotFound(new { Message = "Nucleo fornecido não encontrado." });

            await context.SaveChangesAsync();
            return Results.Ok(new { Message = "Transformador casado com sucesso." });
        })
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .WithSummary("Realiza o Casamento de nucleo com o Transformador.")
        .WithDescription("Este Realiza o Casamento de nucleo com o Transformador. Se o Transformador não for encontrado, retorna 404.");
}
