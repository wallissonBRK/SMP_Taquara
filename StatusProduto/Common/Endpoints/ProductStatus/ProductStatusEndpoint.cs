using StatusProduto.Common.Service;
using StatusProduto.Models;

namespace StatusProduto.Common.Endpoints.ProductStatus;

public class ProductStatusEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapGet("/",  async (AppDbContext context, string nroSerie) =>
    {
        if (string.IsNullOrWhiteSpace(nroSerie) || nroSerie.Length < 12 || nroSerie.Length > 13)
        {
            return Results.BadRequest(new { Message = "O parâmetro 'nroSerie' deve ter entre 12 e 13 caracteres." });
        }

        var serviceDb = new ProductStatusService(context);
        var produtoRetorno = await serviceDb.ObterTipoProduto(nroSerie);

        return Results.Ok(produtoRetorno);

    })
    .Produces(200)
    .Produces(400)
    .Produces(401)
    .Produces(404)
    .WithSummary("Summary.")
    .WithDescription("Description.");
}
