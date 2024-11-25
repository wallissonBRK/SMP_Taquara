using Resinagem.Models;

namespace Resinagem.Repositories;

public interface IResinagemRepository
{
    Task<SmResinagem?> AddResining(SmResinagem resinagem);
    Task<List<SmResinagem>> AddRange(List<SmResinagem> range);
    Task<SmResinagem?> UpdateNroSerieProduto(string nroOP, string NroSerieProduto);
    Task<SmResinagem?> SearchResining(string nroOP);
    Task<int> CheckRemainingResinings(string nroOP);
    Task<int> CheckResinings(string nroOP);
    Task<string?> GetLastNroSerieByOP(string nroOP);
}
