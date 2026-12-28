using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers;

public class HomeController : Controller
{
    private readonly GeziRotamDbContext _context;

    public HomeController(GeziRotamDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = q?.Trim();
        var model = new HomeViewModel
        {
            SearchQuery = query
        };

        var citiesQuery = _context.Cities
            .AsNoTracking()
            .OrderBy(c => c.CityID)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            model.Cities = await citiesQuery
                .Where(c => c.CityName.Contains(query) || c.Description.Contains(query))
                .ToListAsync();

            model.MatchingPlaces = await _context.Places
                .AsNoTracking()
                .Include(p => p.City)
                .Where(p => p.IsActive &&
                            (p.PlaceName.Contains(query) ||
                             p.Category.Contains(query) ||
                             p.Description.Contains(query) ||
                             (p.City != null && p.City.CityName.Contains(query))))
                .OrderBy(p => p.CityID)
                .ThenBy(p => p.PlaceName)
                .ToListAsync();
        }
        else
        {
            model.Cities = await citiesQuery.ToListAsync();
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
