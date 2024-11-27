using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Services;

public class GenerateSerialNumberService : IGenerateSerialNumberService
{
    private readonly IUtilityService _utilityService;

    public GenerateSerialNumberService(IUtilityService utilityService)
    {
        _utilityService = utilityService;
    }
    public List<SmNucleo> GenerateSerialNumbers(string NroOP, char prefix, int quantity, out bool error)
    {
        error = false;
        bool validSerialNumbers;
        var serialNumbers = new List<SmNucleo>();
        for (int i = 0; i < quantity; i++)
        {
            var core = new SmNucleo();
            core.SmNcNroSerie = $"{prefix}{NroOP.PadLeft(6, '0')}{i.ToString().PadLeft(5, '0')}";

            var dv = _utilityService.CalculaDV(core.SmNcNroSerie, out validSerialNumbers);

            if (validSerialNumbers)
                core.SmNcNroSerie += dv.ToString();

            else
            {
                error = true;
                break;
            }

            serialNumbers.Add(core);
        }
        return serialNumbers;
    }
}
