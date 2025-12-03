using System.Net.Http.Json;
using Application.Profile.Dto;
using UserProfileDto = Application.Profile.Dto.UserProfileDto;

namespace Web.Client.Services;

public class UserApiService
{
    private readonly HttpClient _http;

    public UserApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<UserProfileDto?> GetProfileAsync()
        => await _http.GetFromJsonAsync<UserProfileDto>("api/user/me");

    public async Task<string?> GetCurrentUserIdAsync()
    {
        try
        {
            var me = await GetProfileAsync();
            return me?.Id;
        }
        catch
        {
            return null;
        }
    }
    public async Task<UserProfileDto?> GetPublicProfileAsync(string userId)
        => await _http.GetFromJsonAsync<UserProfileDto>($"api/user/{userId}");

    public async Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(UpdateUserProfileDto dto)
    {
        var response = await _http.PutAsJsonAsync("api/user/me", dto);

        if (response.IsSuccessStatusCode)
            return (true, null);
        
        string? errorMessage = response.Content is not null 
            ? await response.Content.ReadAsStringAsync() 
            : null;

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            errorMessage = "Username уже занят";

        return (false, errorMessage);
    }

    public async Task<string?> UploadAvatarAsync(MultipartFormDataContent form)
    {
        var response = await _http.PostAsync("api/user/me/avatar", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadAsStringAsync();
    }
}