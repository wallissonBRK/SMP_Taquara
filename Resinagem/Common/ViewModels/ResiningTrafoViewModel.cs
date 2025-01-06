using Flunt.Notifications;
using Flunt.Validations;
using Resinagem.Models;

namespace Resinagem.Common.ViewModels;

public class ResiningTrafoViewModel : Notifiable<Notification>
{
    public required string NroSerie { get; set; }
    public int StsResina { get; set; } = 10;
    public DateTime DataHora { get; set; } = DateTime.Now;
    public int MatUsuario { get; set; }

    public SmTransformadore MapTo(SmTransformadore trafo)
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        trafo.SmTfNroSerie = NroSerie;
        trafo.SmTfDataHoraResin = DataHora;
        trafo.SmTfMatUsuarioResin = (short?)MatUsuario;
        trafo.SmTfStsResin = (sbyte?)StsResina;
        return trafo;

    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(NroSerie, "NroSerie", "O Número de Serie é obrigatório")
                .IsGreaterThan(MatUsuario, 0, "MatUsuario", "A Matricula de Usuario precisa ser maior que 0")
                .IsGreaterThan(StsResina, 0, "StsResina", "O Status de Resina precisa ser maior que 0");
}

