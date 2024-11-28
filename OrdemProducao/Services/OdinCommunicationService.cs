using Oracle.ManagedDataAccess.Client;
using OrdemProducao.Models;
using OrdemProducao.Services.Interfaces;
using System.Configuration;
using System.Data;

namespace OrdemProducao.Services;

public class OdinCommunicationService : IOdinCommunicationService
{
    private readonly string _connectionString;

    public OdinCommunicationService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OdinConnection")!;
    }

    public OrdemProducaoOdin? GetOPOdin(string NroOP)
    {
        using OracleConnection connectionOdin = new(_connectionString);

        string param = "DATA, COD_RESPONSAVEL, STATUS_ORDEM_PRODUCAO, COD_AGENTE";
        using OracleCommand commandOP = new("SELECT " + param + " FROM ODIN_MGE.ORDEM_PRODUCAO WHERE NRO_ORDEM_PRODUCAO = :NroOP", connectionOdin);

        commandOP.Parameters.Add(new OracleParameter("NroOP", NroOP));
        connectionOdin.Open();

        using OracleDataAdapter adapterOP = new(commandOP);

        DataSet dataSetOP = new();
        adapterOP.Fill(dataSetOP);

        if (dataSetOP.Tables.Count == 0 || dataSetOP.Tables[0].Rows.Count == 0)
            return null;

        DataRow row = dataSetOP.Tables[0].Rows[0];
        OrdemProducaoOdin ordemProducao = new()
        {
            DATA = Convert.ToDateTime(row["DATA"]),
            COD_RESPONSAVEL = row["COD_RESPONSAVEL"].ToString(),
            STATUS_ORDEM_PRODUCAO = row["STATUS_ORDEM_PRODUCAO"].ToString(),
            COD_AGENTE = row["COD_AGENTE"].ToString()
        };

        return ordemProducao;
    }

    public ItemOdin? GetItemOdin(string NroOP, string itemName)
    {
        using OracleConnection connectionOdin = new(_connectionString);

        string param = "COD_ITEM, QTD_PRODUZIR, LOTE";
        using OracleCommand commandItem = new("SELECT " + param + " FROM ODIN_MGE.ITEM_ORDEM_PRODUCAO WHERE NRO_ORDEM_PRODUCAO = :NroOP", connectionOdin);

        commandItem.Parameters.Add(new OracleParameter("NroOP", NroOP));
        connectionOdin.Open();

        using OracleDataAdapter adapterItem = new(commandItem);

        DataSet dataSetItem = new();
        adapterItem.Fill(dataSetItem);

        if (dataSetItem.Tables.Count == 0 || dataSetItem.Tables[0].Rows.Count == 0)
            return null;

        OracleCommand commandItemDesc = new("SELECT DESCRICAO FROM ODIN_MGE.ITEM WHERE COD_ITEM = :COD_ITEM AND DESCRICAO LIKE '%' || :ItemName || '%'", connectionOdin);
        ItemOdin itemOdin = new();

        foreach (DataRow row in dataSetItem.Tables[0].Rows)
        {
            // Limpa os parâmetros antes de adicionar novos
            commandItemDesc.Parameters.Clear();

            commandItemDesc.Parameters.Add(new OracleParameter("COD_ITEM", row["COD_ITEM"].ToString()));
            commandItemDesc.Parameters.Add(new OracleParameter("ItemName", itemName));

            OracleDataAdapter adapterItemDesc = new(commandItemDesc);
            DataSet dataSetItemDesc = new();
            adapterItemDesc.Fill(dataSetItemDesc);

            if (dataSetItemDesc.Tables.Count == 0 || dataSetItemDesc.Tables[0].Rows.Count == 0)
                continue;

            else
            {
                DataRow rowDesc = dataSetItemDesc.Tables[0].Rows[0];

                itemOdin.COD_ITEM = row["COD_ITEM"].ToString();
                itemOdin.QTD_PRODUZIR = (short?)Convert.ToDecimal(row["QTD_PRODUZIR"].ToString());
                itemOdin.LOTE = (short?)Convert.ToDecimal(row["LOTE"].ToString());
                itemOdin.DESCRICAO = rowDesc["DESCRICAO"].ToString();
                break;
            }
        }

        return itemOdin;
    }
}
