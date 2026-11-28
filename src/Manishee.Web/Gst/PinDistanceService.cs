using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Gst;

/// <summary>
/// Where the e-way bill distance is looked up ("PinDistance" section): OpenStreetMap's Nominatim places a PIN code, OSRM
/// gives the road distance between two places. Both are free public services without a key.
/// </summary>
public sealed class PinDistanceOptions
{
    public string GeocodeUrl { get; set; } = "https://nominatim.openstreetmap.org";
    // http: the OSRM server's TLS cannot be negotiated by Windows 10's TLS 1.2 stack; only two map points are sent.
    public string RouteUrl { get; set; } = "http://router.project-osrm.org";
}

/// <summary>The road distance in whole kilometres (at least 1), or why there is none.</summary>
public sealed record PinDistance(double? Km, string? Error);

/// <summary>
/// The E_Way Bill tab's Distance (KM), filled on the form: the road distance between two PIN codes. Places and distances
/// are kept in memory, and Nominatim is asked at most once a second (its usage policy).
/// </summary>
public sealed class PinDistanceService(HttpClient http, IMemoryCache cache, Microsoft.Extensions.Options.IOptions<PinDistanceOptions> options,
    ILogger<PinDistanceService> logger)
{
    private static readonly SemaphoreSlim GeocodeGate = new(1, 1);
    private static DateTime lastGeocode = DateTime.MinValue;

    public static bool IsPin(string? pin) => pin is { Length: 6 } && pin.All(char.IsAsciiDigit) && pin[0] != '0';

    public async Task<PinDistance> KmAsync(string fromPin, string toPin, CancellationToken ct)
    {
        var key = $"pin-distance:{fromPin}:{toPin}";
        if (cache.TryGetValue(key, out double km))
            return new(km, null);
        try
        {
            var from = await PlaceAsync(fromPin, ct);
            if (from is null)
                return new(null, $"PIN code {fromPin} was not found on the map: type the distance.");
            var to = await PlaceAsync(toPin, ct);
            if (to is null)
                return new(null, $"PIN code {toPin} was not found on the map: type the distance.");
            var url = $"{options.Value.RouteUrl.TrimEnd('/')}/route/v1/driving/{C(from.Value.Lon)},{C(from.Value.Lat)};{C(to.Value.Lon)},{C(to.Value.Lat)}?overview=false";
            var json = JsonNode.Parse(await http.GetStringAsync(url, ct));
            if (json?["routes"]?[0]?["distance"]?.GetValue<double>() is not { } metres)
                return new(null, "No road route found between the PIN codes: type the distance.");
            km = Math.Max(1, Math.Round(metres / 1000));
            cache.Set(key, km, TimeSpan.FromDays(7));
            return new(km, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException or InvalidOperationException)
        {
            logger.LogWarning(ex, "Distance lookup {From} -> {To} failed", fromPin, toPin);
            return new(null, "The distance could not be looked up (map service not reachable): type the distance.");
        }
    }

    private async Task<(double Lat, double Lon)?> PlaceAsync(string pin, CancellationToken ct)
    {
        var key = "pin-place:" + pin;
        if (cache.TryGetValue(key, out (double Lat, double Lon) place))
            return place;
        await GeocodeGate.WaitAsync(ct);
        try
        {
            var wait = lastGeocode.AddSeconds(1.1) - DateTime.UtcNow;
            if (wait > TimeSpan.Zero)
                await Task.Delay(wait, ct);
            lastGeocode = DateTime.UtcNow;
            var url = $"{options.Value.GeocodeUrl.TrimEnd('/')}/search?postalcode={pin}&countrycodes=in&format=jsonv2&limit=1";
            var json = JsonNode.Parse(await http.GetStringAsync(url, ct));
            var hit = json is JsonArray { Count: > 0 } a ? a[0] : null;
            if (hit is null
                || !double.TryParse(hit["lat"]?.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
                || !double.TryParse(hit["lon"]?.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
                return null;
            place = (lat, lon);
            cache.Set(key, place, TimeSpan.FromDays(30));
            return place;
        }
        finally { GeocodeGate.Release(); }
    }

    private static string C(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
}
