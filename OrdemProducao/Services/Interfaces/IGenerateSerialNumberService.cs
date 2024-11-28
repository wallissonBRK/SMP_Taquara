using OrdemProducao.Models;

namespace OrdemProducao.Services.Interfaces;

public interface IGenerateSerialNumberService
{
    List<ProductModel> GenerateSerialNumbers(string NroOP, char prefix, int quantity, out bool error);
}
