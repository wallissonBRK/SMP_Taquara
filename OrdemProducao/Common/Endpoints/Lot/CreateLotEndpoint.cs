using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.Lot;

public class CreateLotEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/Create", static async (
            AppDbContext context,
            LotViewModel model,
            IOdinCommunicationService odinCommunication) =>
        {
            var lote = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var product = model.ProductName == "PRODUTO";

            lote.ProductName = product ? "EPM" : model.ProductName;

            var itemOdin = odinCommunication.GetItemOdin(lote.NroOP, lote.ProductName);

            if (itemOdin == null)
                return Results.BadRequest("Item não encontrado no Odin.");

            var numeroDeLotes = itemOdin.QTD_PRODUZIR / lote.Quantity;
            var resto = itemOdin.QTD_PRODUZIR % lote.Quantity;

            var lotes = Enumerable.Range(1, (int)(numeroDeLotes! + (resto > 0 ? 1 : 0))) // Gera os índices dos lotes
                             .Select(i => new SmLote
                             {
                                 SmLtNumero = (short?)i,
                                 SmLtQuantidade = (short?)(i == numeroDeLotes + 1 && resto > 0
                                     ? resto // Último lote com o restante
                                     : lote.Quantity),
                                 SmLtNroOp = lote.NroOP.PadLeft(6, '0'),
                                 SmLtProduto = product ? "PRODUTO" : lote.ProductName,
                                 SmLtNroLoteOdin = itemOdin.LOTE,
                                 SmLtMatUsuario = (short?)lote.MatUsuario,
                                 SmLtDataHora = lote.DataHora
                             })
                             .ToList();

            context.SmLotes.AddRange(lotes);
            await context.SaveChangesAsync();

            return Results.Created($"/v1/lote/{lotes}", lotes);
        })
        .Produces<List<SmLote>>(201)
        .Produces(400)
        .WithSummary("Cria os Lotes referente a uma OP.")
        .WithDescription("Este endpoint cria os Lotes referente a uma OP. Se o formato estiver incorreto, retorna 400.");
}
