using CasamentoModulos.Models;

namespace CasamentoModulos.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly CasamentoModulosContext _context;

        public ProdutoRepository(CasamentoModulosContext context)
        {
            _context = context;
        }

        public bool FindRecord(string nroSerie)
        {
            var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
            if (produto != null)
            {
                return (bool)produto.SmPdCasModulo;
            }
            return false;
        }

        public bool ModuleMatching(string nroSerie, string nroModulo1, string nroModulo2, string nroModulo3, short? usuario)
        {
            var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
            if (produto != null)
            {
                produto.SmPdNroModulo1 = nroModulo1;
                produto.SmPdNroModulo2 = nroModulo2;
                produto.SmPdNroModulo3 = nroModulo3;
                produto.SmPdDataHoraCm = DateTime.Now;
                produto.SmPdMatUsuarioCm = usuario;
                produto.SmPdCasModulo = true;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
