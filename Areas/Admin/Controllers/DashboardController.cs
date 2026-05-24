using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardVM
        {
            TotalAccounts = await _context.GameAccounts.CountAsync(),
            AvailableAccounts = await _context.GameAccounts.CountAsync(account => account.IsActive && !account.IsSold),
            SoldAccounts = await _context.GameAccounts.CountAsync(account => account.IsSold),
            HotAccounts = await _context.GameAccounts.CountAsync(account => account.IsHot),
            CategoryCount = await _context.GameCategories.CountAsync(category => category.IsActive)
        };

        return View(model);
    }
}
