namespace Pickleball.Shared.Models;

public sealed class Paddle
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public List<PaddleReview> Reviews { get; set; } = [];
}
