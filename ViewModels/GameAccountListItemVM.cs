namespace ShopAccPoly.ViewModels;

public class GameAccountListItemVM
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string GameCategoryName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? ThumbnailUrl { get; set; }

    public bool IsSold { get; set; }

    public bool IsHot { get; set; }

    public bool IsActive { get; set; }
}
