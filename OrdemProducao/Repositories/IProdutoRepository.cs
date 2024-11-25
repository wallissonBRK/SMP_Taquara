using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public interface IProdutoRepository
    {
        Task<bool> SaveAllAsync();
        Task<SmProduto> AddProduto(SmProduto produto);
        Task<List<SmProduto>> AddRange(List<SmProduto> range);
    }
}
