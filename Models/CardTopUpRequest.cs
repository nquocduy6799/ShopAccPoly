using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAccPoly.Models;

public class CardTopUpRequest
{
    public int Id { get; set; }

    [Required]
    public string ApplicationUserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required]
    [MaxLength(30)]
    public string Telco { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DeclaredAmount { get; set; }

    [Required]
    [MaxLength(50)]
    public string SerialMasked { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string PinMasked { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    [MaxLength(300)]
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? ProcessedAt { get; set; }
}
