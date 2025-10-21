using OrdemProducao.Common.Endpoints.Core;
using OrdemProducao.Common.Endpoints.EPM;
using OrdemProducao.Common.Endpoints.Exists;
using OrdemProducao.Common.Endpoints.Lot;
using OrdemProducao.Common.Endpoints.Product;
using OrdemProducao.Common.Endpoints.ProdutionOrder;
using OrdemProducao.Common.Endpoints.Trafo;

namespace OrdemProducao.Common.Extensions;

public static class EndpointExtensions
{
    public static void MapEndpoints(this WebApplication app)
    {
        var endpoints = app.MapGroup("");

        endpoints.MapGroup("/")
            .WithTags("Health Check")
            .MapGet("/", () => new { message = "OK" })
        .Produces(200)
        .WithSummary("Retorna 200 se a API está funcional.")
        .WithDescription("Este endpoint serve para verificar se a API está funcional. Se aa API estiver funcional, retorna 200.")
        .RequireAuthorization();

        endpoints.MapGroup("/v1/core")
            .WithTags("Core")
            .MapEndpoint<CreateCoreEndpoint>();

        endpoints.MapGroup("/v1/epm")
            .WithTags("EPM")
            .MapEndpoint<CreateEPMEndpoint>();

        endpoints.MapGroup("/v1/trafo")
            .WithTags("Trafo")
            .MapEndpoint<CreateTrafoEndpoint>();

        endpoints.MapGroup("/v1/product")
            .WithTags("Product")
            .MapEndpoint<CreateProductEndpoint>();

        endpoints.MapGroup("/v1/op")
            .WithTags("Production Order")
            .MapEndpoint<CreateProductionOrderEndpoint>();

        endpoints.MapGroup("/v1/op/exists")
            .WithTags("Production Order")
            .MapEndpoint<ExistOPEndpoint>();

        endpoints.MapGroup("/v1/product/exists")
            .WithTags("Product")
            .MapEndpoint<ExistProductEndpoint>();

        endpoints.MapGroup("/v1/lot")
            .WithTags("Lot")
            .MapEndpoint<CreateLotEndpoint>()
            .MapEndpoint<AddProductsLot>();
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
        where TEndpoint : IEndpoint
    {
        TEndpoint.Map(app);
        return app;
    }
}
