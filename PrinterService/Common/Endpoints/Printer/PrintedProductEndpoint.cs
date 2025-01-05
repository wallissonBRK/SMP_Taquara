using Microsoft.EntityFrameworkCore;
using PrinterService.Common.ViewModels;
using PrinterService.Models;
using PrinterService.Services;

namespace PrinterService.Common.Endpoints.Printer;

public class PrintedProductEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapPut("/", async (
        PrintedProductViewModel model,
        AppDbContext context,
        IZPLPrinterService printerService) =>
    {
        var formattedNumberOP = model.NroOP.PadLeft(6, '0');

        // Atualizar registros com base no ProductName
        switch (model.ProductName)
        {
            case "NUCLEO":
                var nucleos = model.SerialNumbers.Cast<string>().ToList();
                await context.SmNucleos
                    .Where(x => nucleos.Contains(x.SmNcNroSerie))
                    .ForEachAsync(x =>
                    {
                        x.SmNcImpressao = true;
                        x.SmNcDataHora = DateTime.UtcNow;
                        x.SmNcMatUsuario = (short?)model.UserId; 
                    });
                break;

            case "TRANSFORMADOR":
                var transformadores = model.SerialNumbers.Cast<string>().ToList();
                await context.SmTransformadores
                    .Where(x => transformadores.Contains(x.SmTfNroSerie))
                    .ForEachAsync(x =>
                    {
                        x.SmTfImpressao = true;
                        x.SmTfDataHora = DateTime.UtcNow;
                        x.SmTfMatUsuario = (short?)model.UserId;
                    });
                break;

            case "EPM":
                var epms = model.SerialNumbers.Cast<string>().ToList();
                await context.SmEpms
                    .Where(x => epms.Contains(x.SmEpmNroSerie))
                    .ForEachAsync(x =>
                    {
                        x.SmEpmImpressao = true;
                        x.SmEpmDataHora = DateTime.UtcNow;
                        x.SmEpmMatUsuario = (short?)model.UserId;
                    });
                break;

            case "PRODUTO":
                var produtos = model.SerialNumbers.Cast<string>().ToList();
                await context.SmProdutos
                    .Where(x => produtos.Contains(x.SmPdNroSerie))
                    .ForEachAsync(x =>
                    {
                        x.SmPdImpressao = true;
                    });
                break;

            default:
                return Results.BadRequest("Produto não encontrado.");
        }


        // Salvar as alterações no banco de dados
        await context.SaveChangesAsync();

        return Results.Ok("Impressões enviadas com sucesso.");
    })
    .Produces(200)
    .Produces(400)
    .Produces(401)
    .Produces(404)
    .WithSummary("Realiza a impressão do QRCode com Numero de Serie do SubProduto.")
    .WithDescription("Este Realiza a Realiza a impressão do QRCode com Numero de Serie do SubProduto, retorna 404 ou 400.");
}