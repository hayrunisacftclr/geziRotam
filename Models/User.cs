using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeziRotam.Models;

[Table("Users")]
public class User
{
    [Key]
    public int UserID { get; set; }

    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(120)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(200)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Rol")]
    public string Role { get; set; } = "User";

    public ICollection<UserRoute> UserRoutes { get; set; } = new List<UserRoute>();
}
