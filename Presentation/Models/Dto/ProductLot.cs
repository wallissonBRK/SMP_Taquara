using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Models.Dto;

public class ProductLot
{
    public string ProductName { get; set; } = string.Empty;
    public required string NroOP { get; set; }
    public int Quantity { get; set; }
    public List<object> Products { get; set; } = new();
}
