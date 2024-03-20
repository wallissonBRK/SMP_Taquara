using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public interface IOrdemProducaoRepository
    {
        Task<bool> SaveAllAsync();

        Task<SmOrdemproducao> AddOP(SmOrdemproducao op);

        Task<SmOrdemproducao?> GetOP(string opID);
    }
}
