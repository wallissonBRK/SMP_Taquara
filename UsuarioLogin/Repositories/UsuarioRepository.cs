using Microsoft.EntityFrameworkCore;
using UsuarioLogin.Models;

namespace UsuarioLogin.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly UsuarioLoginContext _context;

        public UsuarioRepository(UsuarioLoginContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public bool VerifyUserCredentials(string username, string password)
        {
            return _context.SmUsuarios.Any(u => u.SmUsUserName == username && u.SmUsSenha == password);
        }

        public async Task<SmUsuario> AddUserCredentials(SmUsuario user)
        {
            _context.SmUsuarios.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<string> GetStoredPasswordHash(string user)
        {
            var usuario = await _context.SmUsuarios.Where(u => u.SmUsUserName == user).FirstOrDefaultAsync();
            return usuario.SmUsSenha;
        }
    }
}
