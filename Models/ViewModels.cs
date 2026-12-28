using System.ComponentModel.DataAnnotations;

namespace GeziRotam.Models;

public class HomeViewModel
{
    public string? SearchQuery { get; set; }
    public List<City> Cities { get; set; } = new();
    public List<Place> MatchingPlaces { get; set; } = new();
}

public class CityDetailViewModel
{
    public City City { get; set; } = null!;
    public List<Place> Places { get; set; } = new();
    public List<Place> Restaurants { get; set; } = new();
    public List<Food> Foods { get; set; } = new();
    public string SelectedCategory { get; set; } = "Tümü";
    public HashSet<int> UserRoutePlaceIds { get; set; } = new();
}

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(120)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;
}

public class AdminDashboardViewModel
{
    public string ActiveTab { get; set; } = "places";
    public List<City> Cities { get; set; } = new();
    public List<Place> Places { get; set; } = new();
    public List<Food> Foods { get; set; } = new();
}
