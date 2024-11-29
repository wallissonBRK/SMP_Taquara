using Microsoft.EntityFrameworkCore;
using PrinterService.Common.ViewModels;
using PrinterService.Models;
using PrinterService.Services;

namespace PrinterService.Common.Endpoints.Printer; 

public class PrintQRCodeEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapPost("/", async (
        FindSerialNumberViewModel model,
        AppDbContext context,
        IZPLPrinterService printerService) =>
    {
        // Identifica o produto
        var product = SearchProduct(model.NroSerie);
        if (product == 0)
            return Results.NotFound(new { Message = "Produto não encontrado." });

        // Busca o produto no banco de dados
        object? productEntity = product switch
        {
            1 => await context.SmNucleos.FirstOrDefaultAsync(n => n.SmNcNroSerie == model.NroSerie),
            2 => await context.SmTransformadores.FirstOrDefaultAsync(t => t.SmTfNroSerie == model.NroSerie),
            3 => await context.SmEpms.FirstOrDefaultAsync(e => e.SmEpmNroSerie == model.NroSerie),
            4 => await context.SmProdutos.FirstOrDefaultAsync(p => p.SmPdNroEpm == model.NroSerie),
            _ => null
        };

        // Verifica se o produto foi encontrado
        if (productEntity == null)
            return Results.NotFound(new { Message = $"{Enum.GetName(typeof(SubProduto), product)} não encontrado." });

        // Realiza a impressão
        string serialNumber = product switch
        {
            1 => ((SmNucleo)productEntity).SmNcNroSerie,
            2 => ((SmTransformadore)productEntity).SmTfNroSerie,
            3 => ((SmEpm)productEntity).SmEpmNroSerie,
            _ => string.Empty
        };

        await printerService.PrintQRCodeAsync("ZT231", serialNumber);

        return Results.Ok<object>(new { Message = "Status de Resina atualizado com sucesso." });
    })
    .Produces(200)
    .Produces(400)
    .Produces(401)
    .Produces(404)
    .WithSummary("Realiza a impressão do QRCode com Numero de Serie do SubProduto.")
    .WithDescription("Este Realiza a Realiza a impressão do QRCode com Numero de Serie do SubProduto, retorna 404 ou 400.");

    private static int SearchProduct(string serialNumber)
    {
        var prefix = serialNumber.Substring(0, 1);

        if (Enum.TryParse(prefix, out SubProduto subProduto))
        {
            return subProduto switch
            {
                SubProduto.N => 1,
                SubProduto.T => 2,
                SubProduto.E => 3,
                SubProduto.Zero => 4, // Zero é mapeado diretamente
                _ => 0 // Caso não encontre, retorna 0
            };
        }

        return 0; // Caso falhe ao tentar fazer parse
    }

    private enum SubProduto
    {
        _ = 0, // Erro
        N = 1, // Nucleo
        T = 2, // Transformador
        E = 3,  // EPM
        Zero = 4 // Produto
    }
}
