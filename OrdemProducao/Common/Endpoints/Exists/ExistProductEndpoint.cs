using Microsoft.EntityFrameworkCore;
using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;

namespace OrdemProducao.Common.Endpoints.Exists;

public class ExistProductEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/", static async (
            AppDbContext context,
            GenericProductViewModel model) =>
        {
            var product = model.MapTo();

            if (!model.IsValid)
                return Results.BadRequest(model.Notifications);

            var prefixProduct = product.NroOP.PadLeft(6, '0');

            if (product.NomeProduto.Contains("NUCLEO"))
            {
                prefixProduct = "N" + prefixProduct;
                var existProduct = await context.SmNucleos.Where(n => n.SmNcNroSerie.StartsWith(prefixProduct)).FirstOrDefaultAsync();

                if (existProduct == null)
                    return Results.BadRequest("Produto não cadastrado no banco de dados.");

                return Results.Ok(existProduct);
            }

            if (product.NomeProduto.Contains("TRANSFORMADOR"))
            {
                prefixProduct = "T" + prefixProduct;
                var existProduct = await context.SmTransformadores.Where(t => t.SmTfNroSerie.StartsWith(prefixProduct)).FirstOrDefaultAsync();

                if (existProduct == null)
                    return Results.BadRequest("Produto não cadastrado no banco de dados.");

                return Results.Ok(existProduct);
            }

            if (product.NomeProduto.Contains("EPM"))
            {
                prefixProduct = "E" + prefixProduct;
                var existProduct = await context.SmEpms.Where(e => e.SmEpmNroSerie.StartsWith(prefixProduct)).FirstOrDefaultAsync();

                if (existProduct == null)
                    return Results.BadRequest("Produto não cadastrado no banco de dados.");

                return Results.Ok(existProduct);
            }

            if (string.IsNullOrEmpty(product.NomeProduto))
            {
                var existProduct = await context.SmProdutos.Where(p => p.SmPdNroSerie.StartsWith(prefixProduct)).FirstOrDefaultAsync();

                if (existProduct == null)
                    return Results.BadRequest("Produto não cadastrado no banco de dados.");

                return Results.Ok(existProduct);
            }

            return Results.BadRequest("Produto não especificado.");
        })
        .Produces(201)
        .Produces(400)
        .WithSummary("Verifica se já existe Ordem de Produção cadastrado no BD.")
        .WithDescription("Este Verifica se já existe Ordem de Produção cadastrado no BD. Se existe retorna OK, se não existir retorna 400.")
        .RequireAuthorization();
}
