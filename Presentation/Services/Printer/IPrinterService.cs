using Presentation.Models.Dto;

namespace Presentation.Services.Printer;

public interface IPrinterService
{
    Task<BatchModel> PrintQRCodeAsync(PrinterDto model);
    List<string> GetPrinters();
    Task ProductsPrintedAsync(PrintedModel model);
}
