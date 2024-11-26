using CasamentoModulos.Models;
using Flunt.Notifications;
using Flunt.Validations;

namespace CasamentoModulos.Commom.ViewModels;

public class MatchingProductViewModel : Notifiable<Notification>
{
    public required string NroEPM { get; set; }
    public bool CasModulo { get; set; }
    public DateTime DataHoraCM { get; set; }
    public int MatUsuarioCM { get; set; }

    public SmProduto MapTo(SmProduto product)
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        product.SmPdNroEpm = NroEPM;
        product.SmPdCasModulo = CasModulo;
        product.SmPdDataHoraCm = DataHoraCM;
        product.SmPdMatUsuarioCm = (short?)MatUsuarioCM;

        return product;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroEPM, "NroEPM", "O Número do EPM é obrigatório")
                .IsGreaterThan(MatUsuarioCM, 0, "MatUsuarioCM", "A Matricula do Usuario deve ser maior que 0");
}
