using Presentation.Models.Dto;

namespace Presentation.Services.Printer;

public interface IZPLPrinterService
{
    public Task<bool> PrintZPLAsync(string printerName, List<List<string>> serialNumbers, PrintedModel printedModel);
}
