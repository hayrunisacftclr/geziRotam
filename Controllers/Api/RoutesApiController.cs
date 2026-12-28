using System.Security.Claims;
using GeziRotam.Data;
using GeziRotam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers.Api;

[ApiController]
[Route("api/routes")]
[Authorize]
public class RoutesApiController : ControllerBase
{
    private readonly GeziRotamDbContext _context;

    public RoutesApiController(GeziRotamDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idValue, out var userId) ? userId : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyRoute()
    {
        var userId = GetCurrentUserId();
        var payload = await BuildRouteResponseAsync(userId);
        return Ok(payload);
    }

    [HttpPost]
    public async Task<IActionResult> AddStop([FromBody] AddRouteStopRequest request)
    {
        var userId = GetCurrentUserId();
        var place = await _context.Places
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PlaceID == request.PlaceId && p.IsActive);

        if (place == null)
        {
            return NotFound(new { message = "Seçilen mekan bulunamadı veya şu anda aktif değil." });
        }

        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC dbo.sp_AddPlaceToUserRoute @UserID = {userId}, @PlaceID = {request.PlaceId}");

            return Created(Url.Action(nameof(GetMyRoute)) ?? "/api/routes", new
            {
                placeId = place.PlaceID,
                placeName = place.PlaceName,
                message = $"{place.PlaceName} gezi rotanıza eklendi."
            });
        }
        catch (SqlException ex) when (ex.Number == 50003)
        {
            return Conflict(new { message = $"{place.PlaceName} zaten gezi rotanızda bulunuyor." });
        }
        catch (SqlException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{routeId:int}/move")]
    public async Task<IActionResult> MoveStop(int routeId, [FromBody] MoveRouteStopRequest request)
    {
        var userId = GetCurrentUserId();
        var direction = request.Direction?.Trim().ToUpperInvariant();
        if (direction is not ("UP" or "DOWN"))
        {
            return BadRequest(new { message = "Geçersiz yön bilgisi. UP veya DOWN gönderiniz." });
        }

        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC dbo.sp_MoveUserRouteStop @UserID = {userId}, @RouteID = {routeId}, @Direction = {direction}");
        }
        catch (SqlException ex) when (ex.Number == 50004)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (SqlException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var payload = await BuildRouteResponseAsync(userId);
        return Ok(payload);
    }

    [HttpDelete("{routeId:int}")]
    public async Task<IActionResult> RemoveStop(int routeId)
    {
        var userId = GetCurrentUserId();
        var item = await _context.UserRoutes
            .Include(ur => ur.Place)
            .FirstOrDefaultAsync(ur => ur.RouteID == routeId && ur.UserID == userId);

        if (item == null)
        {
            return NotFound(new { message = "Rota durağı bulunamadı." });
        }

        var placeName = item.Place?.PlaceName ?? "Durak";
        _context.UserRoutes.Remove(item);
        // Silme sonrası trg_UserRoutes_AfterDelete_Reorder tetikleyicisi kalan durakları yeniden sıralar
        await _context.SaveChangesAsync();

        var payload = await BuildRouteResponseAsync(userId);
        return Ok(new
        {
            message = $"{placeName} rotanızdan çıkarıldı.",
            route = payload
        });
    }

    private async Task<object> BuildRouteResponseAsync(int userId)
    {
        var items = await _context.UserRoutes
            .AsNoTracking()
            .Include(ur => ur.Place)
                .ThenInclude(p => p!.City)
            .Where(ur => ur.UserID == userId && ur.Place != null && ur.Place.IsActive)
            .OrderBy(ur => ur.StopOrder)
            .ThenBy(ur => ur.RouteID)
            .Select(ur => new
            {
                ur.RouteID,
                ur.StopOrder,
                ur.PlaceID,
                PlaceName = ur.Place!.PlaceName,
                Category = ur.Place.Category,
                Description = ur.Place.Description,
                Address = ur.Place.Address,
                EntranceFee = ur.Place.EntranceFee,
                ImageUrl = ur.Place.ImageUrl,
                CityID = ur.Place.CityID,
                CityName = ur.Place.City != null ? ur.Place.City.CityName : ""
            })
            .ToListAsync();

        var totalFee = items.Sum(x => x.EntranceFee);
        return new
        {
            count = items.Count,
            totalFee,
            stops = items
        };
    }
}
