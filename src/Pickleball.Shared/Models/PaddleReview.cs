namespace Pickleball.Shared.Models;

public sealed class PaddleReview
{
    public int Id { get; set; }

    public int PaddleId { get; set; }

    public string ReviewerName { get; set; } = string.Empty;

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public bool IsFavorited { get; set; }

    public Paddle? Paddle { get; set; }
}
