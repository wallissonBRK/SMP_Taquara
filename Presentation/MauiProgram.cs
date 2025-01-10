using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using Presentation.Services;
using Presentation.Services.Authentication;
using Presentation.Services.FinalInspect;
using Presentation.Services.Matching;
using Presentation.Services.Printer;
using Presentation.Services.ProductionOrder;
using Presentation.Services.Resign;

namespace Presentation;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Blazor WebView para MAUI
        builder.Services.AddMauiBlazorWebView();

        // Ferramentas de desenvolvimento (apenas no modo DEBUG)
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Registro do MudBlazor
        builder.Services.AddMudServices();

        // Registro do AuthService
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IOPRequestService, OPRequestService>();
        builder.Services.AddSingleton<IPrinterService, PrinterService>();
        builder.Services.AddScoped<IMatchingRequestService, MatchingRequestService>();
        builder.Services.AddScoped<IResinRequestService, ResinRequestService>();
        builder.Services.AddScoped<IFinalInspectRequestService, FinalInspectRequestService>();
        builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
        // Registro do HttpClient com BaseAddress
        builder.Services.AddScoped<HttpClient>();



        return builder.Build();
    }
}
