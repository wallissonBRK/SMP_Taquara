using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Components.Models
{
    // LoginService.cs
    public class LoginService
    {
        private Login login;

        public LoginService()
        {
            login = new Login();
        }

        public void FazerLogin()
        {
            // Lógica para autenticação do usuário
            // Se autenticado com sucesso:
            login.IsLoggingIn = true;
        }

        public Login GetLogin()
        {
            return login;
        }
    }

}
