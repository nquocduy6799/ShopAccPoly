using System.ComponentModel.DataAnnotations;

namespace ShopAccPoly.Models;

public class GameAccountImage
{
    public int Id { get; set; }

    public int GameAccountId { get; set; }

    public GameAccount? GameAccount { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    public string? PublicId { get; set; }

    public bool IsThumbnail { get; set; }
}
