using CasamentoModulos.Commom.Endpoints.EPM;
using CasamentoModulos.Commom.Endpoints.Product;
using CasamentoModulos.Commom.Endpoints.Trafo;

namespace CasamentoModulos.Commom.Extensions;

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

        endpoints.MapGroup("/v1/EPM")
            .WithTags("EPM")
            .RequireAuthorization()
            .MapEndpoint<MatchingEPMEndPoint>();

        endpoints.MapGroup("/v1/Product")
            .WithTags("Product")
            .RequireAuthorization()
            .MapEndpoint<MatchingProductEndpoint>();

        endpoints.MapGroup("/v1/Trafo")
            .WithTags("Trafo")
            .RequireAuthorization()
            .MapEndpoint<MatchingTrafoEndpoint>();
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
        where TEndpoint : IEndpoint
    {
        TEndpoint.Map(app);
        return app;
    }
}