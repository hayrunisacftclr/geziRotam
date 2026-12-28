using System.Security.Claims;
using GeziRotam.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Controllers;

[Authorize]
public class RoutesController : Controller
{
    private readonly GeziRotamDbContext _context;

    public RoutesController(GeziRotamDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idValue, out var userId) ? userId : 0;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();

        var routes = await _context.UserRoutes
            .Include(ur => ur.Place)
                .ThenInclude(p => p!.City)
            .Where(ur => ur.UserID == userId && ur.Place != null && ur.Place.IsActive)
            .OrderBy(ur => ur.StopOrder)
            .ThenBy(ur => ur.RouteID)
            .ToListAsync();

        return View(routes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int placeId, string? returnUrl)
    {
        var userId = GetCurrentUserId();
        var place = await _context.Places
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PlaceID == placeId && p.IsActive);

        if (place == null)
        {
            TempData["ErrorMessage"] = "Seçilen mekan bulunamadı veya şu anda aktif değil.";
            return RedirectToAction("Index", "Home");
        }

        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC dbo.sp_AddPlaceToUserRoute @UserID = {userId}, @PlaceID = {placeId}");

            TempData["SuccessMessage"] = $"{place.PlaceName} gezi rotanıza eklendi.";
        }
        catch (SqlException ex) when (ex.Number == 50003)
        {
            TempData["InfoMessage"] = $"{place.PlaceName} zaten gezi rotanızda bulunuyor.";
        }
        catch (SqlException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Details", "Cities", new { id = place.CityID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveUp(int routeId)
    {
        var userId = GetCurrentUserId();
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC dbo.sp_MoveUserRouteStop @UserID = {userId}, @RouteID = {routeId}, @Direction = {"UP"}");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveDown(int routeId)
    {
        var userId = GetCurrentUserId();
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC dbo.sp_MoveUserRouteStop @UserID = {userId}, @RouteID = {routeId}, @Direction = {"DOWN"}");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int routeId)
    {
        var userId = GetCurrentUserId();
        var item = await _context.UserRoutes
            .Include(ur => ur.Place)
            .FirstOrDefaultAsync(ur => ur.RouteID == routeId && ur.UserID == userId);

        if (item != null)
        {
            var placeName = item.Place?.PlaceName ?? "Durak";
            _context.UserRoutes.Remove(item);
            // Silme sonrası trg_UserRoutes_AfterDelete_Reorder tetikleyicisi StopOrder sırasını otomatik günceller
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{placeName} rotanızdan çıkarıldı.";
        }

        return RedirectToAction(nameof(Index));
    }
}
