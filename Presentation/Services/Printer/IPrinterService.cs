using Presentation.Models.Dto;

namespace Presentation.Services.Printer;

public interface IPrinterService
{
    Task PrintQRCodeAsync(PrinterDto model, string printerName);
    List<string> GetPrinters();
}
