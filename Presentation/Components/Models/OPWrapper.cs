namespace Presentation.Components.Models
{
    public class OPWrapper
    {
        public Aviso aviso { get; set; }
        public OP op { get; set; }
        public Item item { get; set; }
    }

    public class Aviso
    {
        public string text { get; set; }
        public bool foundOP { get; set; }
    }

    public class OP
    {
        public DateTime data { get; set; }
        public string nrO_ORDEM_PRODUCAO { get; set; }
        public string coD_RESPONSAVEL { get; set; }
        public string statuS_ORDEM_PRODUCAO { get; set; }
        public string coD_AGENTE { get; set; }
    }

    public class Item
    {
        public string coD_ITEM { get; set; }
        public int qtD_PRODUZIR { get; set; }
        public int lote { get; set; }
        public string descricao { get; set; }
    }
}
