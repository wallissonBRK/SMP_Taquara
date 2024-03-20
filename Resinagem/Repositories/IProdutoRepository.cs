namespace Resinagem.Repositories;

public interface IProdutoRepository
{
    void Resining(string nroSerie, short? usuario);
    byte FindRecord(string nroSerie);
}
