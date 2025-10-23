using BinaryKits.Zpl.Label.Elements;
using System.Drawing.Printing;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;

namespace PrinterService.Services;

public class ZPLPrinterService : IZPLPrinterService
{
    public async Task<bool> PrintQRCodeAsync(string printerName, List<string> serialNumbers)
    {
        // Comando para garantir que a impressora está em modo ZPL
        string resetZpl = "^XA^JUS^XZ";  // ZPL reset, coloca a impressora em modo ZPL

        // Comando ZPL para configurar a etiqueta com QR Code

        string zpl = $@"
                        CT~~CD,~CC^~CT~
                        ^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR4,4~SD25^JUS^LRN^CI0^XZ
                        ^XA
                        ^MMT
                        ^PW719
                        ^LL0080
                        ^LS0

                        ^FT49,80^BQN,2,3^FDQA,{serialNumbers[0]}^FS
                        ^FO30,73^A0,14,14^FD{serialNumbers[0]}^FS

                        ^FT169,80^BQN,2,3^FDQA,{serialNumbers[1]}^FS
                        ^FO150,73^A0,14,14^FD{serialNumbers[1]}^FS

                        ^FT289,80^BQN,2,3^FDQA,{serialNumbers[2]}^FS
                        ^FO270,73^A0,14,14^FD{serialNumbers[2]}^FS

                        ^FT409,80^BQN,2,3^FDQA,{serialNumbers[3]}^FS
                        ^FO390,73^A0,14,14^FD{serialNumbers[3]}^FS

                        ^FT529,80^BQN,2,3^FDQA,{serialNumbers[4]}^FS
                        ^FO510,73^A0,14,14^FD{serialNumbers[4]}^FS

                        ^FT648,80^BQN,2,3^FDQA,{serialNumbers[5]}^FS
                        ^FO630,73^A0,14,14^FD{serialNumbers[5]}^FS

                        ^PQ1,0,1,Y
                        ^XZ";

        // Seleciona a impressora Zebra
        string selectedPrinter = SelectZebraPrinter(printerName);

        if (string.IsNullOrEmpty(selectedPrinter))
        {
            Console.WriteLine("Impressora Zebra não encontrada.");
            return false;
        }

        // Envia o comando de reset para a impressora
        await SendZPLToNetworkPrinterAsync(resetZpl, selectedPrinter);

        // Envia o ZPL com o QR Code
        await SendZPLToNetworkPrinterAsync(zpl, selectedPrinter);

        return true;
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
