using System.Net.Http.Headers;
using System.Text.Json;

namespace Lab4_Bai6.Services;

public sealed class ApiService : IDisposable
{
    public const string LoginUrl = "https://nt106.uitiot.vn/auth/token";
    public const string ProfileUrl = "https://nt106.uitiot.vn/api/v1/user/me";
    private readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(25) };
    private string? accessToken;
    private string tokenType = "Bearer";
    public bool IsLoggedIn => !string.IsNullOrWhiteSpace(accessToken);

    public async Task LoginAsync(string url, string username, string password)
    {
        Logout();
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(username), "username");
        content.Add(new StringContent(password), "password");
        using var response = await client.PostAsync(url, content);
        var body = await response.Content.ReadAsStringAsync();
        using var document = ParseJson(body, response.StatusCode);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(GetError(document.RootElement, $"HTTP {(int)response.StatusCode}"));
        var root = document.RootElement;
        var token = ReadString(root, "access_token");
        var type = ReadString(root, "token_type");
        if (string.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Server không trả về access_token.");
        accessToken = token;
        tokenType = string.IsNullOrWhiteSpace(type) ? "Bearer" : type;
    }

    public async Task<string> GetProfileAsync()
    {
        if (!IsLoggedIn) throw new InvalidOperationException("Bạn cần đăng nhập trước.");
        using var request = new HttpRequestMessage(HttpMethod.Get, ProfileUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue(tokenType, accessToken);
        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) Logout();
            try
            {
                using var error = JsonDocument.Parse(body);
                throw new InvalidOperationException(GetError(error.RootElement, $"HTTP {(int)response.StatusCode}"));
            }
            catch (JsonException) { throw new InvalidOperationException($"HTTP {(int)response.StatusCode}: {body}"); }
        }
        using var parsed = ParseJson(body, response.StatusCode);
        return JsonSerializer.Serialize(parsed.RootElement, new JsonSerializerOptions { WriteIndented = true });
    }

    static JsonDocument ParseJson(string body, System.Net.HttpStatusCode status)
    {
        try { return JsonDocument.Parse(body); }
        catch (JsonException) { throw new InvalidOperationException($"Server trả về dữ liệu không phải JSON (HTTP {(int)status})."); }
    }
    static string ReadString(JsonElement root, string key) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty(key, out var value) ? value.ToString() : "";
    static string GetError(JsonElement root, string fallback)
    {
        var detail = ReadString(root, "detail");
        return string.IsNullOrWhiteSpace(detail) ? fallback : detail;
    }
    public void Logout() { accessToken = null; tokenType = "Bearer"; }
    public void Dispose() { Logout(); client.Dispose(); }
}
