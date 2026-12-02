using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
};

var dbLock = new object();
var activeTokens = new ConcurrentDictionary<string, string>();
var dataFilePath = Path.Combine(AppContext.BaseDirectory, "data.json");

DatabaseStore db = LoadDatabase(dataFilePath, jsonOptions);

DatabaseStore LoadDatabase(string path, JsonSerializerOptions options)
{
    if (File.Exists(path))
    {
        try
        {
            string raw = File.ReadAllText(path);
            DatabaseStore? loaded = JsonSerializer.Deserialize<DatabaseStore>(raw, options);
            if (loaded != null)
            {
                loaded.Users ??= new List<UserAccount>();
                loaded.Dishes ??= new List<MonAnItem>();
                return loaded;
            }
        }
        catch
        {
        }
    }

    var seed = new DatabaseStore
    {
        NextUserId = 3,
        NextDishId = 8,
        Users = new List<UserAccount>
        {
            new UserAccount
            {
                Password = "123456",
                Info = new UserInfoDto
                {
                    Id = "1",
                    Username = "baonv",
                    Email = "baonv@uit.edu.vn",
                    FirstName = "Bao",
                    LastName = "Nguyen",
                    Sex = 0,
                    Birthday = "2002-04-20",
                    Language = "vi",
                    Phone = "0901234567"
                }
            },
            new UserAccount
            {
                Password = "123456",
                Info = new UserInfoDto
                {
                    Id = "2",
                    Username = "phatpt",
                    Email = "phatpt@uit.edu.vn",
                    FirstName = "Phat",
                    LastName = "Phan",
                    Sex = 0,
                    Birthday = "1995-08-15",
                    Language = "vi",
                    Phone = "0907654321"
                }
            }
        },
        Dishes = new List<MonAnItem>
        {
            new MonAnItem
            {
                Id = "1",
                TenMonAn = "Bún Bò Huế",
                Gia = 35000,
                MoTa = "Bún bò chuẩn vị Huế, nước dùng đậm đà",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/00/Bun-Bo-Hue-from-Huong-Giang-2011.jpg/320px-Bun-Bo-Hue-from-Huong-Giang-2011.jpg",
                DiaChi = "123 - ABC - DEF",
                NguoiDongGop = "baonv"
            },
            new MonAnItem
            {
                Id = "2",
                TenMonAn = "Phở Bò",
                Gia = 40000,
                MoTa = "Phở tái nạm gầu",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/53/Pho-Beef-Noodles-2008.jpg/320px-Pho-Beef-Noodles-2008.jpg",
                DiaChi = "345 - ABC - DEF",
                NguoiDongGop = "baonv"
            },
            new MonAnItem
            {
                Id = "3",
                TenMonAn = "Cơm Tấm Sườn Bì Chả",
                Gia = 40000,
                MoTa = "Cơm tấm sườn nướng mật ong",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b0/C%C6%A1m_T%E1%BA%A5m%2C_Da_Nang%2C_Vietnam.jpg/320px-C%C6%A1m_T%E1%BA%A5m%2C_Da_Nang%2C_Vietnam.jpg",
                DiaChi = "Cơm tấm - ABC - DEF",
                NguoiDongGop = "phatpt"
            },
            new MonAnItem
            {
                Id = "4",
                TenMonAn = "Hủ Tiếu Nam Vang",
                Gia = 30000,
                MoTa = "Hủ tiếu khô hoặc nước",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a2/Hu_tieu_Nam_Vang.jpg/320px-Hu_tieu_Nam_Vang.jpg",
                DiaChi = "Hủ tiếu - ABC - DEF",
                NguoiDongGop = "baonv"
            },
            new MonAnItem
            {
                Id = "5",
                TenMonAn = "Bún Chả Hà Nội",
                Gia = 45000,
                MoTa = "Chả nướng than hoa kèm nem rán",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/B%C3%BAn_ch%E1%BA%A3_H%C3%A0_N%E1%BB%99i.jpg/320px-B%C3%BAn_ch%E1%BA%A3_H%C3%A0_N%E1%BB%99i.jpg",
                DiaChi = "Bún chả - ABC - DEF",
                NguoiDongGop = "baonv"
            },
            new MonAnItem
            {
                Id = "6",
                TenMonAn = "Bánh Mì Thịt Nướng",
                Gia = 25000,
                MoTa = "Bánh mì giòn kèm đồ chua",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0c/B%C3%A1nh_m%C3%AC_th%E1%BB%8Bt_n%C6%B0%E1%BB%9Bng.png/320px-B%C3%A1nh_m%C3%AC_th%E1%BB%8Bt_n%C6%B0%E1%BB%9Bng.png",
                DiaChi = "Khu B - ĐHQG",
                NguoiDongGop = "phatpt"
            },
            new MonAnItem
            {
                Id = "7",
                TenMonAn = "Mì Quảng Gà",
                Gia = 38000,
                MoTa = "Mì quảng kèm bánh tráng nướng",
                HinhAnh = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Mi_Quang.jpg/320px-Mi_Quang.jpg",
                DiaChi = "Làng Đại Học",
                NguoiDongGop = "baonv"
            }
        }
    };

    SaveDatabase(seed);
    return seed;
}

