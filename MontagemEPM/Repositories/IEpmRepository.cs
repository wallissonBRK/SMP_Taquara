using MontagemEPM.Models;

namespace MontagemEPM.Repositories;

public interface IEpmRepository
{
    Task<SmEpm?> AddEpm(SmEpm resinagem);
    Task<SmEpm?> UpdateNroSerieProduto(string nroOP, string NroSerieProduto);
    Task<SmEpm?> SearchEpm(string nroOP);
    Task<int> CheckRemainingEpm(string nroOP);
    Task<int> CheckEpm(string nroOP);
    Task<string?> GetLastNroSerieByOP(string nroOP);
}
