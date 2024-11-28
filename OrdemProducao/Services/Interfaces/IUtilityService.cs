namespace OrdemProducao.Services.Interfaces;

public interface IUtilityService
{
    int CalculaDV(string serialNumber, out bool valid);
}
