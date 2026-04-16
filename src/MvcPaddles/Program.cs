using Pickleball.Shared.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IDapperPaddleCatalog, DapperPaddleCatalog>();

var app = builder.Build();

await AppDatabase.EnsureCreatedAndSeededAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Paddles}/{action=Index}/{id?}");

app.Run();
