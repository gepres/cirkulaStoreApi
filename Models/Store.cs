using System.ComponentModel.DataAnnotations;

namespace CirkulaStoresApi.Models;

public class Store
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? BannerUrl { get; set; }

    [Required]
    public double Latitude { get; set; }

    [Required]
    public double Longitude { get; set; }

    /// <summary>
    /// Hora de apertura en formato "HH:mm" (24h), ej: "09:00"
    /// </summary>
    [Required]
    [MaxLength(5)]
    public string OpenTime { get; set; } = string.Empty;

    /// <summary>
    /// Hora de cierre en formato "HH:mm" (24h), ej: "19:00"
    /// </summary>
    [Required]
    [MaxLength(5)]
    public string CloseTime { get; set; } = string.Empty;
}
