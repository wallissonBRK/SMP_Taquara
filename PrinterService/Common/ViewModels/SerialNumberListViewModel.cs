using Flunt.Notifications;
using Flunt.Validations;
using PrinterService.Models;

namespace PrinterService.Common.ViewModels;

public class SerialNumberListViewModel : Notifiable<Notification>
{
    public required string NumberOP { get; set; }
    public required string ProductName { get; set; }
    public int UserId { get; set; }

    public PrinterModel MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return new PrinterModel
        {
            PrefixNumber = ProductName,
            NumberOP = NumberOP
        };
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotEmpty(NumberOP, "NumberOP")
                .IsNotEmpty(ProductName, "PrefixProduct")
                .IsGreaterThan(UserId, 0, "O Id do Usuario deve ser maior que 0");
}
