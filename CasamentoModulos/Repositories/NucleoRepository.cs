
using CasamentoModulos.Models;

namespace CasamentoModulos.Repositories
{
    public class NucleoRepository : INucleoRepository
    {
        private readonly CasamentoModulosContext _context;

        public NucleoRepository(CasamentoModulosContext context)
        {
            _context = context;
        }
        public Task<string?> FindRecord(string nroSerie)
        {
            var nucleos = _context.SmNucleos.FirstOrDefault(p => p.SmNcNroSerie == nroSerie);

            if (nucleos != null)
            {
                return Task.FromResult("Núcleo encontrado");
            }
            else
            {
                return null;
            }
        }
    }
}
