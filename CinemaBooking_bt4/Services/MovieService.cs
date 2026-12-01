using CinemaBooking.Models;
using HtmlAgilityPack;
using System.Net;
using HapHtmlDocument = HtmlAgilityPack.HtmlDocument;
namespace CinemaBooking.Services;
public class MovieService
{
    public const string SourceUrl = "https://betacinemas.vn/phim.htm";
    static readonly Uri BaseUri = new(SourceUrl);
    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(25) };
    public async Task<List<Movie>> FetchAsync(IProgress<int>? progress = null)
    {
        progress?.Report(10);
        using var response = await Client.GetAsync(SourceUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        progress?.Report(45);
        var doc = new HapHtmlDocument();
        doc.LoadHtml(html);
        var result = new Dictionary<string, Movie>(StringComparer.OrdinalIgnoreCase);
        var links = doc.DocumentNode.SelectNodes("//a[@href]") ?? new HtmlNodeCollection(null);
        int n = links.Count;
        for (int i = 0; i < n; i++)
        {
            var a = links[i];
            var href = ToAbsolute(a.GetAttributeValue("href", ""));
            if (href == "" || !Uri.TryCreate(href, UriKind.Absolute, out var uri) ||
                !uri.Host.EndsWith("betacinemas.vn", StringComparison.OrdinalIgnoreCase) ||
                !uri.AbsolutePath.Contains("phim", StringComparison.OrdinalIgnoreCase) ||
                uri.AbsolutePath.Equals("/phim.htm", StringComparison.OrdinalIgnoreCase)) continue;
            var img = a.SelectSingleNode(".//img") ?? a.ParentNode?.SelectSingleNode(".//img");
            var title = WebUtility.HtmlDecode(a.GetAttributeValue("title", "")).Trim();
            if (string.IsNullOrWhiteSpace(title)) title = WebUtility.HtmlDecode(img?.GetAttributeValue("alt", "") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title)) title = WebUtility.HtmlDecode(a.InnerText).Trim();
            if (string.IsNullOrWhiteSpace(title) || title.Length > 120) continue;
            var poster = ToAbsolute(img?.GetAttributeValue("data-src", "") ?? "");
            if (poster == "") poster = ToAbsolute(img?.GetAttributeValue("src", "") ?? "");
            if (!result.ContainsKey(href)) result[href] = new Movie { Title = title, DetailUrl = href, PosterUrl = poster };
            if (i % 10 == 0) progress?.Report(45 + (int)(45.0 * i / Math.Max(n, 1)));
        }
        progress?.Report(100);
        if (result.Count == 0) throw new InvalidOperationException("Không tìm thấy phim trong HTML. Website có thể đổi cấu trúc hoặc tải dữ liệu bằng JavaScript.");
        return result.Values.ToList();
    }
    static string ToAbsolute(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.StartsWith("data:") || raw.StartsWith("javascript:")) return "";
        return Uri.TryCreate(BaseUri, WebUtility.HtmlDecode(raw.Trim()), out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) ? uri.ToString() : "";
    }
}
