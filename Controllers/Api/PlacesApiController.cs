using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers.Api;

[ApiController]
[Route("api/places")]
public class PlacesApiController : ControllerBase
{
    private static readonly string[] ValidCategories = ["Tarihi", "Müze", "Doğa", "Restoran"];
    private readonly GeziRotamDbContext _context;

    public PlacesApiController(GeziRotamDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? cityId, [FromQuery] string? category, [FromQuery] bool includeInactive = false)
    {
        var query = _context.Places
            .AsNoTracking()
            .Include(p => p.City)
            .AsQueryable();

        if (!includeInactive || !User.IsInRole("Admin"))
        {
            query = query.Where(p => p.IsActive);
        }

        if (cityId.HasValue)
        {
            query = query.Where(p => p.CityID == cityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        var items = await query
            .OrderBy(p => p.CityID)
            .ThenBy(p => p.PlaceID)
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
                p.ImageUrl,
                p.IsActive
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var place = await _context.Places
            .AsNoTracking()
            .Include(p => p.City)
            .Where(p => p.PlaceID == id)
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
                p.ImageUrl,
                p.IsActive
            })
            .FirstOrDefaultAsync();

        if (place == null)
        {
            return NotFound(new { message = "Mekan bulunamadı." });
        }

        return Ok(place);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] PlaceUpsertRequest request)
    {
        if (!ValidCategories.Contains(request.Category))
        {
            return BadRequest(new { message = "Geçersiz kategori değeri." });
        }

        var cityExists = await _context.Cities.AnyAsync(c => c.CityID == request.CityID);
        if (!cityExists)
        {
            return BadRequest(new { message = "Geçerli bir şehir seçiniz." });
        }

        var place = new Place
        {
            CityID = request.CityID,
            PlaceName = request.PlaceName.Trim(),
            Category = request.Category,
            Description = request.Description.Trim(),
            Address = request.Address.Trim(),
            EntranceFee = request.EntranceFee,
            ImageUrl = NormalizeImageUrl(request.ImageUrl),
            IsActive = request.IsActive
        };

        _context.Places.Add(place);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = place.PlaceID }, new
        {
            place.PlaceID,
            place.CityID,
            place.PlaceName,
            place.Category,
            place.EntranceFee,
            place.ImageUrl,
            place.IsActive,
            message = $"{place.PlaceName} eklendi."
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] PlaceUpsertRequest request)
    {
        if (!ValidCategories.Contains(request.Category))
        {
            return BadRequest(new { message = "Geçersiz kategori değeri." });
        }

        var existing = await _context.Places.FindAsync(id);
        if (existing == null)
        {
            return NotFound(new { message = "Mekan bulunamadı." });
        }

        existing.CityID = request.CityID;
        existing.PlaceName = request.PlaceName.Trim();
        existing.Category = request.Category;
        existing.Description = request.Description.Trim();
        existing.Address = request.Address.Trim();
        existing.EntranceFee = request.EntranceFee;
        existing.ImageUrl = NormalizeImageUrl(request.ImageUrl);
        existing.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            existing.PlaceID,
            existing.PlaceName,
            existing.Category,
            existing.IsActive,
            message = $"{existing.PlaceName} güncellendi."
        });
    }

    [HttpPatch("{id:int}/toggle-status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var place = await _context.Places.FindAsync(id);
        if (place == null)
        {
            return NotFound(new { message = "Mekan bulunamadı." });
        }

        place.IsActive = !place.IsActive;
        // Pasife alınınca trg_Places_AfterUpdate_Deactivate tetikleyicisi kullanıcı rotalarını otomatik temizler
        await _context.SaveChangesAsync();

        return Ok(new
        {
            placeId = place.PlaceID,
            placeName = place.PlaceName,
            isActive = place.IsActive,
            message = place.IsActive
                ? $"{place.PlaceName} tekrar aktif hale getirildi."
                : $"{place.PlaceName} pasife alındı."
        });
    }

    private static string NormalizeImageUrl(string value)
    {
        var trimmed = value.Trim();
        return trimmed.StartsWith('/') ? trimmed : "/görseller/" + trimmed;
    }
}
