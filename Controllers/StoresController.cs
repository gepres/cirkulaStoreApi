using CirkulaStoresApi.Data;
using CirkulaStoresApi.DTOs;
using CirkulaStoresApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CirkulaStoresApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public StoresController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las tiendas con distancia al origen y estado de apertura.
    /// </summary>
    /// <param name="latitude">Latitud del punto de origen</param>
    /// <param name="longitude">Longitud del punto de origen</param>
    [HttpGet]
    public async Task<ActionResult<object>> GetStores(
        [FromQuery] double latitude,
        [FromQuery] double longitude)
    {
        var stores = await _context.Stores.AsNoTracking().ToListAsync();

        var now = DateTime.Now.TimeOfDay;

        var result = stores.Select(store =>
        {
            var distanceInKm = CalculateDistanceKm(latitude, longitude, store.Latitude, store.Longitude);
            var isOpen = IsStoreOpen(store.OpenTime, store.CloseTime, now);

            return new StoreResponseDto
            {
                Id = store.Id,
                Name = store.Name,
                BannerUrl = store.BannerUrl,
                Latitude = store.Latitude,
                Longitude = store.Longitude,
                OpenTime = FormatTimeTo12h(store.OpenTime),
                CloseTime = FormatTimeTo12h(store.CloseTime),
                DistanceInKm = Math.Round(distanceInKm, 2),
                IsOpen = isOpen
            };
        })
        .OrderBy(s => s.DistanceInKm)
        .ToList();

        return Ok(new { stores = result });
    }

    /// <summary>
    /// Obtiene una tienda por su ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Store>> GetStore(int id)
    {
        var store = await _context.Stores.FindAsync(id);

        if (store is null)
            return NotFound(new { message = $"No se encontró la tienda con ID {id}." });

        return Ok(store);
    }

    /// <summary>
    /// Crea una nueva tienda.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Store>> CreateStore([FromBody] CreateStoreDto dto)
    {
        if (!IsValidTime(dto.OpenTime) || !IsValidTime(dto.CloseTime))
            return BadRequest(new { message = "OpenTime y CloseTime deben tener formato 24h 'HH:mm' (ej: '09:00')." });

        var store = new Store
        {
            Name = dto.Name,
            BannerUrl = dto.BannerUrl,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            OpenTime = dto.OpenTime,
            CloseTime = dto.CloseTime
        };

        _context.Stores.Add(store);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStore), new { id = store.Id }, store);
    }

    /// <summary>
    /// Actualiza una tienda existente.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStore(int id, [FromBody] UpdateStoreDto dto)
    {
        var store = await _context.Stores.FindAsync(id);

        if (store is null)
            return NotFound(new { message = $"No se encontró la tienda con ID {id}." });

        if (!IsValidTime(dto.OpenTime) || !IsValidTime(dto.CloseTime))
            return BadRequest(new { message = "OpenTime y CloseTime deben tener formato 24h 'HH:mm' (ej: '09:00')." });

        store.Name = dto.Name;
        store.BannerUrl = dto.BannerUrl;
        store.Latitude = dto.Latitude;
        store.Longitude = dto.Longitude;
        store.OpenTime = dto.OpenTime;
        store.CloseTime = dto.CloseTime;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Elimina una tienda por su ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStore(int id)
    {
        var store = await _context.Stores.FindAsync(id);

        if (store is null)
            return NotFound(new { message = $"No se encontró la tienda con ID {id}." });

        _context.Stores.Remove(store);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ─── Helpers ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Calcula la distancia entre dos coordenadas usando la fórmula de Haversine.
    /// Devuelve la distancia en kilómetros.
    /// </summary>
    private static double CalculateDistanceKm(
        double lat1, double lon1,
        double lat2, double lon2)
    {
        const double EarthRadiusKm = 6371.0;

        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKm * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    /// <summary>
    /// Determina si una tienda está abierta comparando la hora actual con su rango.
    /// OpenTime y CloseTime deben estar en formato "HH:mm" (24h).
    /// </summary>
    private static bool IsStoreOpen(string openTime, string closeTime, TimeSpan currentTime)
    {
        if (!TimeSpan.TryParse(openTime, out var open) ||
            !TimeSpan.TryParse(closeTime, out var close))
            return false;

        // Manejo de horarios que cruzan la medianoche (ej: 22:00 - 02:00)
        if (open <= close)
            return currentTime >= open && currentTime <= close;
        else
            return currentTime >= open || currentTime <= close;
    }

    /// <summary>
    /// Convierte hora "HH:mm" (24h) a formato "hh:mm AM/PM" para la respuesta.
    /// Usa cultura invariante para evitar variaciones por locale (ej: "A. M." en español).
    /// </summary>
    private static string FormatTimeTo12h(string time24)
    {
        if (!TimeSpan.TryParse(time24, out var ts))
            return time24;

        var dt = DateTime.Today.Add(ts);
        // Cultura invariante garantiza "AM"/"PM" sin puntos ni espacios
        return dt.ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture).ToUpper();
    }

    /// <summary>
    /// Valida que el string tenga formato de hora "HH:mm".
    /// </summary>
    private static bool IsValidTime(string time) =>
        TimeSpan.TryParseExact(time, @"hh\:mm", null, out _);
}
