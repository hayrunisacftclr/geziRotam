using System.Security.Claims;
using GeziRotam.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers.Api;

[ApiController]
[Route("api/cities")]
public class CitiesApiController : ControllerBase
{
    private static readonly string[] ValidCategories = ["Tarihi", "Müze", "Doğa"];
    private readonly GeziRotamDbContext _context;

    public CitiesApiController(GeziRotamDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? q)
    {
        var query = q?.Trim();

        var citiesQuery = _context.Cities
            .AsNoTracking()
            .OrderBy(c => c.CityID)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            citiesQuery = citiesQuery.Where(c => c.CityName.Contains(query) || c.Description.Contains(query));
        }

        var cities = await citiesQuery
            .Select(c => new
            {
                c.CityID,
                c.CityName,
                c.Description,
                c.ImageUrl,
                TouristPlaceCount = c.Places.Count(p => p.IsActive && p.Category != "Restoran"),
                RestaurantCount = c.Places.Count(p => p.IsActive && p.Category == "Restoran"),
                FoodCount = c.Foods.Count
            })
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var matchingPlaces = await _context.Places
                .AsNoTracking()
                .Include(p => p.City)
                .Where(p => p.IsActive &&
                            (p.PlaceName.Contains(query) ||
                             p.Category.Contains(query) ||
                             p.Description.Contains(query) ||
                             (p.City != null && p.City.CityName.Contains(query))))
                .OrderBy(p => p.CityID)
                .ThenBy(p => p.PlaceName)
                .Select(p => new
                {
                    p.PlaceID,
                    p.CityID,
                    CityName = p.City != null ? p.City.CityName : "",
                    p.PlaceName,
                    p.Category,
                    p.Description,
                    p.Address,
                    p.EntranceFee,
                    p.ImageUrl
                })
                .ToListAsync();

            return Ok(new { cities, matchingPlaces });
        }

        return Ok(new { cities });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetails(int id, [FromQuery] string? category)
    {
        var city = await _context.Cities
            .AsNoTracking()
            .Where(c => c.CityID == id)
            .Select(c => new
            {
                c.CityID,
                c.CityName,
                c.Description,
                c.ImageUrl
            })
            .FirstOrDefaultAsync();

        if (city == null)
        {
            return NotFound(new { message = "Şehir bulunamadı." });
        }

        var selectedCategory = !string.IsNullOrWhiteSpace(category) && ValidCategories.Contains(category)
            ? category
            : "Tümü";

        var placesQuery = _context.Places
            .AsNoTracking()
            .Where(p => p.CityID == id && p.IsActive && p.Category != "Restoran");

        if (selectedCategory != "Tümü")
        {
            placesQuery = placesQuery.Where(p => p.Category == selectedCategory);
        }

        var places = await placesQuery
            .OrderBy(p => p.PlaceID)
            .Select(p => new
            {
                p.PlaceID,
                p.CityID,
                p.PlaceName,
                p.Category,
                p.Description,
                p.Address,
                p.EntranceFee,
                p.ImageUrl,
                p.IsActive
            })
            .ToListAsync();

        var restaurants = await _context.Places
            .AsNoTracking()
            .Where(p => p.CityID == id && p.IsActive && p.Category == "Restoran")
            .OrderBy(p => p.PlaceID)
            .Select(p => new
            {
                p.PlaceID,
                p.CityID,
                p.PlaceName,
                p.Category,
                p.Description,
                p.Address,
                p.ImageUrl
            })
            .ToListAsync();

        var foods = await _context.Foods
            .AsNoTracking()
            .Where(f => f.CityID == id)
            .OrderBy(f => f.FoodID)
            .Select(f => new
            {
                f.FoodID,
                f.CityID,
                f.FoodName,
                f.Description,
                f.ImageUrl
            })
            .ToListAsync();

        var userRoutePlaceIds = new List<int>();
        if (User.Identity?.IsAuthenticated == true &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            userRoutePlaceIds = await _context.UserRoutes
                .AsNoTracking()
                .Where(ur => ur.UserID == userId)
                .Select(ur => ur.PlaceID)
                .ToListAsync();
        }

        return Ok(new
        {
            city,
            selectedCategory,
            places,
            restaurants,
            foods,
            userRoutePlaceIds,
            isAuthenticated = User.Identity?.IsAuthenticated == true
        });
    }
}
