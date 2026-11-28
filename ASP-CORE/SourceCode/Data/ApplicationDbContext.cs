using KhungHinh.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KhungHinh.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var genres = builder.Entity<Genre>();
        genres.Property(genre => genre.Name).HasMaxLength(60);
        genres.HasIndex(genre => genre.Name).IsUnique();
        genres.HasData(
            new { ID = 1, Name = "Viễn tưởng" },
            new { ID = 2, Name = "Hành động" },
            new { ID = 3, Name = "Hoạt hình" });

        var movies = builder.Entity<Movie>();
        movies.Property(movie => movie.Title).HasMaxLength(120);
        movies.Property(movie => movie.Summary).HasMaxLength(1200);
        movies.Property(movie => movie.PicturePath).HasMaxLength(160);
        movies.Property(movie => movie.Price).HasPrecision(18, 2);
        movies.Property(movie => movie.Rated).HasPrecision(3, 1);
        movies.HasOne(movie => movie.Genre).WithMany(genre => genre.Movies)
            .HasForeignKey(movie => movie.GenreID).OnDelete(DeleteBehavior.Restrict);
        movies.HasData(
            new Movie { ID = 1, GenreID = 1, Title = "Phía Sau Mây",
                Summary = "Sau khi tín hiệu từ thung lũng biến mất, một phi hành gia lần theo vệt sáng trên dãy núi và phát hiện lời nhắn từ một ngày chưa tới.",
                Price = 129000, Rated = 4.8m, ReleaseDate = new(2027, 1, 8),
                PicturePath = "/posters/phia-sau-may.webp" },
            new Movie { ID = 2, GenreID = 2, Title = "Đường Băng Số 7",
                Summary = "Một tay lái nhận cuộc gọi cuối cùng trước bão. Để đưa người bạn cũ ra khỏi sân bay, anh chỉ còn một đường băng và vài phút trước lúc đèn tắt.",
                Price = 109000, Rated = 4.5m, ReleaseDate = new(2027, 2, 5),
                PicturePath = "/posters/duong-bang-so-7.webp" },
            new Movie { ID = 3, GenreID = 3, Title = "Bưu Điện Của Gió",
                Summary = "Ở một ngôi làng ven biển, cô bé đưa thư tìm cách chuyển bức thư cuối đến căn nhà chỉ xuất hiện khi gió đổi chiều.",
                Price = 89000, Rated = 4.7m, ReleaseDate = new(2027, 2, 19),
                PicturePath = "/posters/buu-dien-cua-gio.webp" },
            new Movie { ID = 4, GenreID = 1, Title = "Trạm Cuối Sao Hỏa",
                Summary = "Kỹ sư trực ca cuối ở một trạm nghiên cứu nhận được tín hiệu cầu cứu đến từ phía bên kia hẻm núi đỏ, nơi mọi thiết bị từng ngừng hoạt động.",
                Price = 119000, Rated = 4.6m, ReleaseDate = new(2027, 3, 12),
                PicturePath = "/posters/tram-cuoi-sao-hoa.webp" },
            new Movie { ID = 5, GenreID = 2, Title = "Đêm Qua Cầu",
                Summary = "Một người giao hàng băng qua cây cầu thép trong mưa đêm. Cuộc giao nhận tưởng chừng thường ngày cuốn anh vào cuộc đua qua thành phố.",
                Price = 99000, Rated = 4.3m, ReleaseDate = new(2027, 4, 9),
                PicturePath = "/posters/dem-qua-cau.webp" });

        var orders = builder.Entity<Order>();
        orders.HasIndex(order => order.CheckoutKey).IsUnique();
        orders.Property(order => order.OrderCode).HasMaxLength(24);
        var shipping = builder.Entity<ShippingDetail>();
        shipping.HasKey(detail => detail.OrderID);
        shipping.Property(detail => detail.Name).HasMaxLength(100);
        shipping.Property(detail => detail.Email).HasMaxLength(180);
        shipping.Property(detail => detail.Phone).HasMaxLength(20);
        shipping.Property(detail => detail.Address).HasMaxLength(240);
        orders.HasOne(order => order.Shipping).WithOne().HasForeignKey<ShippingDetail>(detail => detail.OrderID);
        orders.Property(order => order.Total).HasPrecision(18, 2);
        orders.HasMany(order => order.Items).WithOne().HasForeignKey(item => item.OrderID);
        var items = builder.Entity<OrderItem>();
        items.Property(item => item.MovieTitle).HasMaxLength(120);
        items.Property(item => item.UnitPrice).HasPrecision(18, 2);
    }
}
