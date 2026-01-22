using Core.API.Modules.AML.Models;

namespace Core.API.Modules.AML.Services
{
    public interface IRiskscoreService
    {
        RiskscoreResponseDto AddressVerification(string asset, string address);
        RiskscoreResponseDto TransactionVerification(string address, string hash, string direction);
        RiskscoreResponseDto Recheck(string uid);
    }
}
