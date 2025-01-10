using Presentation.Models.Dto;
using System.Drawing.Printing;
using System.Runtime.Versioning;

namespace Presentation.Services.Printer;

public class PrinterService : IPrinterService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "http://192.168.25.65:8086/v1";

    public PrinterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task PrintQRCodeAsync(PrinterDto model, string printerName)
        => GenericEndpointService.GenericEndpointPrinter(model, printerName, ApiOPEndpoint + "/printer", _httpClient);

    [SupportedOSPlatform("windows")]
    public List<string> GetPrinters()
    {
        // Retorna a lista de impressoras instaladas no Windows
        return PrinterSettings.InstalledPrinters.Cast<string>().ToList();
    }
}
