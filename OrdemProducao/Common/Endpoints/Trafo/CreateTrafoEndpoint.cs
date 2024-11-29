using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.Trafo;

public class CreateTrafoEndpoint : IEndpoint
{
    private static string _productName = "TRANSFORMADOR";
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

            var serialNumbersList = generateSerialNumber.GenerateSerialNumbers(model.NroOP, 'T', (int)itemOdin.QTD_PRODUZIR!, out generateSerialNumberError);

            if (generateSerialNumberError)
                return Results.BadRequest("Erro ao gerar números de série.");

            var trafoList = serialNumbersList.Select(sn => new SmTransformadore
            {
                SmTfNroSerie = sn.NroSerie // Mapeia o NroSerie da classe genérica para o SmEpm
            }).ToList();

            const int batchSize = 500; // Lote de inserções
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                for (int i = 0; i < trafoList.Count; i += batchSize)
                {
                    var batch = trafoList.Skip(i).Take(batchSize).ToList();
                    await context.SmTransformadores.AddRangeAsync(batch);
                    await context.SaveChangesAsync(); // Salva os registros do lote
                }

                await transaction.CommitAsync(); // Confirma a transação
            }
            catch
            {
                await transaction.RollbackAsync(); // Reverte em caso de erro
                throw;
            }

            return Results.Created($"/v1/trafo/{nroOP}", nroOP);
        })
        .Produces<List<SmTransformadore>>(201)
        .Produces(400)
        .WithSummary("Cria os Numeros de serie dos Trafos.")
        .WithDescription("Este endpoint cria os Numeros de serie dos Trafos. Se o formato estiver incorreto, retorna 400.")
        .RequireAuthorization();
}
