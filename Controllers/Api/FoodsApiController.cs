using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers.Api;

[ApiController]
[Route("api/foods")]
public class FoodsApiController : ControllerBase
{
    private readonly GeziRotamDbContext _context;

    public FoodsApiController(GeziRotamDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? cityId)
    {
        var query = _context.Foods
            .AsNoTracking()
            .Include(f => f.City)
            .AsQueryable();

        if (cityId.HasValue)
        {
            query = query.Where(f => f.CityID == cityId.Value);
        }

        var items = await query
            .OrderBy(f => f.CityID)
            .ThenBy(f => f.FoodID)
            .Select(f => new
            {
                f.FoodID,
                f.CityID,
                CityName = f.City != null ? f.City.CityName : "",
                f.FoodName,
                f.Description,
                f.ImageUrl
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var food = await _context.Foods
            .AsNoTracking()
            .Include(f => f.City)
            .Where(f => f.FoodID == id)
            .Select(f => new
            {
                f.FoodID,
                f.CityID,
                CityName = f.City != null ? f.City.CityName : "",
                f.FoodName,
                f.Description,
                f.ImageUrl
            })
            .FirstOrDefaultAsync();

        if (food == null)
        {
            return NotFound(new { message = "Yemek bulunamadı." });
        }

        return Ok(food);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] FoodUpsertRequest request)
    {
        var cityExists = await _context.Cities.AnyAsync(c => c.CityID == request.CityID);
        if (!cityExists)
        {
            return BadRequest(new { message = "Geçerli bir şehir seçiniz." });
        }

        var food = new Food
        {
            CityID = request.CityID,
            FoodName = request.FoodName.Trim(),
            Description = request.Description.Trim(),
            ImageUrl = request.ImageUrl.Trim().StartsWith('/') ? request.ImageUrl.Trim() : "/görseller/" + request.ImageUrl.Trim()
        };

        _context.Foods.Add(food);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = food.FoodID }, new
        {
            food.FoodID,
            food.CityID,
            food.FoodName,
            food.Description,
            food.ImageUrl,
            message = $"{food.FoodName} eklendi."
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] FoodUpsertRequest request)
    {
        var existing = await _context.Foods.FindAsync(id);
        if (existing == null)
        {
            return NotFound(new { message = "Yemek bulunamadı." });
        }

        existing.CityID = request.CityID;
        existing.FoodName = request.FoodName.Trim();
        existing.Description = request.Description.Trim();
        existing.ImageUrl = request.ImageUrl.Trim().StartsWith('/') ? request.ImageUrl.Trim() : "/görseller/" + request.ImageUrl.Trim();

        await _context.SaveChangesAsync();

        return Ok(new
        {
            existing.FoodID,
            existing.FoodName,
            message = $"{existing.FoodName} güncellendi."
        });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food == null)
        {
            return NotFound(new { message = "Yemek bulunamadı." });
        }

        var name = food.FoodName;
        _context.Foods.Remove(food);
        await _context.SaveChangesAsync();

        return Ok(new { foodId = id, message = $"{name} kaydı silindi." });
    }
}
