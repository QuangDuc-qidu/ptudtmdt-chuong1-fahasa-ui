using KhungHinh.Data;
using KhungHinh.Models;
using KhungHinh.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KhungHinh.Controllers;

public sealed class CartController(ApplicationDbContext db, CartSession session, OrderMailer mailer) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await ReadCartAsync(session.Read(HttpContext.Session), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Add(int id, CancellationToken cancellationToken)
    {
        if (!await db.Movies.AnyAsync(movie => movie.ID == id, cancellationToken)) return NotFound();
        session.Change(HttpContext.Session, id, 1, true);
        TempData["Success"] = "Đã thêm phim vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Update(int id, int quantity)
    {
        var state = session.Read(HttpContext.Session);
        if (!state.Quantities.ContainsKey(id)) return NotFound();
        if (quantity is < 1 or > CartSession.MaxQuantity)
            TempData["Error"] = "Số lượng mỗi phim phải từ 1 đến 99.";
        else
        {
            session.Change(HttpContext.Session, id, quantity, false);
            TempData["Success"] = "Đã cập nhật số lượng.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        session.Change(HttpContext.Session, id, 0, false);
        TempData["Success"] = "Đã xóa phim khỏi giỏ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        var state = session.Read(HttpContext.Session);
        var cart = await ReadCartAsync(state, cancellationToken);
        if (cart.Count == 0) return RedirectToAction(nameof(Index));
        return View(new CheckoutForm { CheckoutKey = state.CheckoutKey, Cart = cart, ExpectedTotal = cart.Total });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutForm form, CancellationToken cancellationToken)
    {
        var state = session.Read(HttpContext.Session);
        if (form.CheckoutKey == state.LastOrder)
            return RedirectToAction(nameof(Confirmed), new { id = form.CheckoutKey });
        if (form.CheckoutKey != state.CheckoutKey)
        {
            TempData["Error"] = "Giỏ hàng đã thay đổi. Kiểm tra lại các phim trước khi đặt hàng.";
            return RedirectToAction(nameof(Index));
        }

        var existing = await db.Orders.AsNoTracking().AnyAsync(order => order.CheckoutKey == form.CheckoutKey, cancellationToken);
        if (existing) return Complete(form.CheckoutKey);

        form.Cart = await ReadCartAsync(state, cancellationToken);
        if (form.Cart.Count == 0 || form.Cart.Lines.Count != state.Quantities.Count)
        {
            var remaining = form.Cart.Lines.ToDictionary(line => line.Movie.ID, line => line.Quantity);
            session.Save(HttpContext.Session, state with { CheckoutKey = Guid.NewGuid(), Quantities = remaining });
            TempData["Error"] = "Danh mục đã thay đổi. Vui lòng kiểm tra lại giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        if (form.ExpectedTotal != form.Cart.Total)
        {
            ModelState.Remove(nameof(form.ExpectedTotal));
            form.ExpectedTotal = form.Cart.Total;
            ModelState.AddModelError("", "Giá phim đã cập nhật. Kiểm tra lại tổng tiền trước khi đặt hàng.");
        }

        var name = form.Name?.Trim() ?? "";
        var address = form.Address?.Trim() ?? "";
        if (name.Length < 2)
            ModelState.AddModelError(nameof(form.Name), "Tên cần ít nhất 2 ký tự sau khi bỏ khoảng trắng.");
        if (address.Length < 8)
            ModelState.AddModelError(nameof(form.Address), "Địa chỉ cần ít nhất 8 ký tự sau khi bỏ khoảng trắng.");
        if (!ModelState.IsValid) return View(form);

        var order = new Order
        {
            CheckoutKey = form.CheckoutKey,
            OrderCode = "KH-" + form.CheckoutKey.ToString("N")[..16].ToUpperInvariant(),
            PlacedAt = DateTimeOffset.UtcNow,
            Shipping = new ShippingDetail
            {
                Name = name, Email = form.Email.Trim(),
                Phone = form.Phone.Trim(), Address = address
            },
            Total = form.Cart.Total
        };
        foreach (var line in form.Cart.Lines)
            order.Items.Add(new OrderItem
            {
                MovieID = line.Movie.ID, MovieTitle = line.Movie.Title,
                Quantity = line.Quantity, UnitPrice = line.Movie.Price
            });

        db.Orders.Add(order);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Complete(form.CheckoutKey);
        }

        await mailer.SendAsync(order);
        return Complete(form.CheckoutKey);
    }

    [HttpGet]
    public async Task<IActionResult> Confirmed(Guid id, CancellationToken cancellationToken)
    {
        if (session.Read(HttpContext.Session).LastOrder != id) return NotFound();
        var order = await db.Orders.AsNoTracking().Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.CheckoutKey == id, cancellationToken);
        return order is null ? NotFound() : View(order);
    }

    private IActionResult Complete(Guid id)
    {
        session.Complete(HttpContext.Session, id);
        return RedirectToAction(nameof(Confirmed), new { id });
    }

    private async Task<CartPage> ReadCartAsync(CartState state, CancellationToken cancellationToken)
    {
        if (state.Quantities.Count == 0) return new([]);
        var ids = state.Quantities.Keys.ToArray();
        var movies = await db.Movies.AsNoTracking().Include(movie => movie.Genre)
            .Where(movie => ids.Contains(movie.ID)).OrderBy(movie => movie.ID).ToListAsync(cancellationToken);
        return new(movies.Select(movie => new CartLine(movie, state.Quantities[movie.ID])).ToList());
    }
}
