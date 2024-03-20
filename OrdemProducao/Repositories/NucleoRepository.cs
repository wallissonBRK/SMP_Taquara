using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public class NucleoRepository : INucleoRepository
    {
        private readonly OrdemProducaoContext _context;

        public NucleoRepository(OrdemProducaoContext context)
        {
            _context = context;
        }

        // Metodo para adicionar um registro no banco de dados
        public async Task<SmNucleo> AddCore(SmNucleo nucleo)
        {
            _context.SmNucleos.Add(nucleo);
            await _context.SaveChangesAsync();
            return nucleo;
        }
        // Metodo para adicionar um lote de Produtos ao banco de dados
        public async Task<List<SmNucleo>> AddRange(List<SmNucleo> range)
        {
            await _context.SmNucleos.AddRangeAsync(range);
            await _context.SaveChangesAsync();
            return range;
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
