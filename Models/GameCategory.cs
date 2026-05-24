using System.ComponentModel.DataAnnotations;

namespace ShopAccPoly.Models;

public class GameCategory
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(140)]
    public string? Slug { get; set; }

    public string? Description { get; set; }

    public string? ThumbnailUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<GameAccount> GameAccounts { get; set; } = new List<GameAccount>();
}
