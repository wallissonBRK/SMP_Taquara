using Flunt.Notifications;
using Flunt.Validations;
using OrdemProducao.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OrdemProducao.Common.ViewModels;

public class GenericProductViewModel : Notifiable<Notification>
{
    public required string NroOP { get; set; }
    public required string NomeProduto { get; set; }

    public GenericProduct MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        GenericProduct product = new()
        {
            NroOP = NroOP,
            NomeProduto = NomeProduto
        };

        return product;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroOP, "NroOP", "Número da OP é obrigatório")
                .IsNotNullOrEmpty(NomeProduto, "NomeProduto", "Nome do Produto é obrigatório");

    public class GenericProduct
    {
        public required string NroOP { get; set; }
        public required string NomeProduto { get; set; }
    }
}

