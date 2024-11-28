using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace OrdemProducao.Models
{
    public class ItemOdin
    {
        public string? COD_ITEM { get; set; }
        public short? QTD_PRODUZIR { get; set; }
        public short? LOTE { get; set; }
        public string? DESCRICAO { get; set; }
    }
}
