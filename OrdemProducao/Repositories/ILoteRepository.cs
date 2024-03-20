using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public interface ILoteRepository
    {
        Task<bool> SaveAllAsync();

        Task<SmLote> AddBatch(SmLote lote);

        Task<short?> GetLastBatch();
    }
}
