using Microsoft.EntityFrameworkCore;
using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.Exists;

public class ExistOPEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/", static async (
            AppDbContext context,
            GenericProductViewModel model,
            IOdinCommunicationService odinCommunication) =>
        {
            var op = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var opOdin = odinCommunication.GetOPOdin(model.NroOP);

            if (opOdin == null)
                return Results.BadRequest("OP não encontrada no Odin.");

            var itemOdin = odinCommunication.GetItemOdin(model.NroOP, model.NomeProduto);
            var codModelo = itemOdin!.COD_ITEM!.Split('-')[0];
            var nroOP = model.NroOP.PadLeft(6, '0');

            var existOP = await context.SmOrdemproducaos.Where(op => op.SmOpNumero == nroOP && op.SmOpCodModelo == codModelo).FirstOrDefaultAsync();

            if (existOP == null)
                return Results.BadRequest("OP não cadastrada no banco de dados.");
            else
            {
                var PODto = new ProductionOrderDto()
                {
                    Numero = existOP.SmOpNumero,
                    CodModelo = codModelo,
                    NomeProduto = model.NomeProduto,
                    DescricaoModelo = itemOdin.DESCRICAO ?? string.Empty,
                    QuantPorLote = Convert.ToInt32(existOP.SmOpQtdPorLote),
                    QuantTotal = Convert.ToInt32(existOP.SmOpQuantidade),
                    DataCriacao = (DateTime)existOP.SmOpDataHora!
                };

                return Results.Ok(PODto);
            }
        })
        .Produces<ProductionOrderDto>(201)
        .Produces(400)
        .WithSummary("Verifica se já existe Ordem de Produção cadastrado no BD.")
        .WithDescription("Este Verifica se já existe Ordem de Produção cadastrado no BD. Se existe retorna OK, se não existir retorna 400.")
        .RequireAuthorization();
}
