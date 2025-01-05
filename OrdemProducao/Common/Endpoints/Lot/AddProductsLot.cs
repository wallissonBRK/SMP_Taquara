using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OrdemProducao.Common.ViewModels;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Common.Endpoints.Lot;

public class AddProductsLot : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
=> app.MapPut("/Add", static async (
    AppDbContext context,
    AddProductsLotViewModel model) =>
{
    var loteModel = model.MapTo();

    if (!model.IsValid)
        return Results.BadRequest(model.Notifications);

    try
    {
        // Verifica o tipo de produto e processa conforme necessário
        int batchSize = model.Quantity; // Batch size
        int totalProducts = loteModel.Products.Count(); // Total number of products

        int totalBatches = totalProducts / batchSize; // Full batches
        int remainder = totalProducts % batchSize; // Remainder for the last partial batch

        if (remainder > 0)
        {
            totalBatches++; // Add an additional batch for the remainder
            Console.WriteLine($"The last batch is partial with {remainder} items.");
        }

        for (int currentBatch = 1; currentBatch <= totalBatches; currentBatch++)
        {
            var isLastBatch = (currentBatch == totalBatches && remainder > 0);
            int currentBatchSize = isLastBatch ? remainder : batchSize;

            var batch = loteModel.Products
                .Skip((currentBatch - 1) * batchSize) // Skip already processed products
                .Take(currentBatchSize) // Take the next batch of products
                .Select(product =>
                {
                    string json = product.ToString()!;
                    return DeserializeProduct(json, loteModel.ProductName);
                })
                .Where(product => product != null) // Remove nulls
                .ToList();

            foreach (var product in batch)
            {
                switch (product)
                {
                    case SmNucleo core:
                        var existCore = await context.SmNucleos
                            .Where(n => n.SmNcId == core.SmNcId)
                            .FirstOrDefaultAsync();

                        if (existCore != null)
                        {
                            existCore.SmNcNroLote = (short?)currentBatch;
                        }
                        break;

                    case SmTransformadore transformer:
                        var existTransformer = await context.SmTransformadores
                            .Where(t => t.SmTfId == transformer.SmTfId)
                            .FirstOrDefaultAsync();

                        if (existTransformer != null)
                        {
                            existTransformer.SmTfNroLote = (short?)currentBatch;
                        }
                        break;

                    case SmEpm epm:
                        var existEpm = await context.SmEpms
                            .Where(e => e.SmEpmId == epm.SmEpmId)
                            .FirstOrDefaultAsync();

                        if (existEpm != null)
                        {
                            existEpm.SmEpmNroLote = (short?)currentBatch;
                        }
                        break;

                    case SmProduto prod:
                        var existProduct = await context.SmProdutos
                            .Where(p => p.SmPdId == prod.SmPdId)
                            .FirstOrDefaultAsync();

                        if (existProduct != null)
                        {
                            existProduct.SmPdNroLote = (short?)currentBatch;
                        }
                        break;

                    default:
                        throw new NotSupportedException($"Unsupported product type: {loteModel.ProductName}");
                }
            }

            // Salva as alterações no banco de dados após o processamento do lote
            await context.SaveChangesAsync();
        }

        // Retorna a resposta indicando sucesso
        return Results.Created($"/v1/productLot/{loteModel}", loteModel);
    }
    catch (Exception ex)
    {
        // Em caso de erro, retorna uma resposta de falha
        return Results.BadRequest("Ocorreu um erro ao processar a requisição.");
    }
})
.Produces(201)
.Produces(400)
.WithSummary("Adiciona os Produtos em seus respectivos Lotes.")
.WithDescription("Este endpoint adiciona os Produtos em seus respectivos Lotes. Se o formato estiver incorreto, retorna 400.");

    private static object? DeserializeProduct(string productJson, string productType)
    {
        try
        {
            return productType switch
            {
                "NUCLEO" => JsonConvert.DeserializeObject<SmNucleo>(productJson),
                "TRANSFORMADOR" => JsonConvert.DeserializeObject<SmTransformadore>(productJson),
                "EPM" => JsonConvert.DeserializeObject<SmEpm>(productJson),
                "PRODUTO" => JsonConvert.DeserializeObject<SmProduto>(productJson),
                _ => throw new NotSupportedException($"Unsupported product type: {productType}")
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during deserialization: {ex.Message}");
            return null; // Ignore products with deserialization errors
        }
    }
}


