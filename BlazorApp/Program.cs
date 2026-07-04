using BlazorApp.Components;
using BlazorApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Same reasoning as MvcApp: this frontend never talks to the database
// directly, only to the shared WebApi.
builder.Services.AddHttpClient("BackendApi", client =>
{
    var baseUrl = builder.Configuration["BackendApi:BaseUrl"] ?? "http://localhost:5209/";
    client.BaseAddress = new Uri(baseUrl);
});

// Scoped = one instance per circuit (per open browser tab), matching the
// per-connection lifetime Blazor Server already gives us — see
// BlazorAuthState.cs for why this replaces MvcApp's Session-based token.
builder.Services.AddScoped<BlazorAuthState>();
builder.Services.AddScoped<IApiService, ApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
