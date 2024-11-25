namespace CasamentoModulos.Repositories
{
    public interface ICaboRepository
    {
        Task<string?> FindRecord (string nroSerie);
    }
}
