using System.ComponentModel.DataAnnotations;

namespace GeziRotam.Models;

public class AddRouteStopRequest
{
    [Required]
    public int PlaceId { get; set; }
}

public class MoveRouteStopRequest
{
    [Required]
    public string Direction { get; set; } = "UP";
}

public class PlaceUpsertRequest
{
    [Required]
    public int CityID { get; set; }

    [Required, StringLength(150)]
    public string PlaceName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = "Tarihi";

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal EntranceFee { get; set; }

    [Required, StringLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class FoodUpsertRequest
{
    [Required]
    public int CityID { get; set; }

    [Required, StringLength(150)]
    public string FoodName { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string ImageUrl { get; set; } = string.Empty;
}
