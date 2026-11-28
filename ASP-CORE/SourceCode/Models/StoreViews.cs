using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace KhungHinh.Models;

public sealed record CatalogView(IReadOnlyList<Movie> Movies, IReadOnlyList<Genre> Genres,
    Movie? Featured, int? GenreId, string Query);

public sealed class MovieForm
{
    [Display(Name = "Tên phim")]
    [Required(ErrorMessage = "Nhập tên phim.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Tên phim cần từ 3 đến 120 ký tự.")]
    public string Title { get; set; } = "";

    [Display(Name = "Tóm tắt")]
    [Required(ErrorMessage = "Nhập tóm tắt phim.")]
    [StringLength(1200, MinimumLength = 10, ErrorMessage = "Tóm tắt cần từ 10 đến 1.200 ký tự.")]
    public string Summary { get; set; } = "";

    [Display(Name = "Ngày phát hành")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Chọn ngày phát hành.")]
    public DateOnly? ReleaseDate { get; set; }

    [Display(Name = "Giá (đồng)")]
    [Range(typeof(decimal), "5000", "100000000", ErrorMessage = "Giá từ 5.000 đến 100.000.000 đồng.")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng")]
    [Range(typeof(decimal), "1", "5", ErrorMessage = "Điểm nằm trong khoảng 1–5.")]
    public decimal Rated { get; set; } = 4;

    [Display(Name = "Thể loại")]
    [Range(1, int.MaxValue, ErrorMessage = "Chọn thể loại.")]
    public int GenreID { get; set; }

    [Display(Name = "Ảnh bìa phim")]
    public IFormFile? PictureUpload { get; set; }
    [BindNever] public string? CurrentPicture { get; set; }
}

public sealed record CartLine(Movie Movie, int Quantity)
{
    public decimal Subtotal => Movie.Price * Quantity;
}

public sealed record CartPage(IReadOnlyList<CartLine> Lines)
{
    public int Count => Lines.Sum(line => line.Quantity);
    public decimal Total => Lines.Sum(line => line.Subtotal);
}

public sealed class CheckoutForm
{
    public Guid CheckoutKey { get; set; }
    public decimal ExpectedTotal { get; set; }

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Nhập tên người nhận.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên cần từ 2 đến 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Nhập email.")]
    [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
    [StringLength(180)]
    public string Email { get; set; } = "";

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Nhập số điện thoại.")]
    [RegularExpression(@"^[+]?[0-9][0-9 ()-]{7,17}$", ErrorMessage = "Số điện thoại chưa đúng định dạng.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Địa chỉ giao hàng")]
    [Required(ErrorMessage = "Nhập địa chỉ giao hàng.")]
    [StringLength(240, MinimumLength = 8, ErrorMessage = "Địa chỉ cần từ 8 đến 240 ký tự.")]
    public string Address { get; set; } = "";

    [BindNever] public CartPage Cart { get; set; } = new([]);
}