void SaveDatabase(DatabaseStore store)
{
    string serialized = JsonSerializer.Serialize(store, jsonOptions);
    File.WriteAllText(dataFilePath, serialized);
}

string? GetAuthenticatedUsername(HttpContext context)
{
    string authHeader = context.Request.Headers["Authorization"].ToString();
    if (string.IsNullOrWhiteSpace(authHeader))
    {
        return null;
    }

    string[] parts = authHeader.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 2 || !string.Equals(parts[0], "Bearer", StringComparison.OrdinalIgnoreCase))
    {
        return null;
    }

    return activeTokens.TryGetValue(parts[1], out string? username) ? username : null;
}

MonAnListDto BuildPage(List<MonAnItem> source, int current, int pageSize)
{
    int safePage = Math.Max(1, current);
    int safeSize = Math.Max(1, pageSize);
    List<MonAnItem> items = source.Skip((safePage - 1) * safeSize).Take(safeSize).ToList();

    return new MonAnListDto
    {
        Data = items,
        Pagination = new PaginationDto
        {
            Current = safePage,
            PageSize = safeSize,
            Total = source.Count
        }
    };
}

app.MapGet("/", () => Results.Redirect("/docs"));

app.MapGet("/docs", () =>
{
    string html = """
        <!DOCTYPE html>
        <html lang="vi">
        <head><meta charset="utf-8"><title>Bai 7 - Local API Server</title></head>
        <body style="font-family:Segoe UI,sans-serif;padding:24px;">
            <h2>Bai 7 - Hom Nay An Gi API Server (Running)</h2>
            <ul>
                <li>POST /auth/token</li>
                <li>POST /api/v1/user/signup</li>
                <li>GET /api/v1/user/me</li>
                <li>POST /api/v1/monan/all</li>
                <li>POST /api/v1/monan/my-dishes</li>
                <li>POST /api/v1/monan/add</li>
                <li>DELETE /api/v1/monan/{id}</li>
            </ul>
        </body>
        </html>
        """;
    return Results.Content(html, "text/html");
});

