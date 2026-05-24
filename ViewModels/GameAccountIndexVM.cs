using Microsoft.AspNetCore.Mvc.Rendering;

namespace ShopAccPoly.ViewModels;

public class GameAccountIndexVM
{
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public string? Status { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

    public List<GameAccountListItemVM> Accounts { get; set; } = new();
}
