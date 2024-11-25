namespace Resinagem.Models;

public class AddResinModel
{
    public string NumeroOP { get; set; } = string.Empty;
    public int Quantidade { get; set; }

    public AddResinModel(string NumeroOP, int Quantidade)
    {
        this.NumeroOP = NumeroOP;
        this.Quantidade = Quantidade;
    }
}
