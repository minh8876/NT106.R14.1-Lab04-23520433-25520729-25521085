using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace bai07
{
    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class UserInfo
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("sex")]
        public int Sex { get; set; }

        [JsonProperty("birthday")]
        public string Birthday { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }
    }

    public class SignupRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("sex")]
        public int Sex { get; set; }

        [JsonProperty("birthday")]
        public string Birthday { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }
    }

    public class MonAn
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("ten_mon_an")]
        public string TenMonAn { get; set; }

        [JsonProperty("gia")]
        public double Gia { get; set; }

        [JsonProperty("mo_ta")]
        public string MoTa { get; set; }

        [JsonProperty("hinh_anh")]
        public string HinhAnh { get; set; }

        [JsonProperty("dia_chi")]
        public string DiaChi { get; set; }

        [JsonProperty("nguoi_dong_gop")]
        public string NguoiDongGop { get; set; }
    }

    public class AddMonAnRequest
    {
        [JsonProperty("ten_mon_an")]
        public string TenMonAn { get; set; }

        [JsonProperty("gia")]
        public double Gia { get; set; }

        [JsonProperty("mo_ta")]
        public string MoTa { get; set; }

        [JsonProperty("hinh_anh")]
        public string HinhAnh { get; set; }

        [JsonProperty("dia_chi")]
        public string DiaChi { get; set; }
    }

    public class PaginationInfo
    {
        [JsonProperty("current")]
        public int Current { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }
    }

    public class MonAnListResponse
    {
        [JsonProperty("data")]
        public List<MonAn> Data { get; set; }

        [JsonProperty("pagination")]
        public PaginationInfo Pagination { get; set; }
    }
}
