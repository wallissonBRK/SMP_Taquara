using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using OrdemProducao.Repositories;
using OrdemProducao.Models;
using Microsoft.AspNetCore.Authorization;


namespace OrdemProducao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdemProducaoController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly IOrdemProducaoRepository ordemProducaoRepository;
        private readonly ILoteRepository loteRepository;
        private readonly INucleoRepository nucleoRepository;
        private readonly IProdutoRepository produtoRepository;
        private readonly ICaboRepository caboRepository;

        public OrdemProducaoController(IConfiguration configuration, IOrdemProducaoRepository ordemProducaoRepository, ILoteRepository loteRepository, INucleoRepository nucleoRepository, IProdutoRepository produtoRepository, ICaboRepository caboRepository)
        {
            _connectionString = configuration.GetConnectionString("OdinConnection");
            this.ordemProducaoRepository = ordemProducaoRepository;
            this.loteRepository = loteRepository;
            this.nucleoRepository = nucleoRepository;
            this.produtoRepository = produtoRepository;
            this.caboRepository = caboRepository;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("OPOdin")]
        public OrdemProducaoOdin GetOPOdin(string NroOP)
        {
            using (OracleConnection connectionOdin = new OracleConnection(_connectionString))
            {
                string param = "DATA, COD_RESPONSAVEL, STATUS_ORDEM_PRODUCAO, COD_AGENTE";
                using (OracleCommand commandOP = new OracleCommand("SELECT " + param + " FROM ODIN_MGE.ORDEM_PRODUCAO WHERE NRO_ORDEM_PRODUCAO = :NroOP", connectionOdin))
                {
                    commandOP.Parameters.Add(new OracleParameter("NroOP", NroOP));
                    connectionOdin.Open();
                    using (OracleDataAdapter adapterOP = new OracleDataAdapter(commandOP))
                    {
                        DataSet dataSetOP = new DataSet();
                        adapterOP.Fill(dataSetOP);

                        if (dataSetOP.Tables.Count == 0 || dataSetOP.Tables[0].Rows.Count == 0)
                            return null;

                        DataRow row = dataSetOP.Tables[0].Rows[0];
                        OrdemProducaoOdin ordemProducao = new OrdemProducaoOdin
                        {
                            DATA = Convert.ToDateTime(row["DATA"]),
                            COD_RESPONSAVEL = row["COD_RESPONSAVEL"].ToString(),
                            STATUS_ORDEM_PRODUCAO = row["STATUS_ORDEM_PRODUCAO"].ToString(),
                            COD_AGENTE = row["COD_AGENTE"].ToString()
                        };

                        return ordemProducao;
                    }
                }
            }
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("ItemOdin")]
        public ItemOdin GetItemOdin(string NroOP)
        {
            using (OracleConnection connectionOdin = new(_connectionString))
            {
                string param = "COD_ITEM, QTD_PRODUZIR, LOTE";
                using (OracleCommand commandItem = new("SELECT " + param + " FROM ODIN_MGE.ITEM_ORDEM_PRODUCAO WHERE NRO_ORDEM_PRODUCAO = :NroOP", connectionOdin))
                {
                    commandItem.Parameters.Add(new OracleParameter("NroOP", NroOP));
                    connectionOdin.Open();
                    using (OracleDataAdapter adapterItem = new OracleDataAdapter(commandItem))
                    {
                        DataSet dataSetItem = new DataSet();
                        adapterItem.Fill(dataSetItem);

                        if (dataSetItem.Tables.Count == 0 || dataSetItem.Tables[0].Rows.Count == 0)
                            return null;

                        DataRow row = dataSetItem.Tables[0].Rows[0];

                        OracleCommand commandItemDesc = new("SELECT DESCRICAO FROM ODIN_MGE.ITEM WHERE COD_ITEM = :COD_ITEM", connectionOdin);
                        commandItemDesc.Parameters.Add(new OracleParameter("COD_ITEM", row["COD_ITEM"].ToString()));
                        OracleDataAdapter adapterItemDesc = new(commandItemDesc);
                        DataSet dataSetItemDesc = new();
                        adapterItemDesc.Fill(dataSetItemDesc);
                        DataRow rowDesc = dataSetItemDesc.Tables[0].Rows[0];

                        ItemOdin itemOdin = new ItemOdin
                        {
                            COD_ITEM = row["COD_ITEM"].ToString(),
                            QTD_PRODUZIR = (short?)Convert.ToDecimal(row["QTD_PRODUZIR"].ToString()),
                            LOTE = (short?)Convert.ToDecimal(row["LOTE"].ToString()),
                            DESCRICAO = rowDesc["DESCRICAO"].ToString()
                        };

                        return itemOdin;
                    }
                }
            }
        }

        [Authorize]
        [HttpPost("OP")]
        public async Task<IActionResult> PostOP([FromBody] OPModel OP)
        {
            SmOrdemproducao ordemProducao = new();
            SmLote lote = new();

            short QtdPorCaixa = Convert.ToInt16(OP.QtdPorCaixa);

            OP.NroOP = OP.NroOP.PadLeft(6, '0');

            var OPEncontrada = await ordemProducaoRepository.GetOP(OP.NroOP);

            if (OPEncontrada != null)
                return BadRequest("OP já cadastrada");

            var OPOdin = GetOPOdin(OP.NroOP);

            if (OPOdin == null)
                return NotFound("OP não cadastrada no Odin");

            var ItemOdin = GetItemOdin(OP.NroOP);

            if (ItemOdin == null)
                return NotFound("Item não cadastrado no Odin");

            ordemProducao.SmOpNumero = OP.NroOP;
            ordemProducao.SmOpData = OPOdin.DATA;
            ordemProducao.SmOpQuantidade = ItemOdin.QTD_PRODUZIR;
            ordemProducao.SmOpQtdPorCaixa = Convert.ToByte(QtdPorCaixa);
            ordemProducao.SmOpAgenteEntrega = Convert.ToInt32(OPOdin.COD_AGENTE);

            await ordemProducaoRepository.AddOP(ordemProducao);

            short? sequentialNumberLote = await loteRepository.GetLastBatch();

            if (Convert.ToInt32(OP.QtdPorCaixa) != 0)
            {
                var qtdLotes = Convert.ToInt32(Math.Ceiling((double)ItemOdin.QTD_PRODUZIR / QtdPorCaixa));
                int qtdRestante = (int)(ItemOdin.QTD_PRODUZIR % QtdPorCaixa);


                for (int i = 1; i <= qtdLotes; i++)
                {
                    lote.SmLtId = 0;
                    lote.SmLtNumero = (short?)((sequentialNumberLote == null ? 0 : sequentialNumberLote) + i);
                    lote.SmLtNroOp = OP.NroOP;
                    lote.SmLtQuantidade = (short?)(qtdRestante > 0 && i == qtdLotes ? qtdRestante : QtdPorCaixa);
                    lote.SmLtDataHora = DateTime.Now;
                    lote.SmLtNroLoteOdin = ItemOdin.LOTE;
                    await loteRepository.AddBatch(lote);
                }
                await AddProductByBatch(OP.NroOP, qtdLotes, QtdPorCaixa, ItemOdin.QTD_PRODUZIR);
            }
            else
            {
                lote.SmLtId = 0;
                lote.SmLtNumero = sequentialNumberLote == null ? 1 : sequentialNumberLote;
                lote.SmLtNroOp = OP.NroOP;
                lote.SmLtQuantidade = ItemOdin.QTD_PRODUZIR;
                lote.SmLtDataHora = DateTime.Now;
                lote.SmLtNroLoteOdin = ItemOdin.LOTE;
                await loteRepository.AddBatch(lote);

                await AddProductByBatch(OP.NroOP, 1, (int)ItemOdin.QTD_PRODUZIR, ItemOdin.QTD_PRODUZIR);
            }
            return Ok("Dados cadastrados com sucesso");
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

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet]
        public async Task AddProductByBatch(string NroOP, int qtdBatchs, int QtdPorCaixa, short? totalProdutos)
        {
            string StrNumSerieSM, StrNumSerieSMProd, StrNumSerieSMCable, StrNumSerieSMCore, StrSequential = "";
            int DVProd, DVCable, DVCore;
            int sequentialNumber = 1;

            List<SmProduto> ProductList = new();
            List<SmNucleo> CoreList = new();
            List<SmCabo> CableList = new();

            short? lastBatch = await loteRepository.GetLastBatch();
            lastBatch = lastBatch == null ? 1 : lastBatch;

            for (int nroBatch = 1; nroBatch <= qtdBatchs; nroBatch++)
            {
                for (int i = 1; i <= QtdPorCaixa; i++)
                {
                    SmProduto product = new();
                    SmNucleo core = new();
                    SmCabo cable = new();

                    StrSequential = sequentialNumber.ToString().PadLeft(5, '0');
                    StrNumSerieSM = NroOP + StrSequential;

                    DVProd = CalculaDV(StrNumSerieSM);
                    StrNumSerieSMProd = StrNumSerieSM + DVProd.ToString();

                    DVCable = CalculaDV(StrNumSerieSM);
                    StrNumSerieSMCable = StrNumSerieSM + DVCable.ToString();

                    DVCore = CalculaDV(StrNumSerieSM);
                    StrNumSerieSMCore = StrNumSerieSM + DVCore.ToString();

                    product.SmPdId = 0;
                    product.SmPdNroSerie = StrNumSerieSMProd;
                    product.SmPdNroLote = QtdPorCaixa == totalProdutos ? lastBatch : (short)(lastBatch - qtdBatchs + nroBatch);
                    product.SmPdStsTenAplicada = 3;
                    product.SmPdStsResina = 3;
                    product.SmPdStsEpm = 3;
                    product.SmPdStsMarcaLaser = 3;
                    product.SmPdStsEmbalagem = 3;

                    core.SmNcId = 0;
                    core.SmNcNroSerie = StrNumSerieSMCore;
                    cable.SmCbId = 0;
                    cable.SmCbNroSerie = StrNumSerieSMCable;

                    sequentialNumber++;

                    // Adiciona registros nas respectivas listas
                    ProductList.Add(product);
                    CoreList.Add(core);
                    CableList.Add(cable);

                    if (sequentialNumber > totalProdutos)
                    {
                        break; // Sai do loop interno se já tiver salvado todos os produtos
                    }
                }
            }
            // Adiciona um lote de registro ao banco de dados
            await produtoRepository.AddRange(ProductList);
            await nucleoRepository.AddRange(CoreList);
            await caboRepository.AddRange(CableList);
        }

        [HttpGet("OP")]
        public async Task<IActionResult> GetOP(string NroOP)
        {
            NroOP = NroOP.PadLeft(6, '0');
            var OPEncontrada = await ordemProducaoRepository.GetOP(NroOP);
            Message aviso = new Message();
            aviso.FoundOP = false;

            if (OPEncontrada != null)
            {
                aviso.Text = "OP já cadastrada na base de dados";
                aviso.FoundOP = true;
            }
            else
            {
                aviso.Text = "OP encontrada no Odin";
            }
            var OPOdin = GetOPOdin(NroOP);

            if (OPOdin == null)
            {
                aviso.Text = "OP não cadastrada no Odin";
                return NotFound(aviso);
            }

            var ItemOdin = GetItemOdin(NroOP);

            if (ItemOdin == null)
            {
                aviso.Text = "Item não cadastrado no Odin";
                return NotFound(aviso);
            }

            return Ok(new { Aviso = aviso, OP = OPOdin, Item = ItemOdin });

        }
    }
}
