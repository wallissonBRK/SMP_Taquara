using Microsoft.EntityFrameworkCore;
using PrinterService.Common.ViewModels;
using PrinterService.Models;
using PrinterService.Services;

namespace PrinterService.Common.Endpoints.Printer.Core;

public class PrintQRCodeEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapPost("/", async (
        string printerName,
        SerialNumberListViewModel model,
        AppDbContext context,
        IZPLPrinterService printerService,
        HttpClient httpClient) =>
    {
        const int LoteTamanho = 6;

        var formattedNumberOP = model.NumberOP.PadLeft(6, '0');

        var serialNumbers = model.ProductName switch
        {
            "NUCLEO" => await context.SmNucleos
                        .Where(x => x.SmNcNroSerie.StartsWith("N")
                                    && x.SmNcNroSerie.Contains(formattedNumberOP)
                                    && x.SmNcImpressao == false)
                        .Select(x => x.SmNcNroSerie)
                        .ToListAsync<object>(),
            "TRANSFORMADOR" => await context.SmTransformadores
                        .Where(x => x.SmTfNroSerie.StartsWith("T")
                                    && x.SmTfNroSerie.Contains(formattedNumberOP)
                                    && x.SmTfImpressao == false)
                        .Select(x => x.SmTfNroSerie)
                        .ToListAsync<object>(),
            "EPM" => await context.SmEpms
                        .Where(x => x.SmEpmNroSerie.StartsWith("E")
                                    && x.SmEpmNroSerie.Contains(formattedNumberOP)
                                    && x.SmEpmImpressao == false)
                        .Select(x => x.SmEpmNroSerie)
                        .ToListAsync<object>(),
            "PRODUTO" => await context.SmProdutos
                        .Where(x => x.SmPdNroSerie.Contains(formattedNumberOP)
                                    && x.SmPdImpressao == false)
                        .Select(x => x.SmPdNroSerie)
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
        // Garantir que serialNumbers seja uma lista de string
        var serialNumbersStringList = serialNumbers.Cast<string>().ToList();

        // Criar os lotes como uma lista de listas de string
        var lotes = serialNumbersStringList
            .Select((numero, index) => new { numero, index })
            .GroupBy(x => x.index / LoteTamanho)
            .Select(group => group.Select(x => x.numero).ToList())
            .ToList();

        // Enviar os lotes para a impressora e chamar o outro endpoint
        foreach (var lote in lotes)
        {
            // Imprimir os QR Codes
            var sucesso = await printerService.PrintQRCodeAsync(printerName, lote);
            if (!sucesso)
            {
                return Results.BadRequest("Erro ao imprimir o lote.");
            }

            // Requisição ao endpoint de atualização
            var response = await httpClient.PutAsJsonAsync("https://localhost:5109/v1/printer", new PrintedModel
            {
                ProductName = model.ProductName,
                SerialNumbers = lote,
                NroOP = model.NumberOP,
                UserId = model.UserId
            });

            if (!response.IsSuccessStatusCode)
            {
                return Results.BadRequest("Erro ao atualizar o status de impressão.");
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
