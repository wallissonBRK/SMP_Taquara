namespace MontagemEPM.Repositories;

public interface IProdutoRepository
{
    void EpmAssembly(string nroSerie, short? usuario);
    byte FindRecord(string nroSerie);
}
