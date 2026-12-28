using System.Security.Claims;
using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers;

public class CitiesController : Controller
{
    private static readonly string[] ValidCategories = ["Tarihi", "Müze", "Doğa"];
    private readonly GeziRotamDbContext _context;

    public CitiesController(GeziRotamDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int id, string? category)
    {
        var city = await _context.Cities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CityID == id);

        if (city == null)
        {
            return NotFound();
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
            .ToListAsync();

        var restaurants = await _context.Places
            .AsNoTracking()
            .Where(p => p.CityID == id && p.IsActive && p.Category == "Restoran")
            .OrderBy(p => p.PlaceID)
            .ToListAsync();

        var foods = await _context.Foods
            .AsNoTracking()
            .Where(f => f.CityID == id)
            .OrderBy(f => f.FoodID)
            .ToListAsync();

        var userRoutePlaceIds = new HashSet<int>();
        if (User.Identity?.IsAuthenticated == true &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var savedIds = await _context.UserRoutes
                .AsNoTracking()
                .Where(ur => ur.UserID == userId)
                .Select(ur => ur.PlaceID)
                .ToListAsync();

            userRoutePlaceIds = savedIds.ToHashSet();
        }

        var viewModel = new CityDetailViewModel
        {
            City = city,
            Places = places,
            Restaurants = restaurants,
            Foods = foods,
            SelectedCategory = selectedCategory,
            UserRoutePlaceIds = userRoutePlaceIds
        };

        return View(viewModel);
    }
}
