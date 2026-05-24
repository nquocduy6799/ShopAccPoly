using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAccPoly.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }

    public string? AvatarUrl { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();

    public ICollection<CardTopUpRequest> CardTopUpRequests { get; set; } = new List<CardTopUpRequest>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
