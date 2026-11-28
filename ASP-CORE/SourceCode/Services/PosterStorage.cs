namespace KhungHinh.Services;

public sealed class PosterStorage(IWebHostEnvironment environment)
{
    public const long MaxBytes = 5 * 1024 * 1024;
    public const string Fallback = "/posters/no-image.webp";
    private const string PublicPrefix = "/uploads/";
    private readonly string _directory = Path.Combine(environment.ContentRootPath, "App_Data", "posters");

    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length is <= 0 or > MaxBytes)
            throw new InvalidDataException("Chọn ảnh có dung lượng tối đa 5 MB.");

        await using var input = file.OpenReadStream();
        var header = new byte[12];
        var bytesRead = await input.ReadAtLeastAsync(header, header.Length, false, cancellationToken);
        var extension = DetectExtension(header.AsSpan(0, bytesRead));
        if (extension is null)
            throw new InvalidDataException("Tệp ảnh cần đúng định dạng JPG, PNG hoặc WebP.");

        Directory.CreateDirectory(_directory);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var path = Path.Combine(_directory, fileName);
        try
        {
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, true);
            await output.WriteAsync(header.AsMemory(0, bytesRead), cancellationToken);
            await input.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            File.Delete(path);
            throw;
        }
        return PublicPrefix + fileName;
    }

    public (string Path, string ContentType)? Resolve(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        var type = extension switch
        {
            ".jpg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => null
        };
        if (type is null || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _) ||
            !string.Equals(fileName, Path.GetFileName(fileName), StringComparison.Ordinal))
            return null;
        return (Path.Combine(_directory, fileName), type);
    }

    public void Remove(string? publicPath)
    {
        if (publicPath?.StartsWith(PublicPrefix, StringComparison.Ordinal) == true &&
            Resolve(publicPath[PublicPrefix.Length..]) is { } file)
            File.Delete(file.Path);
    }

    private static string? DetectExtension(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(new byte[] { 255, 216, 255 })) return ".jpg";
        if (header.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (header.Length >= 12 && header.StartsWith("RIFF"u8) && header[8..].SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }
}
