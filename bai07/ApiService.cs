using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace bai07
{
    public static class ApiService
    {
        private const string BaseUrl = "https://nt106.uitiot.vn";
        private static readonly HttpClient Client;

        public static string AccessToken { get; private set; }
        public static string TokenType { get; private set; }
        public static UserInfo CurrentUser { get; private set; }

        public static bool IsAuthenticated
        {
            get { return !string.IsNullOrEmpty(AccessToken); }
        }

        static ApiService()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            Client = new HttpClient();
            Client.Timeout = TimeSpan.FromSeconds(30);
        }

        public static void Logout()
        {
            AccessToken = null;
            TokenType = null;
            CurrentUser = null;
            Client.DefaultRequestHeaders.Authorization = null;
        }

        private static string ExtractErrorMessage(string responseBody, HttpStatusCode statusCode)
        {
            try
            {
                JObject obj = JObject.Parse(responseBody);
                JToken detail = obj["detail"];
                if (detail != null)
                {
                    if (detail.Type == JTokenType.Array)
                    {
                        List<string> errors = new List<string>();
                        foreach (JToken item in detail)
                        {
                            string msg = item["msg"] != null ? item["msg"].ToString() : item.ToString();
                            errors.Add(msg);
                        }
                        return string.Join("\n", errors);
                    }
                    return detail.ToString();
                }
            }
            catch
            {
            }
            return string.IsNullOrWhiteSpace(responseBody) ? $"HTTP {(int)statusCode}" : responseBody;
        }

        public static async Task<ApiResult<UserInfo>> LoginAsync(string username, string password)
        {
            try
            {
                using (MultipartFormDataContent content = new MultipartFormDataContent())
                {
                    content.Add(new StringContent(username), "username");
                    content.Add(new StringContent(password), "password");

                    HttpResponseMessage response = await Client.PostAsync($"{BaseUrl}/auth/token", content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ApiResult<UserInfo>
                        {
                            Success = false,
                            Message = ExtractErrorMessage(responseString, response.StatusCode)
                        };
                    }

                    JObject obj = JObject.Parse(responseString);
                    TokenType = obj["token_type"] != null ? obj["token_type"].ToString() : "Bearer";
                    AccessToken = obj["access_token"] != null ? obj["access_token"].ToString() : string.Empty;

                    Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TokenType, AccessToken);

                    ApiResult<UserInfo> meResult = await GetCurrentUserAsync();
                    if (meResult.Success)
                    {
                        CurrentUser = meResult.Data;
                        return new ApiResult<UserInfo>
                        {
                            Success = true,
                            Message = "Đăng nhập thành công",
                            Data = CurrentUser
                        };
                    }

                    CurrentUser = new UserInfo { Username = username };
                    return new ApiResult<UserInfo>
                    {
                        Success = true,
                        Message = "Đăng nhập thành công",
                        Data = CurrentUser
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult<UserInfo>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }

        public static async Task<ApiResult<UserInfo>> GetCurrentUserAsync()
        {
            try
            {
                HttpResponseMessage response = await Client.GetAsync($"{BaseUrl}/api/v1/user/me");
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResult<UserInfo>
                    {
                        Success = false,
                        Message = ExtractErrorMessage(responseString, response.StatusCode)
                    };
                }

                UserInfo user = JsonConvert.DeserializeObject<UserInfo>(responseString);
                return new ApiResult<UserInfo>
                {
                    Success = true,
                    Data = user
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<UserInfo>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }

        public static async Task<ApiResult<string>> SignupAsync(SignupRequest request)
        {
            try
            {
                string json = JsonConvert.SerializeObject(request);
                using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await Client.PostAsync($"{BaseUrl}/api/v1/user/signup", content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = ExtractErrorMessage(responseString, response.StatusCode)
                        };
                    }

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "Đăng ký tài khoản thành công",
                        Data = responseString
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }

        public static async Task<ApiResult<MonAnListResponse>> GetAllMonAnAsync(int current, int pageSize)
        {
            return await GetMonAnByEndpointAsync($"{BaseUrl}/api/v1/monan/all", current, pageSize);
        }

        public static async Task<ApiResult<MonAnListResponse>> GetMyMonAnAsync(int current, int pageSize)
        {
            return await GetMonAnByEndpointAsync($"{BaseUrl}/api/v1/monan/my-dishes", current, pageSize);
        }

        private static async Task<ApiResult<MonAnListResponse>> GetMonAnByEndpointAsync(string endpoint, int current, int pageSize)
        {
            try
            {
                string json = JsonConvert.SerializeObject(new { current = current, pageSize = pageSize });
                using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await Client.PostAsync(endpoint, content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ApiResult<MonAnListResponse>
                        {
                            Success = false,
                            Message = ExtractErrorMessage(responseString, response.StatusCode)
                        };
                    }

                    MonAnListResponse data = JsonConvert.DeserializeObject<MonAnListResponse>(responseString);
                    if (data == null)
                    {
                        data = new MonAnListResponse
                        {
                            Data = new List<MonAn>(),
                            Pagination = new PaginationInfo { Current = current, PageSize = pageSize, Total = 0 }
                        };
                    }
                    if (data.Data == null)
                    {
                        data.Data = new List<MonAn>();
                    }
                    if (data.Pagination == null)
                    {
                        data.Pagination = new PaginationInfo { Current = current, PageSize = pageSize, Total = data.Data.Count };
                    }

                    return new ApiResult<MonAnListResponse>
                    {
                        Success = true,
                        Data = data
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult<MonAnListResponse>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }

        public static async Task<ApiResult<MonAn>> AddMonAnAsync(AddMonAnRequest request)
        {
            try
            {
                string json = JsonConvert.SerializeObject(request);
                using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await Client.PostAsync($"{BaseUrl}/api/v1/monan/add", content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ApiResult<MonAn>
                        {
                            Success = false,
                            Message = ExtractErrorMessage(responseString, response.StatusCode)
                        };
                    }

                    MonAn created = JsonConvert.DeserializeObject<MonAn>(responseString);
                    return new ApiResult<MonAn>
                    {
                        Success = true,
                        Message = "Thêm món ăn thành công",
                        Data = created
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult<MonAn>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }

        public static async Task<ApiResult<string>> DeleteMonAnAsync(string monAnId)
        {
            try
            {
                HttpResponseMessage response = await Client.DeleteAsync($"{BaseUrl}/api/v1/monan/{monAnId}");
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = ExtractErrorMessage(responseString, response.StatusCode)
                    };
                }

                return new ApiResult<string>
                {
                    Success = true,
                    Message = "Xóa món ăn thành công",
                    Data = responseString
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Lỗi kết nối: {ex.Message}"
                };
            }
        }
    }
}
