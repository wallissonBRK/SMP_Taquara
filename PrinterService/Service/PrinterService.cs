using PrinterService.Models;
using Label = PrinterService.Models.Label;
using System.Drawing.Printing;
using SharpZebra.Printing;
using System.Text;

namespace PrinterService.Service;

public class PrintService
{
    private readonly ProdutosContext _context;

    public PrintService(ProdutosContext context)
    {
        _context = context;
    }

    public List<string> ListNetworkPrinters()
    {
        List<string> networkPrinters = new List<string>();

        foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
        {
            // Adiciona todas as impressoras à lista
            networkPrinters.Add(printer);
        }

        return networkPrinters;
    }



    public void PrintLabel(string nroOP)
    {
        List<SmProduto> produtos = _context.SmProdutos.Where(p => p.SmPdNroSerie.StartsWith(nroOP)).ToList();


        if (produtos != null)
        {
            foreach (var produto in produtos)
            {
                Label label = new Label
                {
                    BarcodeContent = produto.SmPdNroSerie,
                    Description = produto.SmPdNroSerie
                };

                string zplCommand = "";
                string printerName = "";

                List<string> printers = ListNetworkPrinters();

                foreach (var name in printers)
                {
                    if (name.Contains("GC420t") || name.Contains("TLP3844"))
                    {
                        zplCommand = GC420tAndTLP3844Param(label);
                    }
                    else if (name.Contains("ZM400 600"))
                    {
                        zplCommand = ZM400_600Param(label);
                    }
                    else if (name.Contains("ZM400 200") || name.Contains("ZT231"))
                    {
                        zplCommand = ZM400_200AndZT231Param(label);
                    }
                    printerName = name;
                }

                var printerSettings = new SharpZebra.Printing.PrinterSettings
                {
                    PrinterName = printerName
                };

                // Converte o comando ZPL II para um array de bytes usando a codificação ASCII
                byte[] zplBytes = Encoding.ASCII.GetBytes(zplCommand);

                // Envia o array de bytes para a impressora
                var labelPrinter = new NetworkPrinter(printerSettings);

                labelPrinter.Print(zplBytes);
            }
        }
    }

    private string GC420tAndTLP3844Param(Label labelValue)
    {
        StringBuilder label = new StringBuilder();
        string DVAuxiliar = labelValue.Description.Substring(labelValue.Description.Length - 1, 1);

        label.AppendLine("^XA");
        label.AppendLine("^LH132,20");
        label.AppendLine("^BY2^BCN,30,N,N,N^FD>:" + labelValue.BarcodeContent + "^FS");
        label.AppendLine("^FO5,35^A0N,32^FD" + labelValue.Description.Substring(0, 6) + "-" + labelValue.Description.Substring(6, 5) + "-" + DVAuxiliar + "^FS");
        label.AppendLine("^XB");
        label.AppendLine("^XZ");

        return label.ToString();
    }

    private string ZM400_600Param(Label labelValue)
    {
        StringBuilder label = new StringBuilder();
        string DVAuxiliar = labelValue.Description.Substring(labelValue.Description.Length - 1, 1);

        label.AppendLine("CT~~CD,~CC^~CT~");
        label.AppendLine("^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR1,1~SD15^JUS^LRN^CI0^XZ");
        label.AppendLine("^XA");
        label.AppendLine("^MMT");
        label.AppendLine("^MD30");
        label.AppendLine("^PW827");
        label.AppendLine("^LL0300");
        label.AppendLine("^LS0");
        label.AppendLine("^BY7,3,65^FT65,67^BCN,,N,N");
        label.AppendLine("^FD>;" + labelValue.BarcodeContent + "^FS");
        label.AppendLine("^FT200,130^A0N,70,70^FH\\^FD" + labelValue.Description.Substring(0, 6) + '-' + labelValue.Description.Substring(6, 5) + '-' + DVAuxiliar + "^FS");
        label.AppendLine("^XB");
        label.AppendLine("^PQ1,0,1,Y^XZ");

        return label.ToString();
    }

    private string ZM400_200AndZT231Param(Label labelValue)
    {
        StringBuilder label = new StringBuilder();
        string DVAuxiliar = labelValue.Description.Substring(labelValue.Description.Length - 1, 1);

        label.AppendLine("CT~~CD,~CC^~CT~");
        label.AppendLine("^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR1,1~SD15^JUS^LRN^CI0^XZ");
        label.AppendLine("^XA");
        label.AppendLine("^MMT");
        label.AppendLine("^MD30");
        label.AppendLine("^PW360");
        label.AppendLine("^LL0300");
        label.AppendLine("^LS0");
        label.AppendLine("^BY2,3,30^FT65,25^BCN,,N,N");
        label.AppendLine("^FD>;" + labelValue.BarcodeContent + "^FS");
        label.AppendLine("^FT65,55^A0N,25,25^FH\\^FD" + labelValue.Description.Substring(0, 6) + '-' + labelValue.Description.Substring(6, 5) + '-' + DVAuxiliar + "^FS");
        label.AppendLine("^XB");
        label.AppendLine("^XZ");

        return label.ToString();
    }
}
