
using CasamentoModulos.Models;

namespace CasamentoModulos.Repositories
{
    public class CaboRepository : ICaboRepository
    {
        private readonly CasamentoModulosContext _context;

        public CaboRepository(CasamentoModulosContext context)
        {
            _context = context;
        }
        public Task<string?> FindRecord(string nroSerie)
        {
            var cabos = _context.SmCabos.FirstOrDefault(p => p.SmCbNroSerie == nroSerie);

            if (cabos != null)
            {
                return Task.FromResult("Cabo encontrado");
            }
            else
            {
                return null;
            }
        }
    }
}
