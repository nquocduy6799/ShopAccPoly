using System.ComponentModel.DataAnnotations;
using ShopAccPoly.Models;

namespace ShopAccPoly.ViewModels;

public class WalletDashboardVM
{
    public decimal Balance { get; set; }

    public decimal SuccessfulTopUpTotal { get; set; }

    public List<WalletTransaction> Transactions { get; set; } = new();
}

public class CardTopUpCreateVM
{
    [Required(ErrorMessage = "Vui long chon nha mang.")]
    public string Telco { get; set; } = string.Empty;

    [Range(10000, 500000, ErrorMessage = "Vui long chon menh gia.")]
    public decimal DeclaredAmount { get; set; }

    [Required(ErrorMessage = "Vui long nhap serial.")]
    [MinLength(6)]
    public string Serial { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap ma the.")]
    [MinLength(6)]
    public string Pin { get; set; } = string.Empty;
}
