namespace ShopAccPoly.Services;

public interface ICloudinaryService
{
    Task<ImageUploadResult> UploadImageAsync(IFormFile file, string folder);

    Task<bool> DeleteImageAsync(string publicId);
}

public record ImageUploadResult(string Url, string? PublicId);
