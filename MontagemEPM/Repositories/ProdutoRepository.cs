using MontagemEPM.Models;

namespace MontagemEPM.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly EpmContext _context;

    public ProdutoRepository(EpmContext context)
    {
        _context = context;
    }

    public byte FindRecord(string nroSerie)
    {
        var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
        if (produto != null)
        {
            return (byte)produto.SmPdStsEpm;
        }
        return 0;
    }

    public void EpmAssembly(string nroSerie, short? usuario)
    {
        var produto = _context.SmProdutos.FirstOrDefault(p => p.SmPdNroSerie == nroSerie);
        if (produto != null && produto.SmPdStsEpm == 3)
        {
            produto.SmPdStsEpm = 10;
            produto.SmPdDataHoraEpm = DateTime.Now;
            produto.SmPdMatUsuarioEpm = usuario;
            _context.SaveChanges();
        }
    }
}
