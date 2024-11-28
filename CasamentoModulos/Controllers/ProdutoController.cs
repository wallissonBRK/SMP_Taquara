using CasamentoModulos.Models;
using CasamentoModulos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasamentoModulos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICaboRepository _caboRepository;
    private readonly INucleoRepository _nucleoRepository;

    public ProdutoController(IProdutoRepository produtoRepository, ICaboRepository caboRepository, INucleoRepository nucleoRepository)
    {
        _produtoRepository = produtoRepository;
        _caboRepository = caboRepository;
        _nucleoRepository = nucleoRepository;
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> ModuleMatching([FromBody] CMModel cm)
    {
        cm.nroModulo3 = "0";
        // recuperar o login do claims do token jwt
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var usuarioService = new TokenService();
        var loginUsuario = usuarioService.GetLoginFromToken(token);

        var cabo = await _caboRepository.FindRecord(cm.nroSerieCabo);
        var nucleo = await _nucleoRepository.FindRecord(cm.nroSerieNucleo);

        if (cabo == null || nucleo == null)
        {
            return BadRequest("Cabo ou Núcleo não encontrado");
        }

        if (_produtoRepository.FindRecord(cm.nroSerieProduto))
        {
            return BadRequest("Produto já casado");
        }

        var result = _produtoRepository.ModuleMatching(cm.nroSerieProduto, cm.nroSerieCabo, cm.nroSerieNucleo, cm.nroModulo3, loginUsuario);

        if (!result)
        {
            return BadRequest("Erro ao casar produto");
        }

        return Ok();
    }
}
