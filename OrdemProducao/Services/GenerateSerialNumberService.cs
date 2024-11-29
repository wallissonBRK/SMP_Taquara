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
    public List<ProductModel> GenerateSerialNumbers(string NroOP, char prefix, int quantity, out bool error)
    {
        error = false;
        bool validSerialNumbers;
        var serialNumbers = new List<ProductModel>();
        for (int i = 0; i < quantity; i++)
        {
            var core = new ProductModel();
            core.NroSerie = char.IsWhiteSpace(prefix)
            ? $"{NroOP.PadLeft(6, '0')}{i.ToString().PadLeft(5, '0')}"
            : $"{prefix}{NroOP.PadLeft(6, '0')}{i.ToString().PadLeft(5, '0')}";
            var dv = _utilityService.CalculaDV(core.NroSerie, out validSerialNumbers);

            if (validSerialNumbers)
                core.NroSerie += dv.ToString();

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
