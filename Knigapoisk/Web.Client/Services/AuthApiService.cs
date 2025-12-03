using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Auth.Dto;
using Application.Profile.Dto;
using Blazored.LocalStorage;
using Web.Client.Models.Dtos;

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

    public bool IsAuthenticated { get; private set; }
    public string? Role { get; private set; }

    public async Task InitializeAsync()
    {
        var token = await _storage.GetItemAsync<string>("authToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            IsAuthenticated = true;
            var profile = await _http.GetFromJsonAsync<UserProfileDto>("api/user/me");
            Role = profile?.Role;
        }
    }

    public async Task<bool> LoginAsync(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);

        if (!response.IsSuccessStatusCode)
            return false;

        var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

        if (data is null || string.IsNullOrWhiteSpace(data.accessToken))
            return false;

        await _storage.SetItemAsync("authToken", data.accessToken);
        await _storage.SetItemAsync("refreshToken", data.refreshToken);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", data.accessToken);

        IsAuthenticated = true;
        
        var profile = await _http.GetFromJsonAsync<UserProfileDto>("api/user/me");
        Role = profile?.Role;

        return true;
    }

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", dto);
        return response.IsSuccessStatusCode;
    }
    
    public async Task LogoutAsync()
    {
        await _storage.RemoveItemAsync("authToken");
        await _storage.RemoveItemAsync("refreshToken");
        _http.DefaultRequestHeaders.Authorization = null;
        IsAuthenticated = false;
    }

}