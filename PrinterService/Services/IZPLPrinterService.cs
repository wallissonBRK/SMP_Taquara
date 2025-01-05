namespace PrinterService.Services;

public interface IZPLPrinterService
{
    Task<bool> PrintQRCodeAsync(string printerName, List<string> serialNumbers);
}
