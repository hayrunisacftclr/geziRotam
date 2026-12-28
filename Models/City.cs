using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeziRotam.Models;

[Table("Cities")]
public class City
{
    [Key]
    public int CityID { get; set; }

    [Required(ErrorMessage = "Şehir adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Şehir Adı")]
    public string CityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Görsel yolu zorunludur.")]
    [StringLength(255)]
    [Display(Name = "Görsel Yolu")]
    public string ImageUrl { get; set; } = string.Empty;

    public ICollection<Place> Places { get; set; } = new List<Place>();
    public ICollection<Food> Foods { get; set; } = new List<Food>();
}
