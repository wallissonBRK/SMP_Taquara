using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Commom;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.EPM;

public class MatchingEPMEndPoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            string nroSerie,
            AppDbContext context,
            MatchingEPMViewModel model) =>
        {
            var smEPM = await context.SmEpms.Where(epm => epm.SmEpmNroSerie == nroSerie).FirstOrDefaultAsync();

            if (smEPM == null)
                return Results.NotFound(new { Message = "EPM não encontrado." });

            var trafo = model.MapTo(smEPM);

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var trafo1 = await context.SmTransformadores.Where(t1 => t1.SmTfNroSerie == model.NroTrafo1).FirstOrDefaultAsync();
            var trafo2 = await context.SmTransformadores.Where(t2 => t2.SmTfNroSerie == model.NroTrafo2).FirstOrDefaultAsync();
            var trafo3 = await context.SmTransformadores.Where(t3 => t3.SmTfNroSerie == model.NroTrafo3).FirstOrDefaultAsync();

            if (trafo1 == null || trafo2 == null || trafo3 == null)
                return Results.NotFound(new { Message = "Transformador fornecido não encontrado." });

            await context.SaveChangesAsync();
            return Results.Ok(new { Message = "EPM casado com sucesso." });
        })
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .WithSummary("Realiza o Casamento de nucleo com o Transformador.")
        .WithDescription("Este Realiza o Casamento de nucleo com o Transformador. Se o Transformador não for encontrado, retorna 404.");
}
