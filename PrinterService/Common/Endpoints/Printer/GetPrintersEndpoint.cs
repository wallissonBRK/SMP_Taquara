using System.Diagnostics;

namespace PrinterService.Common.Endpoints.Printer;

public class GetPrintersEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    => app.MapGet("/", async () =>
    {
        var printerList = new List<string>();

        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = "-Command \"Get-Printer | Select-Object -ExpandProperty Name\"",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Verb = "runas" // Solicita privilégios de administrador

                }
            };

            process.Start();
            while (!process.StandardOutput.EndOfStream)
            {
                var line = process.StandardOutput.ReadLine();
                if (!string.IsNullOrWhiteSpace(line))
                {
                    printerList.Add(line);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Erro ao acessar impressoras via WMI: {ex.Message}");
        }

        return Results.Ok(new { printer = printerList });

    })
    .Produces(200)
    .WithSummary("Retorna as impressoras instaladas no servidor.")
    .WithDescription("Este endpoint Retorna as impressoras instaladas no servidor..");
}
