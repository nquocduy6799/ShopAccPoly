using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;
using ShopAccPoly.Models;
using ShopAccPoly.Services;
using ShopAccPoly.ViewModels;

namespace ShopAccPoly.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public class GameAccountsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IGameAccountCredentialProtector _credentialProtector;
    private readonly ILogger<GameAccountsController> _logger;

    public GameAccountsController(
        ApplicationDbContext context,
        ICloudinaryService cloudinaryService,
        IGameAccountCredentialProtector credentialProtector,
        ILogger<GameAccountsController> logger)
    {
        _context = context;
        _cloudinaryService = cloudinaryService;
        _credentialProtector = credentialProtector;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? status)
    {
        var query = _context.GameAccounts
            .Include(account => account.GameCategory)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(account => account.Title.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(account => account.GameCategoryId == categoryId.Value);
        }

        query = status switch
        {
            "available" => query.Where(account => account.IsActive && !account.IsSold),
            "sold" => query.Where(account => account.IsSold),
            "hidden" => query.Where(account => !account.IsActive),
            "hot" => query.Where(account => account.IsHot),
            _ => query
        };

        var model = new GameAccountIndexVM
        {
            Search = search,
            CategoryId = categoryId,
            Status = status,
            Categories = await BuildCategoryOptionsAsync(categoryId),
            Accounts = await query
                .OrderByDescending(account => account.CreatedAt)
                .Select(account => new GameAccountListItemVM
                {
                    Id = account.Id,
                    Title = account.Title,
                    GameCategoryName = account.GameCategory == null ? string.Empty : account.GameCategory.Name,
                    Price = account.Price,
                    ThumbnailUrl = account.ThumbnailUrl,
                    IsSold = account.IsSold,
                    IsHot = account.IsHot,
                    IsActive = account.IsActive
                })
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var account = await _context.GameAccounts
            .Include(item => item.GameCategory)
            .Include(item => item.Images)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (account is null)
        {
            return NotFound();
        }

        _logger.LogInformation("Admin {AdminName} accessed credentials for game account {GameAccountId}.", User.Identity?.Name, account.Id);

        return View(new AdminGameAccountDetailsVM
        {
            Account = account,
            AccountUsername = UnprotectCredential(account.ProtectedAccountUsername),
            AccountPassword = UnprotectCredential(account.ProtectedAccountPassword)
        });
    }

    public async Task<IActionResult> Create()
    {
        return View(new GameAccountCreateVM
        {
            Title = await GenerateNextAccountCodeAsync(),
            Categories = await BuildCategoryOptionsAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GameAccountCreateVM model)
    {
        if (model.ThumbnailFile is null)
        {
            ModelState.AddModelError(nameof(model.ThumbnailFile), "Vui long chon anh dai dien.");
        }

        ValidateSaleReadiness(model, false, false);

        if (!ModelState.IsValid)
        {
            model.Categories = await BuildCategoryOptionsAsync(model.GameCategoryId);
            return View(model);
        }

        if (await IsAccountCodeDuplicatedAsync(model.Title))
        {
            ModelState.AddModelError(nameof(model.Title), "Ma so acc da ton tai.");
            model.Categories = await BuildCategoryOptionsAsync(model.GameCategoryId);
            return View(model);
        }

        try
        {
            var accountCode = NormalizeAccountCode(model.Title);
            var thumbnail = await _cloudinaryService.UploadImageAsync(model.ThumbnailFile!, "shopaccpoly/accounts");
            var account = new GameAccount
            {
                Title = accountCode,
                GameCategoryId = model.GameCategoryId,
                Price = model.Price,
                LoginType = model.LoginType,
                ProtectedAccountUsername = ProtectCredential(model.AccountUsername),
                ProtectedAccountPassword = ProtectCredential(model.AccountPassword),
                Description = model.Description,
                DetailInfo = model.DetailInfo,
                ThumbnailUrl = thumbnail.Url,
                IsHot = model.IsHot,
                IsActive = model.IsActive
            };

            AddUploadedImages(account, thumbnail, true);
            await UploadDetailImagesAsync(account, model.ImageFiles);

            _context.GameAccounts.Add(account);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Categories = await BuildCategoryOptionsAsync(model.GameCategoryId);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var account = await _context.GameAccounts
            .Include(item => item.Images)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (account is null)
        {
            return NotFound();
        }

        return View(new GameAccountEditVM
        {
            Id = account.Id,
            Title = account.Title,
            GameCategoryId = account.GameCategoryId,
            Price = account.Price,
            LoginType = account.LoginType,
            Description = account.Description,
            DetailInfo = account.DetailInfo,
            IsHot = account.IsHot,
            IsActive = account.IsActive,
            IsSold = account.IsSold,
            HasStoredCredentials = HasDeliveryCredentials(account),
            ExistingThumbnailUrl = account.ThumbnailUrl,
            ExistingImages = account.Images
                .Where(image => !image.IsThumbnail)
                .Select(image => new GameAccountImageVM { Id = image.Id, ImageUrl = image.ImageUrl })
                .ToList(),
            Categories = await BuildCategoryOptionsAsync(account.GameCategoryId)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GameAccountEditVM model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var account = await _context.GameAccounts
            .Include(item => item.Images)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (account is null)
        {
            return NotFound();
        }

        ValidateSaleReadiness(
            model,
            !string.IsNullOrWhiteSpace(account.ProtectedAccountUsername),
            !string.IsNullOrWhiteSpace(account.ProtectedAccountPassword));

        if (!ModelState.IsValid)
        {
            await PopulateEditListsAsync(model, account);
            return View(model);
        }

        if (await IsAccountCodeDuplicatedAsync(model.Title, account.Id))
        {
            ModelState.AddModelError(nameof(model.Title), "Ma so acc da ton tai.");
            await PopulateEditListsAsync(model, account);
            return View(model);
        }

        try
        {
            account.Title = NormalizeAccountCode(model.Title);
            account.GameCategoryId = model.GameCategoryId;
            account.Price = model.Price;
            account.LoginType = model.LoginType;
            if (!string.IsNullOrWhiteSpace(model.AccountUsername))
            {
                account.ProtectedAccountUsername = _credentialProtector.Protect(model.AccountUsername);
            }

            if (!string.IsNullOrWhiteSpace(model.AccountPassword))
            {
                account.ProtectedAccountPassword = _credentialProtector.Protect(model.AccountPassword);
            }
            account.Description = model.Description;
            account.DetailInfo = model.DetailInfo;
            account.IsHot = model.IsHot;
            account.IsActive = model.IsActive;
            account.IsSold = model.IsSold;
            account.UpdatedAt = DateTime.Now;

            if (model.ThumbnailFile is not null)
            {
                var thumbnail = await _cloudinaryService.UploadImageAsync(model.ThumbnailFile, "shopaccpoly/accounts");
                account.ThumbnailUrl = thumbnail.Url;
                AddUploadedImages(account, thumbnail, true);
            }

            if (model.DeleteImageIds.Count > 0)
            {
                var deletedImages = account.Images.Where(image => model.DeleteImageIds.Contains(image.Id)).ToList();
                _context.GameAccountImages.RemoveRange(deletedImages);
            }

            await UploadDetailImagesAsync(account, model.ImageFiles);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateEditListsAsync(model, account);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var account = await _context.GameAccounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        if (!account.IsActive && !HasDeliveryCredentials(account))
        {
            TempData["Error"] = "Khong the hien thi acc de ban vi chua co du thong tin ban giao.";
            return RedirectToAction(nameof(Index));
        }

        account.IsActive = !account.IsActive;
        account.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleHot(int id)
    {
        var account = await _context.GameAccounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        account.IsHot = !account.IsHot;
        account.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsSold(int id)
    {
        var account = await _context.GameAccounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        account.IsSold = !account.IsSold;
        account.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> BuildCategoryOptionsAsync(int? selectedId = null)
    {
        return await _context.GameCategories
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => new SelectListItem
            {
                Value = category.Id.ToString(),
                Text = category.Name,
                Selected = selectedId == category.Id
            })
            .ToListAsync();
    }

    private async Task UploadDetailImagesAsync(GameAccount account, List<IFormFile>? files)
    {
        if (files is null)
        {
            return;
        }

        foreach (var file in files.Where(file => file.Length > 0))
        {
            var image = await _cloudinaryService.UploadImageAsync(file, "shopaccpoly/accounts");
            AddUploadedImages(account, image, false);
        }
    }

    private static void AddUploadedImages(GameAccount account, ImageUploadResult upload, bool isThumbnail)
    {
        account.Images.Add(new GameAccountImage
        {
            ImageUrl = upload.Url,
            PublicId = upload.PublicId,
            IsThumbnail = isThumbnail
        });
    }

    private async Task PopulateEditListsAsync(GameAccountEditVM model, GameAccount account)
    {
        model.Categories = await BuildCategoryOptionsAsync(model.GameCategoryId);
        model.ExistingThumbnailUrl = account.ThumbnailUrl;
        model.HasStoredCredentials = HasDeliveryCredentials(account);
        model.ExistingImages = account.Images
            .Where(image => !image.IsThumbnail)
            .Select(image => new GameAccountImageVM { Id = image.Id, ImageUrl = image.ImageUrl })
            .ToList();
    }

    private async Task<bool> IsAccountCodeDuplicatedAsync(string accountCode, int? exceptId = null)
    {
        var normalizedCode = NormalizeAccountCode(accountCode);
        return await _context.GameAccounts.AnyAsync(account =>
            account.Title == normalizedCode && (!exceptId.HasValue || account.Id != exceptId.Value));
    }

    private static string NormalizeAccountCode(string accountCode)
    {
        return accountCode.Trim().ToUpperInvariant();
    }

    private void ValidateSaleReadiness(GameAccountCreateVM model, bool hasUsername, bool hasPassword)
    {
        if (!model.IsActive)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(model.LoginType))
        {
            ModelState.AddModelError(nameof(model.LoginType), "Vui long chon phuong thuc dang nhap truoc khi hien thi acc.");
        }

        if (!hasUsername && string.IsNullOrWhiteSpace(model.AccountUsername))
        {
            ModelState.AddModelError(nameof(model.AccountUsername), "Vui long nhap tai khoan ban giao truoc khi hien thi acc.");
        }

        if (!hasPassword && string.IsNullOrWhiteSpace(model.AccountPassword))
        {
            ModelState.AddModelError(nameof(model.AccountPassword), "Vui long nhap mat khau ban giao truoc khi hien thi acc.");
        }
    }

    private string? ProtectCredential(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : _credentialProtector.Protect(value);
    }

    private string UnprotectCredential(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : _credentialProtector.Unprotect(value);
    }

    private static bool HasDeliveryCredentials(GameAccount account)
    {
        return !string.IsNullOrWhiteSpace(account.LoginType) &&
               !string.IsNullOrWhiteSpace(account.ProtectedAccountUsername) &&
               !string.IsNullOrWhiteSpace(account.ProtectedAccountPassword);
    }

    private async Task<string> GenerateNextAccountCodeAsync()
    {
        var codes = await _context.GameAccounts
            .Where(account => account.Title.StartsWith("MS"))
            .Select(account => account.Title)
            .ToListAsync();

        var maxNumber = codes
            .Select(code => int.TryParse(code[2..], out var number) ? number : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"MS{maxNumber + 1:0000}";
    }
}
