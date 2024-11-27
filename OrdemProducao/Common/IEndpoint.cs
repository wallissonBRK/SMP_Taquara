namespace OrdemProducao.Common;

public interface IEndpoint
{
    static abstract void Map(IEndpointRouteBuilder app);
}
