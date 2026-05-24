using ShopAccPoly.Models;

namespace ShopAccPoly.ViewModels;

public class BuyConfirmationVM
{
    public GameAccount Account { get; set; } = new();

    public decimal Balance { get; set; }

    public decimal RemainingBalance => Balance - Account.Price;

    public bool CanBuy => Balance >= Account.Price;
}

public class OrderDetailsVM
{
    public Order Order { get; set; } = new();

    public string AccountUsername { get; set; } = string.Empty;

    public string AccountPassword { get; set; } = string.Empty;
}

public class AdminGameAccountDetailsVM
{
    public GameAccount Account { get; set; } = new();

    public string AccountUsername { get; set; } = string.Empty;

    public string AccountPassword { get; set; } = string.Empty;
}
