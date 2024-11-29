using Flunt.Notifications;
using Flunt.Validations;
using OrdemProducao.Models;

namespace OrdemProducao.Common.ViewModels;

public class CreateProductionOrderViewModel : Notifiable<Notification>
{
    public required string Numero { get; set; }
    public int Frequencia { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
    public int QuantPorCaixa { get; set; }
    public int QuantPorPallet { get; set; }
    public string NomeProduto { get; set; } = string.Empty;

    public SmOrdemproducao MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        SmOrdemproducao op = new()
        {
            SmOpNumero = Numero.PadLeft(6, '0'),
            SmOpFrequencia = (ushort?)Frequencia,
            SmOpDataHora = DataHora,
            SmOpQtdPorCaixa = (byte?)QuantPorCaixa,
            SmOpCaixasPorPallet = (byte?)QuantPorPallet
        };


        return op;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NomeProduto, "NomeProduto", "O Nome do Produto é obrigatório")
                .IsGreaterThan(Frequencia, 0, "Frequencia", "Frequencia deve ser maior que 0")
                .IsGreaterThan(QuantPorCaixa, 0, "QuantPorCaixa", "Quantidade por caixa deve ser maior que 0")
                .IsGreaterThan(QuantPorPallet, 0, "QuantPorPallet", "Quantidade por pallet deve ser maior que 0");
}
