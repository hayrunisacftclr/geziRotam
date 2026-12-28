using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeziRotam.Models;

[Table("Places")]
public class Place
{
    [Key]
    public int PlaceID { get; set; }

    [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
    [Display(Name = "Şehir")]
    public int CityID { get; set; }

    [Required(ErrorMessage = "Mekan adı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "Mekan Adı")]
    public string PlaceName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Kategori")]
    public string Category { get; set; } = "Tarihi";

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(300)]
    [Display(Name = "Adres")]
    public string Address { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "Giriş ücreti 0 veya pozitif bir değer olmalıdır.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Giriş Ücreti (TL)")]
    public decimal EntranceFee { get; set; }

    [Required(ErrorMessage = "Görsel yolu zorunludur.")]
    [StringLength(255)]
    [Display(Name = "Görsel Yolu")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Aktif mi?")]
    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(CityID))]
    public City? City { get; set; }

    public ICollection<UserRoute> UserRoutes { get; set; } = new List<UserRoute>();
}
