using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace ShopAccPoly.Services;

public class CloudinaryService : ICloudinaryService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private const long MaxFileSize = 5 * 1024 * 1024;
    private readonly Cloudinary? _cloudinary;
    private readonly IWebHostEnvironment _environment;

    public CloudinaryService(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _environment = environment;
        var cloudName = configuration["CloudinarySettings:CloudName"];
        var apiKey = configuration["CloudinarySettings:ApiKey"];
        var apiSecret = configuration["CloudinarySettings:ApiSecret"];

        if (!string.IsNullOrWhiteSpace(cloudName)
            && !string.IsNullOrWhiteSpace(apiKey)
            && !string.IsNullOrWhiteSpace(apiSecret))
        {
            _cloudinary = new Cloudinary(new Account(cloudName, apiKey, apiSecret));
        }
    }

    public async Task<ImageUploadResult> UploadImageAsync(IFormFile file, string folder)
    {
        ValidateImage(file);

        if (_cloudinary is null)
        {
            return await SaveLocalAsync(file, folder);
        }

        await using var stream = file.OpenReadStream();
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder
        };

        var result = await _cloudinary.UploadAsync(uploadParams);
        if (result.Error is not null)
        {
            throw new InvalidOperationException(result.Error.Message);
        }

        return new ImageUploadResult(result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task<bool> DeleteImageAsync(string publicId)
    {
        if (_cloudinary is null || string.IsNullOrWhiteSpace(publicId))
        {
            return false;
        }

        var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId));
        return result.Result == "ok";
    }

    private async Task<ImageUploadResult> SaveLocalAsync(IFormFile file, string folder)
    {
        var safeFolder = folder.Replace('\\', '/').Trim('/').Replace("..", string.Empty);
        var uploadRoot = Path.Combine(_environment.WebRootPath, "uploads", safeFolder);
        Directory.CreateDirectory(uploadRoot);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadRoot, fileName);

        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream);

        var url = $"/uploads/{safeFolder}/{fileName}".Replace('\\', '/');
        return new ImageUploadResult(url, null);
    }

    private static void ValidateImage(IFormFile file)
    {
        if (file.Length == 0)
        {
            throw new InvalidOperationException("File anh rong.");
        }

        if (file.Length > MaxFileSize)
        {
            throw new InvalidOperationException("Moi anh chi duoc toi da 5MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Chi ho tro anh .jpg, .jpeg, .png, .webp.");
        }
    }
}
