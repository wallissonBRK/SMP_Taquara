using OrdemProducao.Services.Interfaces;

namespace OrdemProducao.Services;

public class UtilityService : IUtilityService
{
    public int CalculaDV(string serialNumber, out bool valid)
    {
        serialNumber = serialNumber.Length == 12 ? serialNumber.Substring(1) : serialNumber;

        valid = true;
        byte[] ctDV = { 9, 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int iDV = 0;
        if (serialNumber.Length != 11)
        {
            valid = false;
            return -1;
        }
        for (int i = 0; i < 11; i++)
        {
            int ichr = Convert.ToInt32(serialNumber[i]) - 48;
            if ((ichr < 0) || (ichr > 9))
            {
                valid = false;
                return -1;
            }
            iDV += (ichr * ctDV[i]);
        }
        return (iDV % 10);
    }
}
