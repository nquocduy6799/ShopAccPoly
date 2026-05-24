using System.ComponentModel.DataAnnotations;

namespace ShopAccPoly.ViewModels;

public class RegisterVM
{
    [Required(ErrorMessage = "Vui long nhap ho ten.")]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap email.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap mat khau.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long xac nhan mat khau.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mat khau xac nhan khong khop.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
