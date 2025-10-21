using CasamentoModulos.Models;
using Flunt.Notifications;
using Flunt.Validations;

namespace CasamentoModulos.Commom.ViewModels;

public class MatchingModelViewModel : Notifiable<Notification>
{
    public required string NroSerie { get; set; }
    public string NroModulo1 { get; set; } = string.Empty;
    public string NroModulo2 { get; set; } = string.Empty;
    public string NroModulo3 { get; set; } = string.Empty;
    public bool CasModulo { get; set; }
    public DateTime DataHoraCM { get; set; } = DateTime.Now;
    public int MatUsuarioCM { get; set; }

    public MatchingModel MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return new MatchingModel() 
        {
            NroSerie = NroSerie,
            NroModulo1 = NroModulo1,
            NroModulo2 = NroModulo2,
            NroModulo3 = NroModulo3,
            CasModulo = CasModulo,
            DataHoraCM = DataHoraCM,
            MatUsuarioCM = MatUsuarioCM
        };
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroSerie, "NroSerie", "O Número de Serie é obrigatório")
                .IsNotNullOrEmpty(NroModulo1, "NroModulo1", "O Número do Modulo 1 é obrigatório")
                .IsGreaterThan(MatUsuarioCM, 0, "MatUsuarioCM", "A Matricula do Usuario deve ser maior que 0");
}