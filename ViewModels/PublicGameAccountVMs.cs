using Microsoft.AspNetCore.Mvc.Rendering;

namespace ShopAccPoly.ViewModels;

public class PublicGameAccountIndexVM
{
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public bool HotOnly { get; set; }

    public string? Sort { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

    public List<PublicGameAccountCardVM> Accounts { get; set; } = new();
}

public class PublicGameAccountCardVM
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? LoginType { get; set; }

    public decimal Price { get; set; }

    public string? ThumbnailUrl { get; set; }

    public bool IsHot { get; set; }
}
