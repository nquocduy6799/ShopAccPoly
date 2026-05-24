using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ShopAccPoly.ViewModels;

public class GameAccountCreateVM
{
    [Required(ErrorMessage = "Vui long nhap ma so acc.")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui long chon danh muc game.")]
    public int GameCategoryId { get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "Tien VND phai lon hon 0.")]
    public decimal Price { get; set; }

    public decimal? OldPrice { get; set; }

    public string? Rank { get; set; }

    public string? Server { get; set; }

    public string? LoginType { get; set; }

    public string? AccountUsername { get; set; }

    public string? AccountPassword { get; set; }

    public string? Description { get; set; }

    public string? DetailInfo { get; set; }

    public bool IsHot { get; set; }

    public bool IsActive { get; set; } = true;

    public IFormFile? ThumbnailFile { get; set; }

    public List<IFormFile>? ImageFiles { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}
