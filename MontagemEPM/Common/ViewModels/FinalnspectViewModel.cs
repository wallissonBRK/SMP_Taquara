using Flunt.Notifications;
using Flunt.Validations;
using MontagemEPM.Models;

namespace InspecaoFinal.Common.ViewModels;

public class FinalnspectViewModel : Notifiable<Notification>
{
    public required string NroSerie { get; set; }
    public bool InspFinalOK { get; set; } = true;
    public DateTime DataHoraIF { get; set; } = DateTime.Now;
    public int MatUsuIF { get; set; }

    public SmProduto MapTo(SmProduto product)
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        product.SmPdNroSerie = NroSerie;
        product.SmPdDataHoraIf = DataHoraIF;
        product.SmPdMatUsuIf = (short?)MatUsuIF;
        product.SmPdInspFinalOk = InspFinalOK;
        return product;

    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroSerie, "NroSerie", "O Número de Serie é obrigatório")
                .IsGreaterThan(MatUsuIF, 0, "MatUsuIF", "A Matricula de Usuario precisa ser maior que 0");
}
