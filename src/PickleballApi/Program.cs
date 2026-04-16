using Microsoft.EntityFrameworkCore;
using Pickleball.Shared.Data;
using Pickleball.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("angular-dev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<PickleballDbContext>(options =>
    options.UseSqlite(AppDatabase.GetConnectionString()));

var app = builder.Build();

await AppDatabase.EnsureCreatedAndSeededAsync();

app.UseCors("angular-dev");

app.MapGet("/", () => Results.Redirect("/api/paddles"));

app.MapGet("/api/paddles", async (PickleballDbContext dbContext, CancellationToken cancellationToken) =>
{
    var paddles = await dbContext.Paddles
        .AsNoTracking()
        .OrderBy(paddle => paddle.Title)
        .ToListAsync(cancellationToken);

    return Results.Ok(paddles);
});

app.MapGet("/api/paddles/{id:int}", async (int id, PickleballDbContext dbContext, CancellationToken cancellationToken) =>
{
    var paddle = await dbContext.Paddles
        .AsNoTracking()
        .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    if (paddle is null)
    {
        return Results.NotFound();
    }

    var reviews = await dbContext.Reviews
        .AsNoTracking()
        .Where(review => review.PaddleId == id)
        .OrderByDescending(review => review.Rating)
        .ThenBy(review => review.ReviewerName)
        .ToListAsync(cancellationToken);

    return Results.Ok(new PaddleDetail
    {
        Paddle = paddle,
        Reviews = reviews
    });
});

app.Run();
