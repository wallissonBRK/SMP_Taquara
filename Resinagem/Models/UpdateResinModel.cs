namespace Resinagem.Models;

public class UpdateResinModel
{
    public string NumeroOP { get; set; } = string.Empty;
    public string NumeroSerieProduto { get; set; } = string.Empty;

    public UpdateResinModel(string NumeroOP, string NumeroSerieProduto)
    {
        this.NumeroOP = NumeroOP;
        this.NumeroSerieProduto = NumeroSerieProduto;
    }
}
