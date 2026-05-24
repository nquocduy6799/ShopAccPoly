using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.Models;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Buy(int gameAccountId)
    {
        var account = await _context.GameAccounts
            .Include(item => item.GameCategory)
            .FirstOrDefaultAsync(item =>
                item.Id == gameAccountId &&
                item.IsActive &&
                !item.IsSold &&
                item.LoginType != null &&
                item.ProtectedAccountUsername != null &&
                item.ProtectedAccountPassword != null);
        var user = await _context.Users.FindAsync(_userManager.GetUserId(User)!);

        if (account is null)
        {
            return NotFound();
        }

        return View(new BuyConfirmationVM
        {
            Account = account,
            Balance = user?.Balance ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmBuy(int gameAccountId)
    {
        var userId = _userManager.GetUserId(User)!;
        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var account = await _context.GameAccounts
                .FirstOrDefaultAsync(item =>
                    item.Id == gameAccountId &&
                    item.IsActive &&
                    !item.IsSold &&
                    item.LoginType != null &&
                    item.ProtectedAccountUsername != null &&
                    item.ProtectedAccountPassword != null);
            var user = await _context.Users.FirstAsync(item => item.Id == userId);

            if (account is null)
            {
                TempData["Error"] = "Acc nay hien khong san sang de mua. Vui long chon acc khac.";
                return RedirectToAction("Index", "GameAccounts");
            }

            if (user.Balance < account.Price)
            {
                TempData["Error"] = "So du khong du. Vui long nap them tien.";
                return RedirectToAction("TopUp", "Wallet");
            }

            var balanceBefore = user.Balance;
            user.Balance -= account.Price;
            account.IsSold = true;
            account.UpdatedAt = DateTime.Now;

            var order = new Order
            {
                OrderCode = $"ORD{DateTime.Now:yyyyMMddHHmmssfff}{account.Id}",
                ApplicationUserId = userId,
                GameAccountId = account.Id,
                Amount = account.Price,
                Status = "Paid"
            };

            _context.Orders.Add(order);
            _context.WalletTransactions.Add(new WalletTransaction
            {
                ApplicationUserId = userId,
                Amount = -account.Price,
                Type = "Purchase",
                Status = "Success",
                BalanceBefore = balanceBefore,
                BalanceAfter = user.Balance,
                ReferenceCode = order.OrderCode,
                Note = $"Mua acc {account.Title}"
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Acc nay vua duoc mua hoac so du cua ban vua thay doi. So du khong bi tru cho giao dich that bai.";
            return RedirectToAction("Index", "GameAccounts");
        }
        catch (DbUpdateException exception) when (IsUniqueSaleConflict(exception))
        {
            TempData["Error"] = "Acc nay vua duoc mua boi khach hang khac. So du cua ban khong bi thay doi.";
            return RedirectToAction("Index", "GameAccounts");
        }
        catch (DbUpdateException exception) when (IsDeadlock(exception))
        {
            TempData["Error"] = "Giao dich dang bi xung dot. Vui long thu lai; so du cua ban khong bi thay doi.";
            return RedirectToAction("Index", "GameAccounts");
        }
        catch (SqlException exception) when (exception.Number == 1205)
        {
            TempData["Error"] = "Giao dich dang bi xung dot. Vui long thu lai; so du cua ban khong bi thay doi.";
            return RedirectToAction("Index", "GameAccounts");
        }
    }

    private static bool IsUniqueSaleConflict(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 2601 or 2627 };
    }

    private static bool IsDeadlock(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 1205 };
    }
}
