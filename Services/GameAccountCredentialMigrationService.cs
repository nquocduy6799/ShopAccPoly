using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Data;

namespace ShopAccPoly.Services;

public class GameAccountCredentialMigrationService
{
    private readonly ApplicationDbContext _context;
    private readonly IGameAccountCredentialProtector _protector;
    private readonly ILogger<GameAccountCredentialMigrationService> _logger;

    public GameAccountCredentialMigrationService(
        ApplicationDbContext context,
        IGameAccountCredentialProtector protector,
        ILogger<GameAccountCredentialMigrationService> logger)
    {
        _context = context;
        _protector = protector;
        _logger = logger;
    }

    public async Task ProtectLegacyCredentialsAsync()
    {
        var accounts = await _context.GameAccounts
            .Where(account =>
                account.LegacyAccountUsername != null ||
                account.LegacyAccountPassword != null ||
                (account.IsActive &&
                    (account.ProtectedAccountUsername == null ||
                     account.ProtectedAccountPassword == null ||
                     account.LoginType == null)))
            .ToListAsync();

        if (accounts.Count == 0)
        {
            return;
        }

        foreach (var account in accounts)
        {
            if (string.IsNullOrWhiteSpace(account.ProtectedAccountUsername) &&
                !string.IsNullOrWhiteSpace(account.LegacyAccountUsername))
            {
                account.ProtectedAccountUsername = _protector.Protect(account.LegacyAccountUsername);
            }

            if (string.IsNullOrWhiteSpace(account.ProtectedAccountPassword) &&
                !string.IsNullOrWhiteSpace(account.LegacyAccountPassword))
            {
                account.ProtectedAccountPassword = _protector.Protect(account.LegacyAccountPassword);
            }

            account.LegacyAccountUsername = null;
            account.LegacyAccountPassword = null;

            if (account.IsActive && !HasDeliveryCredentials(account))
            {
                account.IsActive = false;
                account.UpdatedAt = DateTime.Now;
                _logger.LogWarning("Game account {GameAccountId} was hidden because delivery credentials are incomplete.", account.Id);
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Protected legacy credentials for {Count} game account records.", accounts.Count);
    }

    private static bool HasDeliveryCredentials(Models.GameAccount account)
    {
        return !string.IsNullOrWhiteSpace(account.LoginType) &&
               !string.IsNullOrWhiteSpace(account.ProtectedAccountUsername) &&
               !string.IsNullOrWhiteSpace(account.ProtectedAccountPassword);
    }
}
