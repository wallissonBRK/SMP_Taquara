using Microsoft.EntityFrameworkCore;
using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public class OrdemProducaoRepository : IOrdemProducaoRepository
    {
        private readonly OrdemProducaoContext _context;

        public OrdemProducaoRepository(OrdemProducaoContext context)
        {
            _context = context;
        }
        public async Task<SmOrdemproducao> AddOP(SmOrdemproducao op)
        {
            _context.SmOrdemproducaos.Add(op);
            await _context.SaveChangesAsync();

            return op;
        }

        public async Task<SmOrdemproducao?> GetOP(string opID)
        {
            var opEncontrada = await _context.SmOrdemproducaos.Where(op => op.SmOpNumero == opID).FirstOrDefaultAsync();

            if (opEncontrada == null)
            {
                return null;
            }
            return opEncontrada;

        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
