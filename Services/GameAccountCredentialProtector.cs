using Microsoft.AspNetCore.DataProtection;

namespace ShopAccPoly.Services;

public class GameAccountCredentialProtector : IGameAccountCredentialProtector
{
    private readonly IDataProtector _protector;

    public GameAccountCredentialProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("ShopAccPoly.GameAccountCredentials.v1");
    }

    public string Protect(string plainText)
    {
        return _protector.Protect(plainText.Trim());
    }

    public string Unprotect(string protectedText)
    {
        return _protector.Unprotect(protectedText);
    }
}
