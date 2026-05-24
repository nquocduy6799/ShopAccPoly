using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ShopAccPoly.ViewModels;

public class GameAccountEditVM : GameAccountCreateVM
{
    public int Id { get; set; }

    public string? ExistingThumbnailUrl { get; set; }

    public bool IsSold { get; set; }

    public bool HasStoredCredentials { get; set; }

    public List<GameAccountImageVM> ExistingImages { get; set; } = new();

    public List<int> DeleteImageIds { get; set; } = new();
}

public class GameAccountImageVM
{
    public int Id { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;
}
