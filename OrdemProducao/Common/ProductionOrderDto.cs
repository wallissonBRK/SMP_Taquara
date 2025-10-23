namespace OrdemProducao.Common;

public class ProductionOrderDto
{
    public string Numero { get; set; } = string.Empty;
    public string NomeProduto { get; set; } = string.Empty;
    public int QuantPorLote { get; set; }
    public int QuantTotal { get; set; }
    public string CodModelo { get; set; } = string.Empty;
    public string DescricaoModelo { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public bool OPFinalizada { get; set; }
}
