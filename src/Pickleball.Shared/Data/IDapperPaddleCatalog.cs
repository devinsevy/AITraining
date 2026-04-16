using Pickleball.Shared.Models;

namespace Pickleball.Shared.Data;

public interface IDapperPaddleCatalog
{
    Task<IReadOnlyList<Paddle>> GetPaddlesAsync(CancellationToken cancellationToken = default);

    Task<PaddleDetail?> GetPaddleDetailAsync(int paddleId, CancellationToken cancellationToken = default);
}
