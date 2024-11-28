using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.EPM;

public class CreateEPMEndpoint : IEndpoint
{
    private static string _productName = "EPM";
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/Create", static async (
            AppDbContext context,
            ProductionOrderViewModel model,
            IOdinCommunicationService odinCommunication,
            IGenerateSerialNumberService generateSerialNumber) =>
        {
            bool generateSerialNumberError = false;
            var nroOP = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var opOdin = odinCommunication.GetOPOdin(model.NroOP);

            if (opOdin == null)
                return Results.BadRequest("OP não encontrada no Odin.");

            var itemOdin = odinCommunication.GetItemOdin(model.NroOP, _productName);

            if (itemOdin == null)
                return Results.BadRequest("Item não encontrado no Odin.");

            var serialNumbersList = generateSerialNumber.GenerateSerialNumbers(model.NroOP, 'E', (int)itemOdin.QTD_PRODUZIR!, out generateSerialNumberError);

            if (generateSerialNumberError)
                return Results.BadRequest("Erro ao gerar números de série.");

            var epmList = serialNumbersList.Select(sn => new SmEpm
            {
                SmEpmNroSerie = sn.NroSerie // Mapeia o NroSerie da classe genérica para o SmEpm
            }).ToList();

            const int batchSize = 500; // Lote de inserções
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                for (int i = 0; i < epmList.Count; i += batchSize)
                {
                    var batch = epmList.Skip(i).Take(batchSize).ToList();
                    await context.SmEpms.AddRangeAsync(batch);
                    await context.SaveChangesAsync(); // Salva os registros do lote
                }

                await transaction.CommitAsync(); // Confirma a transação
            }
            catch
            {
                await transaction.RollbackAsync(); // Reverte em caso de erro
                throw;
            }

            return Results.Created($"/v1/epm/{nroOP}", nroOP);
        })
        .Produces<List<SmEpm>>(201)
        .Produces(400)
        .WithSummary("Cria os Numeros de serie dos EPMs.")
        .WithDescription("Este endpoint cria os Numeros de serie dos EPMs. Se o formato estiver incorreto, retorna 400.")
        .RequireAuthorization();
}
