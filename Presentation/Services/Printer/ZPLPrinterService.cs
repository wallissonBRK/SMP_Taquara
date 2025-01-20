using Presentation.Models.Dto;
using System.Drawing.Printing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Presentation.Services.Printer;

public class ZPLPrinterService : IZPLPrinterService
{
    private readonly IPrinterService _printerService;

    public ZPLPrinterService(IPrinterService printerService)
    {
        _printerService = printerService;
    }

    public async Task<bool> PrintZPLAsync(string printerName, List<List<string>> serialNumbersBatch, PrintedModel printedModel)
    {
        if (serialNumbersBatch == null || serialNumbersBatch.Count == 0)
        {
            Console.WriteLine("Nenhuma lista de números de série para imprimir.");
            return false;
        }

        // Comando para garantir que a impressora está em modo ZPL
        string resetZpl = "^XA^JUS^XZ"; // ZPL reset, coloca a impressora em modo ZPL

        // Seleciona a impressora Zebra
        string selectedPrinter = SelectZebraPrinter(printerName);
        if (string.IsNullOrEmpty(selectedPrinter))
        {
            Console.WriteLine("Impressora Zebra não encontrada.");
            return false;
        }

        foreach (var batch in serialNumbersBatch)
        {
            printedModel.SerialNumbers = batch;

            // Gera o ZPL para o lote atual
            string zpl = GenerateZPLForBatch(batch);

            // Envia o comando de reset para a impressora
            await SendZPLToNetworkPrinterAsync(resetZpl, selectedPrinter);

            // Envia o ZPL com os QR Codes
            await SendZPLToNetworkPrinterAsync(zpl, selectedPrinter);

            await _printerService.ProductsPrintedAsync(printedModel);
        }

        return true;
    }

    private string GenerateZPLForBatch(List<string> batch)
    {
        // Posições padrão ajustadas para deslocar as etiquetas para a direita
        var positions = new (int x, int y)[]
        {
        (20, 6), (205, 6), (375, 6), (565, 6), (725, 6), (895, 6) // Adicionado 50 unidades no eixo X
        };

        var zplBuilder = new StringBuilder();
        zplBuilder.AppendLine("^XA");
        zplBuilder.AppendLine("^MMT");
        zplBuilder.AppendLine("^PW1004");
        zplBuilder.AppendLine("^LL0200");
        zplBuilder.AppendLine("^LS0");

        for (int i = 0; i < batch.Count && i < 6; i++)
        {
            var (x, y) = positions[i];
            zplBuilder.AppendLine($"^FO{x},{y}^BQN,2,4^FDQA,{batch[i]}^FS");
            zplBuilder.AppendLine($"^FO{x - 10},{y + 99}^A0,20,20^FD{batch[i]}^FS");
        }

        zplBuilder.AppendLine("^PQ1,0,1,Y");
        zplBuilder.AppendLine("^XZ");

        return zplBuilder.ToString();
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

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
    private static extern bool OpenPrinter(string src, out IntPtr hPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] ref DOCINFOA pDocInfo);

    [DllImport("winspool.drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    private struct DOCINFOA
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string pDocName;

        [MarshalAs(UnmanagedType.LPStr)]
        public string pOutputFile;

        [MarshalAs(UnmanagedType.LPStr)]
        public string pDataType;
    }

    public static async Task SendZPLToNetworkPrinterAsync(string zpl, string printerName)
    {
        IntPtr hPrinter = IntPtr.Zero;
        try
        {
            // Abra a impressora pelo nome da rede (\\Servidor\NomeImpressora)
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                throw new InvalidOperationException("Não foi possível acessar a impressora especificada.");
            }

            // Configuração do documento de impressão
            var docInfo = new DOCINFOA
            {
                pDocName = "ZPL Print Job",
                pDataType = "RAW"
            };

            if (!StartDocPrinter(hPrinter, 1, ref docInfo))
            {
                throw new InvalidOperationException("Não foi possível iniciar o trabalho de impressão.");
            }

            await Task.Run(() =>
            {
                // Enviar os dados ZPL para a impressora
                var zplBytes = Encoding.UTF8.GetBytes(zpl);
                var unmanagedPointer = Marshal.AllocHGlobal(zplBytes.Length);

                try
                {
                    Marshal.Copy(zplBytes, 0, unmanagedPointer, zplBytes.Length);

                    if (!WritePrinter(hPrinter, unmanagedPointer, zplBytes.Length, out _))
                    {
                        throw new InvalidOperationException("Erro ao enviar os dados para a impressora.");
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(unmanagedPointer);
                }
            });

            if (!EndDocPrinter(hPrinter))
            {
                throw new InvalidOperationException("Não foi possível finalizar o trabalho de impressão.");
            }

            Console.WriteLine("Etiqueta enviada para a impressora com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        finally
        {
            if (hPrinter != IntPtr.Zero)
            {
                ClosePrinter(hPrinter);
            }
        }
    }
}
