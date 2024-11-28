using CasamentoModulos.Models;
using Flunt.Notifications;
using Flunt.Validations;

namespace CasamentoModulos.Commom.ViewModels;

public class MatchingTrafoViewModel : Notifiable<Notification>
{
    public required string NroNucleo { get; set; }
    public bool CasModulo { get; set; }
    public DateTime DataHoraCM { get; set; }
    public int MatUsuarioCM { get; set; }

    public SmTransformador MapTo(SmTransformador trafo)
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        trafo.SmTfNroNucleo = NroNucleo;
        trafo.SmTfCasModulo = CasModulo;
        trafo.SmTfDataHoraCm = DataHoraCM;
        trafo.SmTfMatUsuarioCm = (short?)MatUsuarioCM;

        return trafo;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroNucleo, "NroNucleo", "O Número do Nucleo é obrigatório")
                .IsGreaterThan(MatUsuarioCM, 0, "MatUsuarioCM", "A Matricula do Usuario deve ser maior que 0");
}