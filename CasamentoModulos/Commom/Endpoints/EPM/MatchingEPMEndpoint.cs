using CasamentoModulos.Commom.ViewModels;
using CasamentoModulos.Commom;
using CasamentoModulos.Models;
using Microsoft.EntityFrameworkCore;

namespace CasamentoModulos.Commom.Endpoints.EPM;

public class MatchingEPMEndPoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPut("/", async (
            AppDbContext context,
            MatchingModelViewModel model) =>
        {
            var epm = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var smEPM = await context.SmEpms.Where(epm => epm.SmEpmNroSerie == model.NroSerie).FirstOrDefaultAsync();

            if (smEPM == null)
                return Results.NotFound(new { Message = "EPM não encontrado." });

            if ((bool)smEPM.SmEpmCasModulo!)
                return Results.BadRequest(new { Message = $"EPM já casado com os transformadores T1: {smEPM.SmEpmNroTrafo1}, " +
                                                          $"T2: {smEPM.SmEpmNroTrafo2}, T3: {smEPM.SmEpmNroTrafo3}." });

            var trafo1 = await context.SmTransformadores.Where(t1 => t1.SmTfNroSerie == model.NroModulo1).FirstOrDefaultAsync();
            var trafo2 = await context.SmTransformadores.Where(t2 => t2.SmTfNroSerie == model.NroModulo2).FirstOrDefaultAsync();
            var trafo3 = await context.SmTransformadores.Where(t3 => t3.SmTfNroSerie == model.NroModulo3).FirstOrDefaultAsync();

            if (trafo1 == null || trafo2 == null || trafo3 == null)
                return Results.NotFound(new { Message = "Transformador fornecido não encontrado." });

            var existTrafo1 = await context.SmEpms.Where(epm => epm.SmEpmNroTrafo1 == trafo1.SmTfNroSerie).FirstOrDefaultAsync();
            var existTrafo2 = await context.SmEpms.Where(epm => epm.SmEpmNroTrafo2 == trafo2.SmTfNroSerie).FirstOrDefaultAsync();
            var existTrafo3 = await context.SmEpms.Where(epm => epm.SmEpmNroTrafo3 == trafo3.SmTfNroSerie).FirstOrDefaultAsync();

            if (existTrafo1 != null)
                return Results.BadRequest(new { Message = $"Transformador {existTrafo1.SmEpmNroTrafo1} já casado com outro EPM." });
            
            if (existTrafo2 != null)
                return Results.BadRequest(new { Message = $"Transformador {existTrafo2.SmEpmNroTrafo2} já casado com outro EPM." });

            if (existTrafo3 != null)
                return Results.BadRequest(new { Message = $"Transformador {existTrafo3.SmEpmNroTrafo3} já casado com outro EPM." });

            smEPM.SmEpmNroTrafo1 = trafo1.SmTfNroSerie;
            smEPM.SmEpmNroTrafo2 = trafo2.SmTfNroSerie;
            smEPM.SmEpmNroTrafo3 = trafo3.SmTfNroSerie;
            smEPM.SmEpmCasModulo = true;
            smEPM.SmEpmDataHoraCm = model.DataHoraCM;
            smEPM.SmEpmMatUsuarioCm = (short?)model.MatUsuarioCM;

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
