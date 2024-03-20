using OrdemProducao.Models;

namespace OrdemProducao.Repositories;

public interface ICaboRepository
{
    Task<bool> SaveAllAsync();
    Task<SmCabo> AddCabo(SmCabo cabo);
    Task<List<SmCabo>> AddRange(List<SmCabo> range);
}
