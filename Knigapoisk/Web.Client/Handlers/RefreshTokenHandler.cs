using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Web.Client.Models.Dtos;

public class RefreshTokenHandler : DelegatingHandler
{
    private readonly ILocalStorageService _storage;
    private readonly NavigationManager _nav;

    public RefreshTokenHandler(ILocalStorageService storage, NavigationManager nav)
    {
        _storage = storage;
        _nav = nav;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var token = await _storage.GetItemAsync<string>("authToken");

        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, ct);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        var refreshToken = await _storage.GetItemAsync<string>("refreshToken");
        if (string.IsNullOrEmpty(refreshToken))
            return response;

        var http = new HttpClient { BaseAddress = new Uri("http://localhost:5140") };
        var refreshResult = await http.PostAsJsonAsync("/api/auth/refresh", new { refreshToken });

        if (!refreshResult.IsSuccessStatusCode)
        {
            await _storage.RemoveItemAsync("authToken");
            await _storage.RemoveItemAsync("refreshToken");
            _nav.NavigateTo("/login");
            return response;
        }

        var data = await refreshResult.Content.ReadFromJsonAsync<LoginResponseDto>();

        await _storage.SetItemAsync("authToken", data!.accessToken);
        await _storage.SetItemAsync("refreshToken", data!.refreshToken);

        var cloned = await CloneRequest(request);
        cloned.Headers.Authorization = new AuthenticationHeaderValue("Bearer", data!.accessToken);

        return await base.SendAsync(cloned, ct);
    }

    private async Task<HttpRequestMessage> CloneRequest(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        if (request.Content != null)
        {
            var body = await request.Content.ReadAsStringAsync();
            clone.Content = new StringContent(body, System.Text.Encoding.UTF8, request.Content.Headers.ContentType!.MediaType!);
        }

        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        return clone;
    }
}
