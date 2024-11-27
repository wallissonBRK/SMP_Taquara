using Flunt.Notifications;
using Flunt.Validations;

namespace OrdemProducao.Common.ViewModels;

public class ProductionOrderViewModel : Notifiable<Notification>
{
    public required string NroOP { get; set; }

    public string MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return NroOP;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroOP, "NroOP", "Número da OP é obrigatório");
}
