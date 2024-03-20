using OrdemProducao.Models;

namespace OrdemProducao.Repositories;

public interface INucleoRepository
{
    Task<bool> SaveAllAsync();
    Task<SmNucleo> AddCore(SmNucleo nucleo);
    Task<List<SmNucleo>> AddRange(List<SmNucleo> range);
}
