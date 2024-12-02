using Flunt.Notifications;
using Flunt.Validations;
using PrinterService.Models;

namespace PrinterService.Common.ViewModels;

public class FindSerialNumberViewModel : Notifiable<Notification>
{
    public required string NroSerie { get; set; }

    public string MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return NroSerie;

    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroSerie, "NroSerie", "O Número de Serie é obrigatório");
}

