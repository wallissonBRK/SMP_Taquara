using Presentation.Models.Dto;
using System.Drawing.Printing;
using System.Runtime.Versioning;

namespace Presentation.Services.Printer;

public class PrinterService : IPrinterService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "http://192.168.55.54:8084/v1/";

    public PrinterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<BatchModel> PrintQRCodeAsync(PrinterDto model)
    {
        var result = await GenericEndpointService.GenericBatchEndpoint(model, ApiOPEndpoint + "/printer", _httpClient);
        return result ?? new BatchModel();
    }
    
    [SupportedOSPlatform("windows")]
    public List<string> GetPrinters()
    {
        // Obtém a lista de impressoras instaladas
        var printerList = PrinterSettings.InstalledPrinters.Cast<string>().ToList();

        return printerList! ?? new List<string>();
    }

    public Task ProductsPrintedAsync(PrintedModel model) 
        => GenericEndpointService.GenericPutEndpointAsync<PrintedModel>(model, ApiOPEndpoint + "/printed", _httpClient);

}