app.MapPost("/auth/token", async (HttpContext context) =>
{
    if (!context.Request.HasFormContentType)
    {
        return Results.Json(new { detail = "Expected form-data" }, jsonOptions, statusCode: 400);
    }

    IFormCollection form = await context.Request.ReadFormAsync();
    string username = form["username"].ToString().Trim();
    string password = form["password"].ToString();

    lock (dbLock)
    {
        UserAccount? account = db.Users.FirstOrDefault(u =>
            string.Equals(u.Info.Username, username, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (account == null)
        {
            return Results.Json(new { detail = "Incorrect username or password" }, jsonOptions, statusCode: 401);
        }

        string token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("+", "")
            .Replace("/", "")
            .Replace("=", "") + "." + Guid.NewGuid().ToString("N");

        activeTokens[token] = account.Info.Username;

        return Results.Json(new
        {
            token_type = "Bearer",
            access_token = token
        }, jsonOptions);
    }
});

app.MapPost("/api/v1/user/signup", async (HttpContext context) =>
{
    SignupDto? req;
    try
    {
        req = await JsonSerializer.DeserializeAsync<SignupDto>(context.Request.Body, jsonOptions);
    }
    catch
    {
        return Results.Json(new { detail = "Invalid JSON payload" }, jsonOptions, statusCode: 400);
    }

    if (req == null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.Email))
    {
        return Results.Json(new { detail = "Username, Password và Email là bắt buộc" }, jsonOptions, statusCode: 422);
    }

    lock (dbLock)
    {
        bool exists = db.Users.Any(u =>
            string.Equals(u.Info.Username, req.Username.Trim(), StringComparison.OrdinalIgnoreCase) ||
            string.Equals(u.Info.Email, req.Email.Trim(), StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            return Results.Json(new { detail = "Username hoặc Email đã tồn tại" }, jsonOptions, statusCode: 400);
        }

        var created = new UserAccount
        {
            Password = req.Password,
            Info = new UserInfoDto
            {
                Id = (db.NextUserId++).ToString(),
                Username = req.Username.Trim(),
                Email = req.Email.Trim(),
                FirstName = req.FirstName ?? string.Empty,
                LastName = req.LastName ?? string.Empty,
                Sex = req.Sex,
                Birthday = req.Birthday ?? string.Empty,
                Language = string.IsNullOrWhiteSpace(req.Language) ? "vi" : req.Language,
                Phone = req.Phone ?? string.Empty
            }
        };

        db.Users.Add(created);
        SaveDatabase(db);

        return Results.Json(created.Info, jsonOptions, statusCode: 200);
    }
});

app.MapGet("/api/v1/user/me", (HttpContext context) =>
{
    string? username = GetAuthenticatedUsername(context);
    if (string.IsNullOrEmpty(username))
    {
        return Results.Json(new { detail = "Could not validate credentials" }, jsonOptions, statusCode: 401);
    }

    lock (dbLock)
    {
        UserAccount? account = db.Users.FirstOrDefault(u =>
            string.Equals(u.Info.Username, username, StringComparison.OrdinalIgnoreCase));

        if (account == null)
        {
            return Results.Json(new { detail = "User not found" }, jsonOptions, statusCode: 404);
        }

        return Results.Json(account.Info, jsonOptions);
    }
});

app.MapPost("/api/v1/monan/all", async (HttpContext context) =>
{
    PageRequestDto? req = null;
    try
    {
        req = await JsonSerializer.DeserializeAsync<PageRequestDto>(context.Request.Body, jsonOptions);
    }
    catch
    {
    }

    int current = req != null && req.Current > 0 ? req.Current : 1;
    int pageSize = req != null && req.PageSize > 0 ? req.PageSize : 5;

    lock (dbLock)
    {
        return Results.Json(BuildPage(db.Dishes, current, pageSize), jsonOptions);
    }
});

app.MapPost("/api/v1/monan/my-dishes", async (HttpContext context) =>
{
    string? username = GetAuthenticatedUsername(context);
    if (string.IsNullOrEmpty(username))
    {
        return Results.Json(new { detail = "Could not validate credentials" }, jsonOptions, statusCode: 401);
    }

    PageRequestDto? req = null;
    try
    {
        req = await JsonSerializer.DeserializeAsync<PageRequestDto>(context.Request.Body, jsonOptions);
    }
    catch
    {
    }

    int current = req != null && req.Current > 0 ? req.Current : 1;
    int pageSize = req != null && req.PageSize > 0 ? req.PageSize : 5;

    lock (dbLock)
    {
        List<MonAnItem> myDishes = db.Dishes
            .Where(d => string.Equals(d.NguoiDongGop, username, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Results.Json(BuildPage(myDishes, current, pageSize), jsonOptions);
    }
});

app.MapPost("/api/v1/monan/add", async (HttpContext context) =>
{
    string? username = GetAuthenticatedUsername(context);
    if (string.IsNullOrEmpty(username))
    {
        return Results.Json(new { detail = "Could not validate credentials" }, jsonOptions, statusCode: 401);
    }

    AddMonAnDto? req;
    try
    {
        req = await JsonSerializer.DeserializeAsync<AddMonAnDto>(context.Request.Body, jsonOptions);
    }
    catch
    {
        return Results.Json(new { detail = "Invalid JSON payload" }, jsonOptions, statusCode: 400);
    }

    if (req == null || string.IsNullOrWhiteSpace(req.TenMonAn))
    {
        return Results.Json(new { detail = "Tên món ăn không được để trống" }, jsonOptions, statusCode: 422);
    }

    lock (dbLock)
    {
        var created = new MonAnItem
        {
            Id = (db.NextDishId++).ToString(),
            TenMonAn = req.TenMonAn.Trim(),
            Gia = req.Gia,
            MoTa = req.MoTa ?? string.Empty,
            HinhAnh = req.HinhAnh ?? string.Empty,
            DiaChi = req.DiaChi ?? string.Empty,
            NguoiDongGop = username
        };

        db.Dishes.Insert(0, created);
        SaveDatabase(db);

        return Results.Json(created, jsonOptions, statusCode: 200);
    }
});

app.MapDelete("/api/v1/monan/{id}", (HttpContext context, string id) =>
{
    string? username = GetAuthenticatedUsername(context);
    if (string.IsNullOrEmpty(username))
    {
        return Results.Json(new { detail = "Could not validate credentials" }, jsonOptions, statusCode: 401);
    }

    lock (dbLock)
    {
        MonAnItem? dish = db.Dishes.FirstOrDefault(d => d.Id == id);
        if (dish == null)
        {
            return Results.Json(new { detail = "Không tìm thấy món ăn" }, jsonOptions, statusCode: 404);
        }

        if (!string.Equals(dish.NguoiDongGop, username, StringComparison.OrdinalIgnoreCase))
        {
            return Results.Json(new { detail = "Bạn không có quyền xóa món ăn này" }, jsonOptions, statusCode: 403);
        }

        db.Dishes.Remove(dish);
        SaveDatabase(db);

        return Results.Json(new { detail = "Xóa món ăn thành công" }, jsonOptions, statusCode: 200);
    }
});

app.Urls.Clear();
app.Urls.Add("http://localhost:5000");
app.Run();

public class DatabaseStore
{
    public int NextUserId { get; set; }
    public int NextDishId { get; set; }
    public List<UserAccount> Users { get; set; } = new List<UserAccount>();
    public List<MonAnItem> Dishes { get; set; } = new List<MonAnItem>();
}

public class UserAccount
{
    public string Password { get; set; } = string.Empty;
    public UserInfoDto Info { get; set; } = new UserInfoDto();
}

public class UserInfoDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("sex")]
    public int Sex { get; set; }

    [JsonPropertyName("birthday")]
    public string Birthday { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;
}

public class SignupDto
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("sex")]
    public int Sex { get; set; }

    [JsonPropertyName("birthday")]
    public string Birthday { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;
}

public class MonAnItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn { get; set; } = string.Empty;

    [JsonPropertyName("gia")]
    public double Gia { get; set; }

    [JsonPropertyName("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh { get; set; } = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi { get; set; } = string.Empty;

    [JsonPropertyName("nguoi_dong_gop")]
    public string NguoiDongGop { get; set; } = string.Empty;
}

public class AddMonAnDto
{
    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn { get; set; } = string.Empty;

    [JsonPropertyName("gia")]
    public double Gia { get; set; }

    [JsonPropertyName("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh { get; set; } = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi { get; set; } = string.Empty;
}

public class PageRequestDto
{
    [JsonPropertyName("current")]
    public int Current { get; set; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }
}

public class PaginationDto
{
    [JsonPropertyName("current")]
    public int Current { get; set; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class MonAnListDto
{
    [JsonPropertyName("data")]
    public List<MonAnItem> Data { get; set; } = new List<MonAnItem>();

    [JsonPropertyName("pagination")]
    public PaginationDto Pagination { get; set; } = new PaginationDto();
}