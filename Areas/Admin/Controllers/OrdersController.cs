using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;

namespace ShopAccPoly.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Orders
            .Include(order => order.User)
            .Include(order => order.GameAccount)
            .ThenInclude(account => account!.GameCategory)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync());
    }
}
