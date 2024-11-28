using CasamentoModulos.Models;

namespace CasamentoModulos.Repositories
{
    public interface IProdutoRepository
    {
        bool ModuleMatching(string nroSerie, string nroModulo1, string nroModulo2, string nroModulo3, short? usuario);
        bool FindRecord(string nroSerie);
    }
}
