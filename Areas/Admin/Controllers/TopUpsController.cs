using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.Models;

namespace ShopAccPoly.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public class TopUpsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TopUpsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? status = null)
    {
        var query = _context.CardTopUpRequests.Include(request => request.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(request => request.Status == status);
        }

        ViewBag.Status = status;
        return View(await query.OrderByDescending(request => request.CreatedAt).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var request = await _context.CardTopUpRequests
            .Include(item => item.User)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (request is null)
        {
            return NotFound();
        }

        if (request.Status != "Pending" || request.User is null)
        {
            TempData["Error"] = "Phieu nap da duoc xu ly truoc do.";
            return RedirectToAction(nameof(Index));
        }

        var before = request.User.Balance;
        request.User.Balance += request.DeclaredAmount;
        request.Status = "Approved";
        request.ProcessedAt = DateTime.Now;
        _context.WalletTransactions.Add(new WalletTransaction
        {
            ApplicationUserId = request.ApplicationUserId,
            Amount = request.DeclaredAmount,
            Type = "TopUp",
            Status = "Success",
            BalanceBefore = before,
            BalanceAfter = request.User.Balance,
            ReferenceCode = $"TOPUP-{request.Id}",
            Note = $"Nap the {request.Telco}"
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Da duyet nap tien va cong so du.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var request = await _context.CardTopUpRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        if (request.Status == "Pending")
        {
            request.Status = "Rejected";
            request.ProcessedAt = DateTime.Now;
            request.AdminNote = "Admin tu choi yeu cau nap the.";
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
