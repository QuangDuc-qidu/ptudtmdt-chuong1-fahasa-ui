namespace KhungHinh.Models;

public sealed class Movie
{
    public int ID { get; set; }
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public DateOnly ReleaseDate { get; set; }
    public decimal Price { get; set; }
    public decimal Rated { get; set; }
    public string PicturePath { get; set; } = "/posters/no-image.webp";
    public int GenreID { get; set; }
    public Genre? Genre { get; set; }
}
