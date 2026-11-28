using KhungHinh.Data;
using KhungHinh.Models;
using KhungHinh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhungHinh.Controllers;

[Authorize(Roles = AdminAccess.Role)]
public sealed class GenresController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await db.Genres.AsNoTracking().OrderBy(genre => genre.ID)
            .Select(genre => new GenreRow(genre.ID, genre.Name, genre.Movies.Count))
            .ToListAsync(cancellationToken));

    [HttpGet]
    public IActionResult Create() => View("Form", new Genre());

    [HttpPost]
    public Task<IActionResult> Create([Bind(nameof(Genre.Name))] Genre input, CancellationToken cancellationToken) =>
        SaveAsync(new Genre(), input.Name, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var genre = await db.Genres.FindAsync([id], cancellationToken);
        return genre is null ? NotFound() : View("Form", genre);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(nameof(Genre.Name))] Genre input, CancellationToken cancellationToken)
    {
        var genre = await db.Genres.FindAsync([id], cancellationToken);
        return genre is null ? NotFound() : await SaveAsync(genre, input.Name, cancellationToken);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var genre = await db.Genres.FindAsync([id], cancellationToken);
        if (genre is null) return RedirectToAction(nameof(Index));
        if (await db.Movies.AnyAsync(movie => movie.GenreID == id, cancellationToken))
        {
            TempData["Error"] = "Chuyển phim sang thể loại khác trước khi xóa thể loại này.";
            return RedirectToAction(nameof(Index));
        }

        db.Genres.Remove(genre);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            TempData["Success"] = "Đã xóa thể loại.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Không xóa được thể loại đang được sử dụng.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(Genre genre, string name, CancellationToken cancellationToken)
    {
        genre.Name = name?.Trim() ?? "";
        if (genre.Name.Length < 2)
            ModelState.AddModelError(nameof(Genre.Name), "Tên cần ít nhất 2 ký tự sau khi bỏ khoảng trắng.");
        if (ModelState.IsValid && await db.Genres.AnyAsync(item => item.ID != genre.ID &&
            item.Name == genre.Name, cancellationToken))
            ModelState.AddModelError(nameof(Genre.Name), "Tên thể loại đã có.");
        if (!ModelState.IsValid) return View("Form", genre);

        if (genre.ID == 0) db.Genres.Add(genre);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Genre.Name), "Không lưu được thể loại. Hãy thử tên khác.");
            return View("Form", genre);
        }

        TempData["Success"] = "Đã lưu thể loại.";
        return RedirectToAction(nameof(Index));
    }
}

public sealed record GenreRow(int ID, string Name, int MovieCount);
