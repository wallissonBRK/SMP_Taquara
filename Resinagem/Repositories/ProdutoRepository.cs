using Resinagem.Models;

namespace Resinagem.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly ResinagemContext _context;

    public ProdutoRepository(ResinagemContext context)
    {
        _context = context;
    }

    public byte FindRecord(string nroSerie)
    {
        var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
        if (produto != null)
        {
            return (byte)produto.SmPdStsResina;
        }
        return 0;
    }

    public void Resining(string nroSerie, short? usuario)
    {
        var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
        if (produto != null && produto.SmPdStsResina == 3)
        {
            produto.SmPdStsResina = 10;
            produto.SmPdDataHoraResina = DateTime.Now;
            produto.SmPdMatUsuarioResina = usuario;
            _context.SaveChanges();
        }
    }
}
