using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Components.Models
{
    public class OPModel
    {
        public string nroOP { get; set; } = string.Empty;
        public string qtdPorCaixa { get; set; } = string.Empty;

        public OPModel(string nroOP, string qtdPorCaixa)
        {
            this.nroOP = nroOP;
            this.qtdPorCaixa = qtdPorCaixa;
        }
    }
}
