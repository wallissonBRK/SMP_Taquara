using CasamentoModulos.Commom;
using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.Trafo;

public class MatchingTrafoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            MatchingModelViewModel model) =>
        {
            var trafo = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var smTrafo = await context.SmTransformadores.Where(t => t.SmTfNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smTrafo == null)
                return Results.NotFound(new { Message = "Transformador não encontrado." });

            if ((bool)smTrafo.SmTfCasModulo!)
                return Results.BadRequest(new { Message = $"Transformador já casado com o núcleo {smTrafo.SmTfNroNucleo}." });

            var core = await context.SmNucleos.Where(n => n.SmNcNroSerie == model.NroModulo1).FirstOrDefaultAsync();

            if (core == null)
                return Results.NotFound(new { Message = "Nucleo fornecido não encontrado." });

            var existCore = await context.SmTransformadores.Where(t => t.SmTfNroNucleo == core.SmNcNroSerie).FirstOrDefaultAsync();

            if (existCore != null)
                return Results.BadRequest(new { Message = "Nucleo já casado com outro transformador." });

            smTrafo.SmTfNroNucleo = core.SmNcNroSerie;
            smTrafo.SmTfCasModulo = true;
            smTrafo.SmTfDataHoraCm = model.DataHoraCM;
            smTrafo.SmTfMatUsuarioCm = (short?)model.MatUsuarioCM;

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
