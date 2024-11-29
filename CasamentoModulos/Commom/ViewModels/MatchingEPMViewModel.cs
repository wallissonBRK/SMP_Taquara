using CasamentoModulos.Models;
using Flunt.Notifications;
using Flunt.Validations;

namespace CasamentoModulos.Commom.ViewModels;

public class MatchingEPMViewModel : Notifiable<Notification>
{
    public required string NroTrafo1 { get; set; }
    public required string NroTrafo2 { get; set; }
    public required string NroTrafo3 { get; set; }
    public bool CasModulo { get; set; }
    public DateTime DataHoraCM { get; set; }
    public int MatUsuarioCM { get; set; }

    public SmEpm MapTo(SmEpm epm)
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        epm.SmEpmNroTrafo1 = NroTrafo1;
        epm.SmEpmNroTrafo2 = NroTrafo2;
        epm.SmEpmNroTrafo3 = NroTrafo3;
        epm.SmEpmCasModulo = CasModulo;
        epm.SmEpmDataHoraCm = DataHoraCM;
        epm.SmEpmMatUsuarioCm = (short?)MatUsuarioCM;

        return epm;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroTrafo1, "NroTrafo1", "O Número do Transformador 1 é obrigatório")
                .IsNotNullOrEmpty(NroTrafo2, "NroTrafo2", "O Número do Transformador 2 é obrigatório")
                .IsNotNullOrEmpty(NroTrafo3, "NroTrafo3", "O Número do Transformador 3 é obrigatório")
                .IsGreaterThan(MatUsuarioCM, 0, "MatUsuarioCM", "A Matricula do Usuario deve ser maior que 0");
}
