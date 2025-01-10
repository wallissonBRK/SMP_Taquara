using Microsoft.Extensions.Configuration;

namespace Presentation.Services;

public class ApiEndpointConfig
{
    private readonly IConfiguration _configuration;
    public ApiEndpointConfig()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

        _configuration = builder.Build();
    }
    public string UrlUsuario => _configuration["APIEndpoint:UrlUsuario"]!;
    public string UrlInspecaoFinal => _configuration["APIEndpoint:UrlInspecaoFinal"]!;
    public string UrlCasModulos => _configuration["APIEndpoint:UrlCasModulos"]!;
    public string UrlPrinterService => _configuration["APIEndpoint:UrlPrinterService"]!;
    public string UrlOrdemProducao => _configuration["APIEndpoint:UrlOrdemProducao"]!;
    public string UrlResinagem => _configuration["APIEndpoint:UrlResinagem"]!;
}
