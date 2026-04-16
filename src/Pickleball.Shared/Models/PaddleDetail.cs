namespace Pickleball.Shared.Models;

public sealed class PaddleDetail
{
    public required Paddle Paddle { get; init; }

    public IReadOnlyList<PaddleReview> Reviews { get; init; } = [];
}
