using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.ProdutionOrder;

public class CreateProductionOrderEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/Create", static async (
            AppDbContext context,
            CreateProductionOrderViewModel model,
            IOdinCommunicationService odinCommunication,
            IGenerateSerialNumberService generateSerialNumber) =>
        {
            var op = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var opOdin = odinCommunication.GetOPOdin(model.Numero);

            if (opOdin == null)
                return Results.BadRequest("OP não encontrada no Odin.");

            var itemOdin = odinCommunication.GetItemOdin(model.Numero, model.NomeProduto);

            if (itemOdin == null)
                return Results.BadRequest("Item não encontrado no Odin.");

            op.SmOpQuantidade = itemOdin.QTD_PRODUZIR;
            op.SmOpAgenteEntrega = Convert.ToInt32(opOdin.COD_AGENTE);
            op.SmOpCodModelo = itemOdin.COD_ITEM!.Split('-')[0];

            context.SmOrdemproducaos.Add(op);
            await context.SaveChangesAsync();

            return Results.Created($"/v1/op/{op}", op);
        })
        .Produces<List<SmOrdemproducao>>(201)
        .Produces(400)
        .WithSummary("Cria a Ordem de Produção.")
        .WithDescription("Este endpoint cria a Ordem de Produção. Se o formato estiver incorreto, retorna 400.")
        .RequireAuthorization();
}