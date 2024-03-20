using UsuarioLogin.Models;

namespace UsuarioLogin.Repositories
{
    public interface IUsuarioRepository
    {
        Task<bool> SaveAllAsync();

        Task<SmUsuario> AddUserCredentials(SmUsuario user);

        bool VerifyUserCredentials(string username, string password);

        Task<string> GetStoredPasswordHash(string user);
    }
}
