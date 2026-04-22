using Microsoft.EntityFrameworkCore;
using Pickleball.Shared.Models;

namespace Pickleball.Shared.Data;

public sealed class PickleballDbContext(DbContextOptions<PickleballDbContext> options) : DbContext(options)
{
    public DbSet<Paddle> Paddles => Set<Paddle>();

    public DbSet<PaddleReview> Reviews => Set<PaddleReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Paddle>(entity =>
        {
            entity.ToTable("Paddles");
            entity.HasKey(paddle => paddle.Id);
            entity.Property(paddle => paddle.Title).IsRequired().HasMaxLength(120);
            entity.Property(paddle => paddle.Description).IsRequired().HasMaxLength(1200);
            entity.Property(paddle => paddle.ImageUrl).IsRequired().HasMaxLength(500);
            entity.HasMany(paddle => paddle.Reviews)
                .WithOne(review => review.Paddle)
                .HasForeignKey(review => review.PaddleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PaddleReview>(entity =>
        {
            entity.ToTable("Reviews");
            entity.HasKey(review => review.Id);
            entity.Property(review => review.ReviewerName).IsRequired().HasMaxLength(80);
            entity.Property(review => review.Comment).IsRequired().HasMaxLength(800);
            entity.Property(review => review.IsFavorited).HasDefaultValue(false);
        });
    }
}
