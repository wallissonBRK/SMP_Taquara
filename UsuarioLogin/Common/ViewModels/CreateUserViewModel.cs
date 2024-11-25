using Flunt.Notifications;
using Flunt.Validations;
using UsuarioLogin.Models;

namespace UsuarioLogin.Common.ViewModels;

public class CreateUserViewModel : Notifiable<Notification>
{
    public required string Usuario { get; set; }
    public required string Senha { get; set; }
    public string Nome { get; set; } = string.Empty;
    public required int Permissao { get; set; }
    public required string Setor { get; set; }
    public required string Cargo { get; set; }

    public SmUsuario MapTo()
    {
        Contract<Notification> contract = ValidateCostumerData();

        AddNotifications(contract);

        return new SmUsuario
        {
            SmUsUserName = Usuario,
            SmUsSenha = Senha,
            SmUsNome = Nome,
            SmUsPermissaoId = Permissao,
            SmUsSetor = Setor,
            SmUsCargo = Cargo
        };
    }

    private Contract<Notification> ValidateCostumerData() =>
            new Contract<Notification>()
                .Requires()
                .IsNotNullOrEmpty(Usuario, "Usuario", "Usuario é obrigatório")
                .IsNotNullOrEmpty(Senha, "Senha", "A Senha é obrigatória")
                .IsNotNullOrEmpty(Setor, "Setor", "Setor é obrigatório")
                .IsNotNullOrEmpty(Cargo, "Cargo", "Cargo é obrigatório")
                .IsGreaterThan(Permissao, 0, "Permissao", "ID de Permissao precisa ser maior que 0");
}
