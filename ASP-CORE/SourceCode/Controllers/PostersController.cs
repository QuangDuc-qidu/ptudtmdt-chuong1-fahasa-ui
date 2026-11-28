using KhungHinh.Services;
using Microsoft.AspNetCore.Mvc;

namespace KhungHinh.Controllers;

public sealed class PostersController(PosterStorage storage) : Controller
{
    [HttpGet("/uploads/{fileName}")]
    public IActionResult Uploaded(string fileName)
    {
        if (storage.Resolve(fileName) is not { } file || !System.IO.File.Exists(file.Path))
            return NotFound();

        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers.CacheControl = "public,max-age=86400";
        return PhysicalFile(file.Path, file.ContentType);
    }
}
