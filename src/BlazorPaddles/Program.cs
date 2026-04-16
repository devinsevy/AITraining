using BlazorPaddles.Components;
using Microsoft.EntityFrameworkCore;
using Pickleball.Shared.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<PickleballDbContext>(options =>
    options.UseSqlite(AppDatabase.GetConnectionString()));

var app = builder.Build();

await AppDatabase.EnsureCreatedAndSeededAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
