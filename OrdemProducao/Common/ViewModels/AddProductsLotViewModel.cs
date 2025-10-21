using Flunt.Notifications;
using Flunt.Validations;
using OrdemProducao.Models;

namespace OrdemProducao.Common.ViewModels;

public class AddProductsLotViewModel : Notifiable<Notification>
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantity { get; set; }
    public List<object> Products { get; set; } = new();
    public ProductLot MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        ProductLot product = new()
        {
            NroOP = NroOP,
            ProductName = ProductName,
            Products = Products,
            Quantity = Quantity
        };


        return product;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroOP, "NroOP", "O Numero da OP é obrigatório")
                .IsNotNullOrEmpty(ProductName, "ProductName", "O Nome do Produto é obrigatório")
                .IsGreaterThan(Quantity, 0, "A Quantidade de produtos tem que ser maior que 0");
}
