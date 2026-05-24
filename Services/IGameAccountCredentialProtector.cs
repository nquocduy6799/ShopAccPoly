namespace ShopAccPoly.Services;

public interface IGameAccountCredentialProtector
{
    string Protect(string plainText);

    string Unprotect(string protectedText);
}
