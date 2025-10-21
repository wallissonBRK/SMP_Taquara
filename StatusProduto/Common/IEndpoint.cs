namespace StatusProduto.Common;

public interface IEndpoint
{
    static abstract void Map(IEndpointRouteBuilder app);
}
