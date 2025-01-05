using Flunt.Notifications;
using Flunt.Validations;
using OrdemProducao.Models;

namespace OrdemProducao.Common.ViewModels;

public class LotViewModel : Notifiable<Notification>
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantidade { get; set; }
    public int MatUsuario { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
    public LotModel MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        LotModel lote = new()
        {
            NroOP = NroOP,
            Quantity = Quantidade,
            MatUsuario = MatUsuario,
            DataHora = DataHora,
            ProductName = ProductName
        };


        return lote;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroOP, "NroOP", "O Numero da OP é obrigatório")
                .IsNotNullOrEmpty(ProductName, "ProductName", "O Nome do Produto é obrigatório")
                .IsGreaterThan(Quantidade, 0, "Quantidade", "Quantidade deve ser maior que 0")
                .IsGreaterThan(MatUsuario, 0, "MatUsuario", "Matricula do Usuario deve ser maior que 0");
}
