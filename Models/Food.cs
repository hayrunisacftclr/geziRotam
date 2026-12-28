using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeziRotam.Models;

[Table("Foods")]
public class Food
{
    [Key]
    public int FoodID { get; set; }

    [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
    [Display(Name = "Şehir")]
    public int CityID { get; set; }

    [Required(ErrorMessage = "Yemek adı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "Yemek Adı")]
    public string FoodName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Görsel yolu zorunludur.")]
    [StringLength(255)]
    [Display(Name = "Görsel Yolu")]
    public string ImageUrl { get; set; } = string.Empty;

    [ForeignKey(nameof(CityID))]
    public City? City { get; set; }
}
