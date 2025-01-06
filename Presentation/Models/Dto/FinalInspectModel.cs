using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Models.Dto;

public class FinalInspectModel
{
    public string NroSerie { get; set; } = string.Empty;
    public bool InspFinalOK { get; set; } = true;
    public DateTime DataHoraIF { get; set; } = DateTime.Now;
    public int MatUsuIF { get; set; }
}
