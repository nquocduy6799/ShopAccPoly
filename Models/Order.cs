using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAccPoly.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    [MaxLength(40)]
    public string OrderCode { get; set; } = string.Empty;

    [Required]
    public string ApplicationUserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public int GameAccountId { get; set; }

    public GameAccount? GameAccount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Paid";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
