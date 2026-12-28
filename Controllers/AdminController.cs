using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private static readonly string[] Categories = ["Tarihi", "Müze", "Doğa", "Restoran"];
    private readonly GeziRotamDbContext _context;

    public AdminController(GeziRotamDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string tab = "places")
    {
        var activeTab = tab is "cities" or "places" or "foods" ? tab : "places";

        var model = new AdminDashboardViewModel
        {
            ActiveTab = activeTab,
            Cities = await _context.Cities
                .AsNoTracking()
                .Include(c => c.Places)
                .Include(c => c.Foods)
                .OrderBy(c => c.CityID)
                .ToListAsync(),
            Places = await _context.Places
                .AsNoTracking()
                .Include(p => p.City)
                .OrderBy(p => p.CityID)
                .ThenBy(p => p.PlaceName)
                .ToListAsync(),
            Foods = await _context.Foods
                .AsNoTracking()
                .Include(f => f.City)
                .OrderBy(f => f.CityID)
                .ThenBy(f => f.FoodName)
                .ToListAsync()
        };

        return View(model);
    }

    // ==================== ŞEHİRLER ====================

    [HttpGet]
    public IActionResult CreateCity()
    {
        return View(new City { ImageUrl = "/görseller/" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCity(City city)
    {
        city.ImageUrl = NormalizeImageUrl(city.ImageUrl);

        if (!ModelState.IsValid)
        {
            return View(city);
        }

        _context.Cities.Add(city);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{city.CityName} şehri eklendi.";
        return RedirectToAction(nameof(Index), new { tab = "cities" });
    }

    [HttpGet]
    public async Task<IActionResult> EditCity(int id)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city == null)
        {
            return NotFound();
        }

        return View(city);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCity(int id, City city)
    {
        if (id != city.CityID)
        {
            return BadRequest();
        }

        city.ImageUrl = NormalizeImageUrl(city.ImageUrl);

        if (!ModelState.IsValid)
        {
            return View(city);
        }

        var existing = await _context.Cities.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.CityName = city.CityName.Trim();
        existing.Description = city.Description.Trim();
        existing.ImageUrl = city.ImageUrl;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{existing.CityName} bilgileri güncellendi.";
        return RedirectToAction(nameof(Index), new { tab = "cities" });
    }

    // ==================== MEKANLAR ====================

    [HttpGet]
    public async Task<IActionResult> CreatePlace()
    {
        await PopulateSelectListsAsync();
        return View(new Place { IsActive = true, ImageUrl = "/görseller/" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlace(Place place)
    {
        ApplyFlexibleEntranceFee(place);
        place.ImageUrl = NormalizeImageUrl(place.ImageUrl);

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(place.CityID, place.Category);
            return View(place);
        }

        place.PlaceName = place.PlaceName.Trim();
        place.Description = place.Description.Trim();
        place.Address = place.Address.Trim();

        _context.Places.Add(place);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{place.PlaceName} mekanı eklendi.";
        return RedirectToAction(nameof(Index), new { tab = "places" });
    }

    [HttpGet]
    public async Task<IActionResult> EditPlace(int id)
    {
        var place = await _context.Places.FindAsync(id);
        if (place == null)
        {
            return NotFound();
        }

        await PopulateSelectListsAsync(place.CityID, place.Category);
        return View(place);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlace(int id, Place place)
    {
        if (id != place.PlaceID)
        {
            return BadRequest();
        }

        ApplyFlexibleEntranceFee(place);
        place.ImageUrl = NormalizeImageUrl(place.ImageUrl);

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(place.CityID, place.Category);
            return View(place);
        }

        var existing = await _context.Places.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.CityID = place.CityID;
        existing.PlaceName = place.PlaceName.Trim();
        existing.Category = place.Category;
        existing.Description = place.Description.Trim();
        existing.Address = place.Address.Trim();
        existing.EntranceFee = place.EntranceFee;
        existing.ImageUrl = place.ImageUrl;
        existing.IsActive = place.IsActive;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{existing.PlaceName} güncellendi.";
        return RedirectToAction(nameof(Index), new { tab = "places" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePlaceStatus(int id)
    {
        var place = await _context.Places.FindAsync(id);
        if (place == null)
        {
            return NotFound();
        }

        place.IsActive = !place.IsActive;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = place.IsActive
            ? $"{place.PlaceName} tekrar aktif hale getirildi."
            : $"{place.PlaceName} pasife alındı.";

        return RedirectToAction(nameof(Index), new { tab = "places" });
    }

    // ==================== YEMEKLER ====================

    [HttpGet]
    public async Task<IActionResult> CreateFood()
    {
        await PopulateSelectListsAsync();
        return View(new Food { ImageUrl = "/görseller/" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFood(Food food)
    {
        food.ImageUrl = NormalizeImageUrl(food.ImageUrl);

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(food.CityID);
            return View(food);
        }

        food.FoodName = food.FoodName.Trim();
        food.Description = food.Description.Trim();

        _context.Foods.Add(food);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{food.FoodName} yemeği eklendi.";
        return RedirectToAction(nameof(Index), new { tab = "foods" });
    }

    [HttpGet]
    public async Task<IActionResult> EditFood(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food == null)
        {
            return NotFound();
        }

        await PopulateSelectListsAsync(food.CityID);
        return View(food);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFood(int id, Food food)
    {
        if (id != food.FoodID)
        {
            return BadRequest();
        }

        food.ImageUrl = NormalizeImageUrl(food.ImageUrl);

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(food.CityID);
            return View(food);
        }

        var existing = await _context.Foods.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.CityID = food.CityID;
        existing.FoodName = food.FoodName.Trim();
        existing.Description = food.Description.Trim();
        existing.ImageUrl = food.ImageUrl;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{existing.FoodName} güncellendi.";
        return RedirectToAction(nameof(Index), new { tab = "foods" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFood(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food != null)
        {
            var foodName = food.FoodName;
            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{foodName} kaydı silindi.";
        }

        return RedirectToAction(nameof(Index), new { tab = "foods" });
    }

    private async Task PopulateSelectListsAsync(int? selectedCityId = null, string? selectedCategory = null)
    {
        var cities = await _context.Cities
            .AsNoTracking()
            .OrderBy(c => c.CityName)
            .ToListAsync();

        ViewBag.Cities = new SelectList(cities, nameof(City.CityID), nameof(City.CityName), selectedCityId);
        ViewBag.Categories = new SelectList(Categories, selectedCategory);
    }

    private void ApplyFlexibleEntranceFee(Place place)
    {
        if (Request.Form.TryGetValue(nameof(Place.EntranceFee), out var rawValue))
        {
            var normalized = rawValue.ToString().Trim().Replace(',', '.');
            if (decimal.TryParse(
                    normalized,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var parsed) && parsed >= 0)
            {
                place.EntranceFee = parsed;
                ModelState.Remove(nameof(Place.EntranceFee));
            }
        }
    }

    private static string NormalizeImageUrl(string? imageUrl)
    {
        var value = imageUrl?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (!value.StartsWith("/"))
        {
            value = "/görseller/" + value;
        }

        return value;
    }
}
