using Microsoft.EntityFrameworkCore;
using StatusProduto.Models;

namespace StatusProduto.Common.Service;

public class ProductStatusService
{
    private readonly AppDbContext _context;

    public ProductStatusService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductResponse> ObterTipoProduto(string nroSerie)
    {
        var codigo = nroSerie.Trim().ToUpper();

        return codigo switch
        {
            _ when codigo.StartsWith('N') => await ObterInfoNucleo(codigo),
            _ when codigo.StartsWith('T') => await ObterInfoTransformador(codigo),
            _ when codigo.StartsWith('E') => await ObterInfoEpm(codigo),
            _ => await ObterInfoProduto(codigo)
        };
    }

    private async Task<ProductResponse> ObterInfoNucleo(string codigo)
    {
        try
        {
            var numeroSerieFiltrado = codigo.Substring(1, 6);

            var resultado = await (
                from op in _context.SmOrdemproducaos
                join md in _context.SmModelos
                    on op.SmOpCodModelo equals md.SmMdCodigo
                join n in _context.SmNucleos
                    on op.SmOpNumero equals n.SmNcNroSerie.Substring(1, 6)
                where op.SmOpNumero == numeroSerieFiltrado
                      && md.SmMdNome == "NUCLEO"
                      && n.SmNcNroSerie == codigo
                select new
                {
                    op.SmOpNumero,
                    op.SmOpCodModelo,
                    md.SmMdDescricao,
                    op.SmOpQuantidade,
                    op.SmOpQtdPorLote,
                    n.SmNcImpressao 
                }
            ).FirstOrDefaultAsync();

            if (resultado == null)
                return new ProductResponse { Sucess = false, Nome = "NUCLEO" };

            return new ProductResponse
            {
                Sucess = true,
                Nome = "NUCLEO",
                Data = resultado
            };
        }
        catch
        {
            return new ProductResponse { Sucess = false, Nome = "NUCLEO" };
        }
    }
    private async Task<ProductResponse> ObterInfoTransformador(string codigo)
    {
        try
        {
            var numeroSerieFiltrado = codigo.Substring(1, 6);

            var resultado = await (
                from op in _context.SmOrdemproducaos
                join md in _context.SmModelos
                    on op.SmOpCodModelo equals md.SmMdCodigo
                join tf in _context.SmTransformadores
                    on op.SmOpNumero equals tf.SmTfNroSerie.Substring(1, 6)
                where op.SmOpNumero == numeroSerieFiltrado
                      && md.SmMdNome == "TRANSFORMADOR"
                      && tf.SmTfNroSerie == codigo
                select new
                {
                    op.SmOpNumero,
                    op.SmOpCodModelo,
                    md.SmMdDescricao,
                    op.SmOpQuantidade,
                    op.SmOpQtdPorLote,
                    tf.SmTfImpressao,
                    tf.SmTfCasModulo,
                    tf.SmTfStsResin
                }
            ).FirstOrDefaultAsync();

            if (resultado == null)
                return new ProductResponse{ Sucess = false, Nome = "TRANSFORMADOR"};

            return new ProductResponse
            {
                Sucess = true,
                Nome = "TRANSFORMADOR",
                Data = resultado
            };
        }
        catch
        {
            return new ProductResponse{ Sucess = false, Nome = "TRANSFORMADOR"};
        }
    }

    private async Task<ProductResponse> ObterInfoEpm(string codigo)
    {
        try
        {
            var numeroSerieFiltrado = codigo.Substring(1, 6);

            var resultado = await (
                from op in _context.SmOrdemproducaos
                join md in _context.SmModelos
                    on op.SmOpCodModelo equals md.SmMdCodigo
                join epm in _context.SmEpms
                    on op.SmOpNumero equals epm.SmEpmNroSerie.Substring(1, 6)
                where op.SmOpNumero == numeroSerieFiltrado
                      && md.SmMdNome == "EPM"
                      && epm.SmEpmNroSerie == codigo
                select new
                {
                    op.SmOpNumero,
                    op.SmOpCodModelo,
                    md.SmMdDescricao,
                    op.SmOpQuantidade,
                    op.SmOpQtdPorLote,
                    epm.SmEpmImpressao,
                    epm.SmEpmCasModulo
                }
            ).FirstOrDefaultAsync();

            if (resultado == null)
                return new ProductResponse{ Sucess = false, Nome = "EPM"};

            return new ProductResponse
            {
                Sucess = true,
                Nome = "EPM",
                Data = resultado
            };
        }
        catch
        {
            return new ProductResponse{ Sucess = false, Nome = "EPM"};
        }
    }

    private async Task<ProductResponse> ObterInfoProduto(string codigo)
    {
        try
        {
            var numeroSerieFiltrado = codigo.Substring(1, 6);

            var resultado = await (
                from op in _context.SmOrdemproducaos
                join md in _context.SmModelos
                    on op.SmOpCodModelo equals md.SmMdCodigo
                where op.SmOpNumero == numeroSerieFiltrado
                select new
                {
                    op.SmOpNumero,
                    op.SmOpCodModelo,
                    md.SmMdDescricao,
                    op.SmOpQuantidade,
                    op.SmOpQtdPorLote
                }
            ).FirstOrDefaultAsync();

            if (resultado == null)
                return new ProductResponse{ Sucess = false , Nome = "PRODUTO"};

            return new ProductResponse
            {
                Sucess = true,
                Nome = "PRODUTO",
                Data = resultado
            };
        }
        catch
        {
            return new ProductResponse{ Sucess = false, Nome = "PRODUTO"};
        }
    }
}
