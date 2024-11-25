using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resinagem.Models;
using Resinagem.Repositories;

namespace Resinagem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResinagemController : ControllerBase
{
    private readonly IResinagemRepository _resinagemRepository;
    private readonly IProdutoRepository _produtoRepository;

    public ResinagemController(IResinagemRepository resinagemRepository, IProdutoRepository produtoRepository)
    {
        _resinagemRepository = resinagemRepository;
        _produtoRepository = produtoRepository;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddResining([FromBody] AddResinModel addResin)
    {
        int sequentialNumber = 1;
        string DV = "";
        addResin.NumeroOP = addResin.NumeroOP.PadLeft(6, '0');

        // recuperar o login do claims do token jwt
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var userService = new TokenService();
        var userLogin = userService.GetLoginFromToken(token);

        List<SmResinagem> ResinList = new();

        for (int i = 0; i < addResin.Quantidade; i++)
        {
            DV = string.Empty;
            SmResinagem resining = new SmResinagem();

            string nroSerie = addResin.NumeroOP + sequentialNumber.ToString().PadLeft(5, '0');
            DV = CalculaDV(nroSerie).ToString();
            nroSerie += DV;

            resining.SmReNroSerie = nroSerie;
            resining.SmReDataHora = DateTime.Now;
            resining.SmReMatUsuario = userLogin;
            resining.SmReEstacao = 1;

            ResinList.Add(resining);

            sequentialNumber++;
        }
        await _resinagemRepository.AddRange(ResinList);
        return Ok();
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Resining([FromBody] UpdateResinModel updateResin)
    {
        updateResin.NumeroOP = updateResin.NumeroOP.PadLeft(6, '0');
        // recuperar o login do claims do token jwt
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var userService = new TokenService();
        var userLogin = userService.GetLoginFromToken(token);

        var product = _produtoRepository.FindRecord(updateResin.NumeroSerieProduto);

        var searchResining = await _resinagemRepository.SearchResining(updateResin.NumeroOP);

        if (searchResining == null)
        {
            return BadRequest("OP não encontrada ou já resinada na Resinagem");
        }
        
        if (product == 99)
        {
            return BadRequest("Produto não faz Resinagem");
        }

        if (product == 10)
        {
            return BadRequest("Produto já passou na Resinagem");
        }

        if (product == 3)
        {
            var RemainingResinings = await _resinagemRepository.CheckRemainingResinings(updateResin.NumeroOP);

            if (RemainingResinings == 0)
            {
                return BadRequest("OP não tem mais resinas disponíveis");
            }

            _produtoRepository.Resining(updateResin.NumeroSerieProduto, userLogin);
            var resining = await _resinagemRepository.UpdateNroSerieProduto(updateResin.NumeroOP, updateResin.NumeroSerieProduto);

            return Ok(resining);
        }
        return BadRequest("Produto não está pronto para resina");
    }

    [HttpGet("OP")]
    [Authorize]
    public async Task<IActionResult> CheckResinings(string nroOP)
    {
        var resinings = await _resinagemRepository.CheckResinings(nroOP);

        var RemainingResinings = await _resinagemRepository.CheckRemainingResinings(nroOP);

        if (resinings == 0)
        {
            return BadRequest("OP informada não cadastrada.");
        }

        return Ok(new { resinings, RemainingResinings });
    }

    [HttpPost("additional")]
    [Authorize]
    public async Task<IActionResult> AddResiningAdditional([FromBody] AddResinModel addResin)
    {
        var lastResining = await _resinagemRepository.GetLastNroSerieByOP(addResin.NumeroOP);

        if (lastResining == null)
        {
            return BadRequest("OP não cadastrada.");
        }

        string lastNumberString = lastResining.ToString().Substring(6, 5);
        string DV = "";

        if (int.TryParse(lastNumberString.TrimStart('0'), out int lastNumber))
        {
            if (lastNumber > addResin.Quantidade)
            {
                return BadRequest("A quantidade não pode ser menor que a quantidade atual.");
            }

            lastNumber += 1; // Continuando ordem a partir da ultima ocorrencia.
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var userService = new TokenService();
            var userLogin = userService.GetLoginFromToken(token);

            List<SmResinagem> ResinList = new();

            for (int i = lastNumber; i <= addResin.Quantidade; i++)
            {
                DV = string.Empty;
                SmResinagem resining = new SmResinagem();

                string nroSerie = addResin.NumeroOP + lastNumber.ToString().PadLeft(5, '0');
                DV = CalculaDV(nroSerie).ToString();
                nroSerie += DV;

                resining.SmReNroSerie = nroSerie;
                resining.SmReDataHora = DateTime.Now;
                resining.SmReMatUsuario = userLogin;
                resining.SmReEstacao = 1;

                ResinList.Add(resining);

                lastNumber++;
            }
            await _resinagemRepository.AddRange(ResinList);
            return Ok();
        }

        return BadRequest("Erro ao buscar OP.");
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpGet]
    public int CalculaDV(string StrNro)
    {
        byte[] ctDV = { 9, 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int iDV = 0;
        if (StrNro.Length != 11)
        {
            return -1;
        }
        for (int i = 0; i < 11; i++)
        {
            int ichr = Convert.ToInt32(StrNro[i]) - 48;
            if ((ichr < 0) || (ichr > 9))
            {
                return -1;
            }
            iDV += ichr * ctDV[i];
        }
        return (iDV % 10);              // Retorna DV entre 0...9
    }
}
