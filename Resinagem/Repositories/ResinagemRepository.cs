using Microsoft.EntityFrameworkCore;
using Resinagem.Models;

namespace Resinagem.Repositories;

public class ResinagemRepository : IResinagemRepository
{
    private readonly ResinagemContext _context;

    public ResinagemRepository(ResinagemContext context)
    {
        _context = context;
    }

    public async Task<List<SmResinagem>> AddRange(List<SmResinagem> range)
    {
        // Adicionar os registros em lote
        await _context.SmResinagems.AddRangeAsync(range);

        // Salvar as alterações no banco de dados
        await _context.SaveChangesAsync();

        return range;
    }

    public async Task<SmResinagem?> AddResining(SmResinagem resinagem)
    {
        var nroSerie = resinagem.SmReNroSerie;

        var search = await _context.SmResinagems
            .Where(r => r.SmReNroSerie.StartsWith(nroSerie))
            .FirstOrDefaultAsync();

        if (search == null)
        {
            _context.SmResinagems.Add(resinagem);
            await _context.SaveChangesAsync();
            return resinagem;
        }
        return null; 
    }

    public async Task<int> CheckRemainingResinings(string nroOP)
    {
        var remainingResinings = await _context.SmResinagems
        .CountAsync(r => r.SmReNroSerie.StartsWith(nroOP) && string.IsNullOrEmpty(r.SmReNroSerieProduto));

        return remainingResinings;
    }

    public async Task<int> CheckResinings(string nroOP)
    {
        var resinings = await _context.SmResinagems
        .CountAsync(r => r.SmReNroSerie.StartsWith(nroOP));

        return resinings;
    }

    public async Task<string?> GetLastNroSerieByOP(string nroOP)
    {
        var lastResining = await _context.SmResinagems
        .Where(r => r.SmReNroSerie.StartsWith(nroOP))
        .OrderByDescending(r => r.SmReId)
        .FirstOrDefaultAsync();

        return lastResining?.SmReNroSerie;
    }

    public async Task<SmResinagem?> SearchResining(string nroOP)
    {
        var resining = await _context.SmResinagems
            .Where(r => r.SmReNroSerie.StartsWith(nroOP) && string.IsNullOrEmpty(r.SmReNroSerieProduto))
            .FirstOrDefaultAsync();

        if (resining != null)
        {
            return resining;
        }
        return null;
    }

    public async Task<SmResinagem?> UpdateNroSerieProduto(string nroOP, string NroSerieProduto)
    {
        var resining = await _context.SmResinagems
            .Where(r => r.SmReNroSerie.StartsWith(nroOP) && string.IsNullOrEmpty(r.SmReNroSerieProduto))
            .FirstOrDefaultAsync();

        if (resining != null)
        {
            resining.SmReNroSerieProduto = NroSerieProduto;
            await _context.SaveChangesAsync();
            return resining;
        }

        return null;
    }
}
