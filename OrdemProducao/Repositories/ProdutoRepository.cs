using OrdemProducao.Models;

namespace OrdemProducao.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly OrdemProducaoContext _context;

        public ProdutoRepository(OrdemProducaoContext context)
        {
            _context = context;
        }

        // Metodo para adicionar um registro no banco de dados
        public async Task<SmProduto> AddProduto(SmProduto produto)
        {
            _context.SmProdutos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        // Metodo para adicionar um lote de Produtos ao banco de dados
        public async Task<List<SmProduto>> AddRange(List<SmProduto> range)
        {
            // Adicionar os registros em lote
            await _context.SmProdutos.AddRangeAsync(range);

            // Salvar as alterações no banco de dados
            await _context.SaveChangesAsync();

            return range;
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
