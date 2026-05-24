using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.Models;
using ShopAccPoly.Services;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGameAccountCredentialProtector _credentialProtector;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IGameAccountCredentialProtector credentialProtector,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _userManager = userManager;
        _credentialProtector = credentialProtector;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        return View(await _context.Orders
            .Include(order => order.GameAccount)
            .ThenInclude(account => account!.GameCategory)
            .Where(order => order.ApplicationUserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var order = await _context.Orders
            .Include(item => item.GameAccount)
            .ThenInclude(account => account!.GameCategory)
            .Include(item => item.GameAccount)
            .ThenInclude(account => account!.Images)
            .FirstOrDefaultAsync(item => item.Id == id && item.ApplicationUserId == userId);

        if (order is null)
        {
            return NotFound();
        }

        _logger.LogInformation("User {UserId} accessed delivered credentials for order {OrderId}.", userId, order.Id);

        return View(new OrderDetailsVM
        {
            Order = order,
            AccountUsername = UnprotectCredential(order.GameAccount?.ProtectedAccountUsername),
            AccountPassword = UnprotectCredential(order.GameAccount?.ProtectedAccountPassword)
        });
    }

    private string UnprotectCredential(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : _credentialProtector.Unprotect(value);
    }
}
