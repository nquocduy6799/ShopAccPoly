using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAccPoly.Models;

public class GameAccount
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int GameCategoryId { get; set; }

    public GameCategory? GameCategory { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? OldPrice { get; set; }

    [MaxLength(100)]
    public string? Rank { get; set; }

    [MaxLength(100)]
    public string? Server { get; set; }

    [MaxLength(100)]
    public string? LoginType { get; set; }

    [MaxLength(200)]
    [Column("AccountUsername")]
    internal string? LegacyAccountUsername { get; set; }

    [MaxLength(200)]
    [Column("AccountPassword")]
    internal string? LegacyAccountPassword { get; set; }

    [MaxLength(2000)]
    public string? ProtectedAccountUsername { get; set; }

    [MaxLength(2000)]
    public string? ProtectedAccountPassword { get; set; }

    public string? Description { get; set; }

    public string? DetailInfo { get; set; }

    public string? ThumbnailUrl { get; set; }

    public bool IsSold { get; set; }

    public bool IsHot { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public ICollection<GameAccountImage> Images { get; set; } = new List<GameAccountImage>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
