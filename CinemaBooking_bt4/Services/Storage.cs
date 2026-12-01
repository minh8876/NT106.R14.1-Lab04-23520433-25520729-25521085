using System.Text.Json;
namespace CinemaBooking.Services;
public static class Storage
{
    public static string DataDir { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CinemaBookingLab4");
    public static string MoviesPath => Path.Combine(DataDir, "movies.json");
    public static string BookingsPath => Path.Combine(DataDir, "bookings.json");
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public static async Task SaveAsync<T>(string path, T data)
    {
        Directory.CreateDirectory(DataDir);
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(data, Options));
    }
    public static async Task<T> ReadAsync<T>(string path, T fallback)
    {
        if (!File.Exists(path)) return fallback;
        return JsonSerializer.Deserialize<T>(await File.ReadAllTextAsync(path), Options) ?? fallback;
    }
}
