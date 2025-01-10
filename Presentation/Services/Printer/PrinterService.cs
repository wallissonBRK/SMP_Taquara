using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Presentation.Models.Dto;
using System.Drawing.Printing;
using System.Runtime.Versioning;

namespace Presentation.Services.Printer;

public class PrinterService : IPrinterService
{
    private readonly HttpClient _httpClient;
    private string ApiPrinterServiceEndpoint = string.Empty;

    public PrinterService(HttpClient httpClient, string ApiPrinterServiceEndpoint)
    {
        _httpClient = httpClient;

        var apiEndpointConfig = new ApiEndpointConfig();

        ApiPrinterServiceEndpoint = apiEndpointConfig.UrlPrinterService;
    }

    public Task PrintQRCodeAsync(PrinterDto model, string printerName)
        => GenericEndpointService.GenericEndpointPrinter(model, printerName, ApiPrinterServiceEndpoint + "/printer", _httpClient);

    [SupportedOSPlatform("windows")]
    public List<string> GetPrinters()
    {
        // Retorna a lista de impressoras instaladas no Windows
        return PrinterSettings.InstalledPrinters.Cast<string>().ToList();
    }
}
