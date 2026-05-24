using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Models;

namespace ShopAccPoly.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameCategory> GameCategories => Set<GameCategory>();

    public DbSet<GameAccount> GameAccounts => Set<GameAccount>();

    public DbSet<GameAccountImage> GameAccountImages => Set<GameAccountImage>();

    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

    public DbSet<CardTopUpRequest> CardTopUpRequests => Set<CardTopUpRequest>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<GameCategory>()
            .HasIndex(category => category.Slug)
            .IsUnique()
            .HasFilter("[Slug] IS NOT NULL");

        builder.Entity<GameAccount>()
            .HasIndex(account => account.Title)
            .IsUnique();

        builder.Entity<GameAccount>()
            .Property(account => account.LegacyAccountUsername)
            .HasColumnName("AccountUsername")
            .HasMaxLength(200);

        builder.Entity<GameAccount>()
            .Property(account => account.LegacyAccountPassword)
            .HasColumnName("AccountPassword")
            .HasMaxLength(200);

        builder.Entity<GameAccount>()
            .HasOne(account => account.GameCategory)
            .WithMany(category => category.GameAccounts)
            .HasForeignKey(account => account.GameCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<GameAccountImage>()
            .HasOne(image => image.GameAccount)
            .WithMany(account => account.Images)
            .HasForeignKey(image => image.GameAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<WalletTransaction>()
            .HasOne(transaction => transaction.User)
            .WithMany(user => user.WalletTransactions)
            .HasForeignKey(transaction => transaction.ApplicationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CardTopUpRequest>()
            .HasOne(request => request.User)
            .WithMany(user => user.CardTopUpRequests)
            .HasForeignKey(request => request.ApplicationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasIndex(order => order.OrderCode)
            .IsUnique();

        builder.Entity<Order>()
            .HasIndex(order => order.GameAccountId)
            .IsUnique();

        builder.Entity<Order>()
            .HasOne(order => order.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(order => order.ApplicationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(order => order.GameAccount)
            .WithMany(account => account.Orders)
            .HasForeignKey(order => order.GameAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
