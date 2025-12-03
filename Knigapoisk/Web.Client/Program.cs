using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using Web.Client;
using MudBlazor.Services;
using Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<RefreshTokenHandler>();
builder.Services.AddHttpClient("AuthorizedClient", client =>
    {
        client.BaseAddress = new Uri("http://localhost:5140/");
    })
    .AddHttpMessageHandler<RefreshTokenHandler>();

builder.Services.AddScoped(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return factory.CreateClient("AuthorizedClient");
});

builder.Services.AddScoped<AuthApiService>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    var storage = sp.GetRequiredService<ILocalStorageService>();
    return new AuthApiService(http, storage);
});

builder.Services.AddScoped<UserApiService>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    return new UserApiService(http);
});

builder.Services.AddScoped<BookApiService>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    return new BookApiService(http);
});

builder.Services.AddMudServices(options =>
{
    options.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopCenter;
});

var host = builder.Build();

var auth = host.Services.GetRequiredService<AuthApiService>();
await auth.InitializeAsync();

await host.RunAsync();