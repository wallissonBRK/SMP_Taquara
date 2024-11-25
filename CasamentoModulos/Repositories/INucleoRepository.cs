namespace CasamentoModulos.Repositories
{
    public interface INucleoRepository
    {
        Task<string?> FindRecord(string nroSerie);
    }
}
