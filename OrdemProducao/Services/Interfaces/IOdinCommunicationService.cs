using OrdemProducao.Models;

namespace OrdemProducao.Services.Interfaces;

public interface IOdinCommunicationService
{
    OrdemProducaoOdin? GetOPOdin(string NroOP);
    ItemOdin? GetItemOdin(string NroOP, string itemName);
}
