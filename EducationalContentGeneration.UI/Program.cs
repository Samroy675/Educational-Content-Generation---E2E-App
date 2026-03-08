using EducationalContentGeneration.UI.Components;
using EducationalContentGeneration.UI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Mock service — swap for HttpClient-based service when backend is ready
builder.Services.AddScoped<MockContentService>();

// Uncomment when backend is ready:
// builder.Services.AddHttpClient("EduGenApi", client =>
//     client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7001"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Disabled HTTPS redirection to allow HTTP development/testing
// If you want to re-enable HTTPS later, restore the call to UseHttpsRedirection().
// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
