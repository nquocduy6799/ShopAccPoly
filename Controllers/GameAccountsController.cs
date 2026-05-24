using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Controllers;

public class GameAccountsController : Controller
{
    private readonly ApplicationDbContext _context;

    public GameAccountsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, bool hotOnly = false, string? sort = null)
    {
        var query = _context.GameAccounts
            .Include(account => account.GameCategory)
            .Where(account =>
                account.IsActive &&
                !account.IsSold &&
                account.LoginType != null &&
                account.ProtectedAccountUsername != null &&
                account.ProtectedAccountPassword != null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(account => account.Title.Contains(search.Trim()));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(account => account.GameCategoryId == categoryId.Value);
        }

        if (hotOnly)
        {
            query = query.Where(account => account.IsHot);
        }

        query = sort switch
        {
            "price-asc" => query.OrderBy(account => account.Price),
            "price-desc" => query.OrderByDescending(account => account.Price),
            _ => query.OrderByDescending(account => account.CreatedAt)
        };

        return View(new PublicGameAccountIndexVM
        {
            Search = search,
            CategoryId = categoryId,
            HotOnly = hotOnly,
            Sort = sort,
            Categories = await _context.GameCategories
                .Where(category => category.IsActive)
                .OrderBy(category => category.Name)
                .Select(category => new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.Name,
                    Selected = categoryId == category.Id
                })
                .ToListAsync(),
            Accounts = await query.Select(account => new PublicGameAccountCardVM
            {
                Id = account.Id,
                Code = account.Title,
                CategoryName = account.GameCategory == null ? string.Empty : account.GameCategory.Name,
                LoginType = account.LoginType,
                Price = account.Price,
                ThumbnailUrl = account.ThumbnailUrl,
                IsHot = account.IsHot
            }).ToListAsync()
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var account = await _context.GameAccounts
            .Include(item => item.GameCategory)
            .Include(item => item.Images)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive &&
                !item.IsSold &&
                item.LoginType != null &&
                item.ProtectedAccountUsername != null &&
                item.ProtectedAccountPassword != null);

        return account is null ? NotFound() : View(account);
    }
}
