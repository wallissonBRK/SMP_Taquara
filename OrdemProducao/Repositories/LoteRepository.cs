using Microsoft.EntityFrameworkCore;
using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public class LoteRepository : ILoteRepository
    {
        private readonly OrdemProducaoContext _context;

        public LoteRepository(OrdemProducaoContext context)
        {
            _context = context;
        }
        public async Task<SmLote> AddBatch(SmLote lote)
        {
            _context.SmLotes.Add(lote);
            await _context.SaveChangesAsync();
            return lote;
        }

        public async Task<short?> GetLastBatch()
        {
            return await _context.SmLotes.MaxAsync(l => l.SmLtNumero);
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
