namespace PrinterService.Services;

public interface IZPLPrinterService
{
    Task PrintQRCodeAsync(string printerName, string nroSerie);
}
