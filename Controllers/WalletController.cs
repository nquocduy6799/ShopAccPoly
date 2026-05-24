using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.Models;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Controllers;

[Authorize]
public class WalletController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WalletController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var user = await _context.Users.FindAsync(userId);
        if (user is null)
        {
            return Challenge();
        }

        return View(new WalletDashboardVM
        {
            Balance = user.Balance,
            SuccessfulTopUpTotal = await _context.WalletTransactions
                .Where(item => item.ApplicationUserId == userId && item.Type == "TopUp" && item.Status == "Success")
                .SumAsync(item => (decimal?)item.Amount) ?? 0,
            Transactions = await _context.WalletTransactions
                .Where(item => item.ApplicationUserId == userId)
                .OrderByDescending(item => item.CreatedAt)
                .Take(10)
                .ToListAsync()
        });
    }

    public IActionResult TopUp()
    {
        return View(new CardTopUpCreateVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TopUp(CardTopUpCreateVM model)
    {
        var allowedTelcos = new[] { "Viettel", "Mobifone", "Vinaphone" };
        var allowedAmounts = new[] { 10000m, 20000m, 50000m, 100000m, 200000m, 500000m };

        if (!allowedTelcos.Contains(model.Telco))
        {
            ModelState.AddModelError(nameof(model.Telco), "Nha mang khong hop le.");
        }

        if (!allowedAmounts.Contains(model.DeclaredAmount))
        {
            ModelState.AddModelError(nameof(model.DeclaredAmount), "Menh gia khong hop le.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new CardTopUpRequest
        {
            ApplicationUserId = _userManager.GetUserId(User)!,
            Telco = model.Telco,
            DeclaredAmount = model.DeclaredAmount,
            SerialMasked = MaskSecret(model.Serial),
            PinMasked = MaskSecret(model.Pin),
            Status = "Pending"
        };

        _context.CardTopUpRequests.Add(request);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yeu cau nap the da duoc gui va dang cho duyet.";
        return RedirectToAction(nameof(History));
    }

    public async Task<IActionResult> History()
    {
        var userId = _userManager.GetUserId(User)!;
        return View(await _context.CardTopUpRequests
            .Where(request => request.ApplicationUserId == userId)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync());
    }

    private static string MaskSecret(string value)
    {
        var trimmed = value.Trim();
        if (trimmed.Length <= 4)
        {
            return new string('*', trimmed.Length);
        }

        return $"{new string('*', trimmed.Length - 4)}{trimmed[^4..]}";
    }
}
