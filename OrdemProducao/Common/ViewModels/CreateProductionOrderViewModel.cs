using Flunt.Notifications;
using Flunt.Validations;
using OrdemProducao.Models;

namespace OrdemProducao.Common.ViewModels;

public class CreateProductionOrderViewModel : Notifiable<Notification>
{
    public required string Numero { get; set; }
    public int Frequencia { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;
    public int QuantPorLote { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int UsuarioId { get; set; }

    public SmOrdemproducao MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        SmOrdemproducao op = new()
        {
            SmOpNumero = Numero.PadLeft(6, '0'),
            SmOpFrequencia = (ushort?)Frequencia,
            SmOpDataHora = DataHora,
            SmOpQtdPorLote = (byte?)QuantPorLote,
            SmOpMatUsuario = (short?)UsuarioId
        };


        return op;
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NomeProduto, "NomeProduto", "O Nome do Produto é obrigatório")
                .IsGreaterThan(Frequencia, 0, "Frequencia", "Frequencia deve ser maior que 0")
                .IsGreaterThan(QuantPorLote, 0, "QuantPorCaixa", "Quantidade por caixa deve ser maior que 0");
}
