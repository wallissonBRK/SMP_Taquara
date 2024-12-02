using Microsoft.EntityFrameworkCore;
using PrinterService.Common.ViewModels;
using PrinterService.Models;
using PrinterService.Services;

namespace PrinterService.Common.Endpoints.Printer.Core;

public class CorePrintQRCodeEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapPost("/", async (
        string printerName,
        SerialNumberListViewModel model,
        AppDbContext context,
        IZPLPrinterService printerService) =>
    {
        const int LoteTamanho = 6;

        var formattedNumberOP = model.NumberOP.PadLeft(6, '0');

        var serialNumbers = model.PrefixProduct switch
        {
            "N" => await context.SmNucleos
                        .Where(x => x.SmNcNroSerie.StartsWith(model.PrefixProduct)
                                    && x.SmNcNroSerie.Contains(formattedNumberOP))
                        .Select(x => x.SmNcNroSerie)
                        .ToListAsync<object>(),
            "T" => await context.SmTransformadores
                .Where(x => x.SmTfNroSerie.StartsWith(model.PrefixProduct)
                            && x.SmTfNroSerie.Contains(formattedNumberOP))
                .Select(x => x.SmTfNroSerie)
                .ToListAsync<object>(),
            "E" => await context.SmEpms
                .Where(x => x.SmEpmNroSerie.StartsWith(model.PrefixProduct)
                            && x.SmEpmNroSerie.Contains(formattedNumberOP))
                .Select(x => x.SmEpmNroSerie)
                .ToListAsync<object>(),
            _ => null
        };

        if (serialNumbers == null)
        {
            return Results.BadRequest("Impressora não suportada.");
        }


        // Verificar se a lista de números de série não está vazia
        if (serialNumbers == null || serialNumbers.Count == 0)
        {
            return Results.BadRequest("Nenhum número de série fornecido.");
        }

        // Dividir os números de série em lotes de 6
        var lotes = serialNumbers
            .Select((numero, index) => new { numero, index })
            .GroupBy(x => x.index / LoteTamanho)
            .Select(group => group.Select(x => x.numero).ToList())
            .ToList();

        // Enviar os lotes para a impressora
        foreach (var lote in lotes)
        {
            var sucesso = await printerService.PrintQRCodeAsync(printerName, lote);
            if (!sucesso)
            {
                return Results.StatusCode(500);
            }
        }

        return Results.Ok("Impressões enviadas com sucesso.");
    })
    .Produces(200)
    .Produces(400)
    .Produces(401)
    .Produces(404)
    .WithSummary("Realiza a impressão do QRCode com Numero de Serie do SubProduto.")
    .WithDescription("Este Realiza a Realiza a impressão do QRCode com Numero de Serie do SubProduto, retorna 404 ou 400.");
}
