using Flunt.Notifications;
using Flunt.Validations;
using PrinterService.Models;

namespace PrinterService.Common.ViewModels;

public class PrintedProductViewModel : Notifiable<Notification>
{
    public List<string> SerialNumbers { get; set; } = [];
    public required string NroOP { get; set; }
    public required string ProductName { get; set; }
    public int UserId { get; set; }


    public PrintedModel MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return new PrintedModel() { SerialNumbers = SerialNumbers, NroOP = NroOP , ProductName = ProductName };

    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroOP, "NroOP", "O Número a OP é obrigatório")
                .IsNotNullOrEmpty(ProductName, "ProductName", "O Nome de Produto é obrigatório")
                .IsEmpty(SerialNumbers, "SerialNumbers", "A lista de NroSerie deve estar vazia")
                .IsGreaterThan(UserId, 0, "ID do usuario deve ser maior que 0");
}
