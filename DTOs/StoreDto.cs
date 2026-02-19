namespace CirkulaStoresApi.DTOs;

/// <summary>
/// Respuesta del GET /api/stores con distancia e indicador de apertura
/// </summary>
public class StoreResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? BannerUrl { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string OpenTime { get; set; } = string.Empty;
    public string CloseTime { get; set; } = string.Empty;
    public double DistanceInKm { get; set; }
    public bool IsOpen { get; set; }
}

/// <summary>
/// Payload para crear una tienda (POST)
/// </summary>
public class CreateStoreDto
{
    public string Name { get; set; } = string.Empty;
    public string? BannerUrl { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    /// <summary>Formato 24h "HH:mm", ej: "09:00"</summary>
    public string OpenTime { get; set; } = string.Empty;

    /// <summary>Formato 24h "HH:mm", ej: "19:00"</summary>
    public string CloseTime { get; set; } = string.Empty;
}

/// <summary>
/// Payload para actualizar una tienda (PUT)
/// </summary>
public class UpdateStoreDto
{
    public string Name { get; set; } = string.Empty;
    public string? BannerUrl { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string OpenTime { get; set; } = string.Empty;
    public string CloseTime { get; set; } = string.Empty;
}
