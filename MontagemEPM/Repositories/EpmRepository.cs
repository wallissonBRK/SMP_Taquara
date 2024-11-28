using MontagemEPM.Models;

namespace MontagemEPM.Repositories;

public class EpmRepository : IEpmRepository
{
    private readonly EpmContext _context;

    public EpmRepository(EpmContext context)
    {
        _context = context;
    }

    public Task<SmEpm?> AddEpm(SmEpm epm)
    {
        throw new NotImplementedException();
    }

    public Task<int> CheckRemainingEpm(string nroOP)
    {
        throw new NotImplementedException();
    }

    public Task<int> CheckEpm(string nroOP)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetLastNroSerieByOP(string nroOP)
    {
        throw new NotImplementedException();
    }

    public Task<SmEpm?> SearchEpm(string nroOP)
    {
        throw new NotImplementedException();
    }

    public Task<SmEpm?> UpdateNroSerieProduto(string nroOP, string NroSerieProduto)
    {
        throw new NotImplementedException();
    }
}
