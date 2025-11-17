using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Auth.Dto;
using Blazored.LocalStorage;

namespace Web.Client.Services;

public class AuthApiService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _storage;

    public AuthApiService(HttpClient http, ILocalStorageService storage)
    {
        _http = http;
        _storage = storage;
    }

    public async Task<bool> LoginAsync(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);

        if (!response.IsSuccessStatusCode)
            return false;

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();

        await _storage.SetItemAsync("authToken", token);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return true;
    }

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", dto);
        return response.IsSuccessStatusCode;
    }

    private class LoginResponse
    {
        public string Token { get; set; } = "";
    }
}