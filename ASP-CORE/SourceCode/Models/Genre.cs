using System.ComponentModel.DataAnnotations;

namespace KhungHinh.Models;

public sealed class Genre
{
    public int ID { get; set; }
    [Required(ErrorMessage = "Nhập tên thể loại.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Tên thể loại cần từ 2 đến 60 ký tự.")]
    [Display(Name = "Tên thể loại")]
    public string Name { get; set; } = "";
    public ICollection<Movie> Movies { get; } = new List<Movie>();
}
