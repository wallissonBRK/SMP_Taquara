using BinaryKits.Zpl.Label.Elements;
using System.Drawing.Printing;

namespace PrinterService.Services;

public class ZPLPrinterService : IZPLPrinterService
{
    public async Task PrintQRCodeAsync(string printerName, string nroSerie)
    {
        // Comandos ZPL para configurar a etiqueta
        string zpl = $@"
            ^XA
            ^FO50,50^BQN,2,10^FDQA,{nroSerie}^FS
            ^XZ";

        // Seleciona a impressora Zebra
        string selectedPrinter = SelectZebraPrinter(printerName);

        if (string.IsNullOrEmpty(selectedPrinter))
        {
            Console.WriteLine("Impressora Zebra não encontrada.");
            return;
        }

        // Envia o ZPL para a impressora
        await SendZPLToPrinterAsync(zpl, selectedPrinter);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Pending>")]
    public static string SelectZebraPrinter(string printerName)
    {
        string selectedPrinter = string.Empty;

        // Lista todas as impressoras instaladas
        foreach (string printer in PrinterSettings.InstalledPrinters)
        {
            if (printer.Contains(printerName, StringComparison.OrdinalIgnoreCase))
            {
                selectedPrinter = printer;
                break;
            }
        }

        return selectedPrinter;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Pending>")]
    public static async Task SendZPLToPrinterAsync(string zpl, string printerName)
    {
        try
        {
            // Aqui você pode usar RawPrinterHelper ou uma alternativa para enviar o ZPL
            await Task.Run(() =>
            {
                using var printer = new PrintDocument();
                printer.PrinterSettings.PrinterName = printerName;
                printer.PrintPage += (sender, e) =>
                {
                    e.Graphics!.DrawString(zpl, new System.Drawing.Font("Arial", 10), System.Drawing.Brushes.Black, 10, 10);
                };
                printer.Print();
            });

            Console.WriteLine("Etiqueta enviada para a impressora.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao enviar para a impressora: {ex.Message}");
        }
    }
}
