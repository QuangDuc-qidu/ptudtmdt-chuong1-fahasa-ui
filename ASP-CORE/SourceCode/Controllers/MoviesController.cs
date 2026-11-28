using KhungHinh.Data;
using KhungHinh.Models;
using KhungHinh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KhungHinh.Controllers;

public sealed class MoviesController(ApplicationDbContext db, PosterStorage posters, ILogger<MoviesController> logger)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? genreId, string? q, CancellationToken cancellationToken)
    {
        string search = q?.Trim() ?? "";
        if (search.Length > 100) search = search[..100];

        var catalog = db.Movies.AsNoTracking().Include(movie => movie.Genre).AsQueryable();
        var filtered = catalog;
        if (genreId.HasValue) filtered = filtered.Where(movie => movie.GenreID == genreId.Value);
        if (search.Length > 0) filtered = filtered.Where(movie => movie.Title.Contains(search));

        var genres = await db.Genres.AsNoTracking().OrderBy(genre => genre.ID).ToListAsync(cancellationToken);
        var movies = await filtered.OrderBy(movie => movie.ID).ToListAsync(cancellationToken);
        var featured = genreId is null && search.Length == 0 ? movies.FirstOrDefault() : null;
        return View(new CatalogView(movies, genres, featured, genreId, search));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var movie = await db.Movies.AsNoTracking().Include(item => item.Genre)
            .SingleOrDefaultAsync(item => item.ID == id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    [Authorize(Roles = AdminAccess.Role), HttpGet]
    public async Task<IActionResult> Manage(CancellationToken cancellationToken) =>
        View(await db.Movies.AsNoTracking().Include(movie => movie.Genre)
            .OrderBy(movie => movie.ID).ToListAsync(cancellationToken));

    [Authorize(Roles = AdminAccess.Role), HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken) =>
        await FilmFormAsync(new MovieForm { ReleaseDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1) }, null, cancellationToken);

    [Authorize(Roles = AdminAccess.Role), HttpPost]
    [RequestSizeLimit(PosterStorage.MaxBytes + 65536)]
    public Task<IActionResult> Create(MovieForm form, CancellationToken cancellationToken) =>
        SaveAsync(form, new Movie(), true, cancellationToken);

    [Authorize(Roles = AdminAccess.Role), HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var film = await db.Movies.FindAsync([id], cancellationToken);
        if (film is null) return NotFound();

        return await FilmFormAsync(new MovieForm
        {
            Title = film.Title, Summary = film.Summary, GenreID = film.GenreID,
            Price = film.Price, Rated = film.Rated, ReleaseDate = film.ReleaseDate,
            CurrentPicture = film.PicturePath
        }, id, cancellationToken);
    }

    [Authorize(Roles = AdminAccess.Role), HttpPost]
    [RequestSizeLimit(PosterStorage.MaxBytes + 65536)]
    public async Task<IActionResult> Edit(int id, MovieForm form, CancellationToken cancellationToken)
    {
        var film = await db.Movies.FindAsync([id], cancellationToken);
        return film is null ? NotFound() : await SaveAsync(form, film, false, cancellationToken);
    }

    [Authorize(Roles = AdminAccess.Role), HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var film = await db.Movies.FindAsync([id], cancellationToken);
        return film is null ? NotFound() : View(film);
    }

    [Authorize(Roles = AdminAccess.Role), HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var film = await db.Movies.FindAsync([id], cancellationToken);
        if (film is null) return RedirectToAction(nameof(Manage));

        db.Movies.Remove(film);
        await db.SaveChangesAsync(cancellationToken);
        RemovePoster(film.PicturePath);
        TempData["Success"] = "Đã xóa phim khỏi cửa hàng.";
        return RedirectToAction(nameof(Manage));
    }

    private async Task<IActionResult> SaveAsync(MovieForm form, Movie film, bool creating, CancellationToken cancellationToken)
    {
        int? id = creating ? null : film.ID;
        form.CurrentPicture = film.PicturePath;

        var title = form.Title?.Trim() ?? "";
        var summary = form.Summary?.Trim() ?? "";
        if (title.Length < 3)
            ModelState.AddModelError(nameof(form.Title), "Tên phim cần ít nhất 3 ký tự sau khi bỏ khoảng trắng.");
        if (summary.Length < 10)
            ModelState.AddModelError(nameof(form.Summary), "Tóm tắt cần ít nhất 10 ký tự sau khi bỏ khoảng trắng.");
        if (form.ReleaseDate < DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(form.ReleaseDate), "Ngày phát hành phải từ hôm nay trở đi.");
        if (ModelState.IsValid && !await db.Genres.AnyAsync(genre => genre.ID == form.GenreID, cancellationToken))
            ModelState.AddModelError(nameof(form.GenreID), "Thể loại này không còn tồn tại.");
        if (!ModelState.IsValid) return await FilmFormAsync(form, id, cancellationToken);

        string? upload = null;
        if (form.PictureUpload is not null)
        {
            try
            {
                upload = await posters.SaveAsync(form.PictureUpload, cancellationToken);
            }
            catch (InvalidDataException exception)
            {
                ModelState.AddModelError(nameof(form.PictureUpload), exception.Message);
                return await FilmFormAsync(form, id, cancellationToken);
            }
        }

        string oldPicture = film.PicturePath;
        film.Title = title;
        film.Summary = summary;
        film.Price = decimal.Round(form.Price, 0);
        film.Rated = decimal.Round(form.Rated, 1);
        film.ReleaseDate = form.ReleaseDate!.Value;
        film.GenreID = form.GenreID;
        film.PicturePath = upload ?? film.PicturePath;
        if (creating) db.Movies.Add(film);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            RemovePoster(upload);
            logger.LogWarning(exception, "Không thể lưu phim.");
            ModelState.AddModelError("", "Không lưu được phim. Hãy kiểm tra lại thể loại rồi thử lại.");
            return await FilmFormAsync(form, id, cancellationToken);
        }

        if (upload is not null) RemovePoster(oldPicture);
        TempData["Success"] = creating ? "Đã thêm phim mới." : "Đã cập nhật phim.";
        return RedirectToAction(nameof(Manage));
    }

    private void RemovePoster(string? picture)
    {
        try { posters.Remove(picture); }
        catch (IOException exception) { logger.LogWarning(exception, "Không thể dọn ảnh bìa."); }
        catch (UnauthorizedAccessException exception) { logger.LogWarning(exception, "Không thể dọn ảnh bìa."); }
    }

    private async Task<IActionResult> FilmFormAsync(MovieForm form, int? id, CancellationToken cancellationToken)
    {
        var genres = await db.Genres.AsNoTracking().OrderBy(genre => genre.Name).ToListAsync(cancellationToken);
        ViewBag.Genres = new SelectList(genres, nameof(Genre.ID), nameof(Genre.Name));
        ViewBag.MovieId = id;
        return View("Form", form);
    }
}
