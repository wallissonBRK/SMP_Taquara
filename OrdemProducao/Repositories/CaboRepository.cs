using OrdemProducao.Models;

namespace OrdemProducao.Repositories;

public class CaboRepository : ICaboRepository
{
    private readonly OrdemProducaoContext _context;

    public CaboRepository(OrdemProducaoContext context)
    {
        _context = context;
    }

    // Metodo para adicionar um registro no banco de dados
    public async Task<SmCabo> AddCabo(SmCabo cabo)
    {
        _context.SmCabos.Add(cabo);
        await _context.SaveChangesAsync();
        return cabo;
    }
    // Metodo para adicionar um lote de Produtos ao banco de dados
    public async Task<List<SmCabo>> AddRange(List<SmCabo> range)
    {
        await _context.SmCabos.AddRangeAsync(range);
        await _context.SaveChangesAsync();
        return range;
    }

    public async Task<bool> SaveAllAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
