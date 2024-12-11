using Flunt.Notifications;
using Flunt.Validations;
using PrinterService.Models;

namespace PrinterService.Common.ViewModels;

public class SerialNumberListViewModel : Notifiable<Notification>
{
    public required string NumberOP { get; set; }
    public required string PrefixProduct { get; set; }

    public PrinterModel MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return new PrinterModel
        {
            PrefixNumber = PrefixProduct,
            NumberOP = NumberOP
        };
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotEmpty(NumberOP, "NumberOP")
                .IsNotEmpty(PrefixProduct.ToString(), "PrefixProduct");
}
