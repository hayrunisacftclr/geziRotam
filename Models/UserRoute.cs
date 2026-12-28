using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeziRotam.Models;

[Table("UserRoutes")]
public class UserRoute
{
    [Key]
    public int RouteID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int PlaceID { get; set; }

    [Required]
    [Range(1, 1000)]
    [Display(Name = "Durak Sırası")]
    public int StopOrder { get; set; }

    [ForeignKey(nameof(UserID))]
    public User? User { get; set; }

    [ForeignKey(nameof(PlaceID))]
    public Place? Place { get; set; }
}
