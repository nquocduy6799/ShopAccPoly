using System.ComponentModel.DataAnnotations;

namespace ShopAccPoly.ViewModels;

public class LoginVM
{
    [Required(ErrorMessage = "Vui long nhap email.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap mat khau.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
