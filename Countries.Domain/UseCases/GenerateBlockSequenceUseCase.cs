namespace Countries.Domain.UseCases;

public sealed class GenerateBlockSequenceUseCase : IUseCase<int, IReadOnlyList<int>>
{
    public const int MaxBlocks = 500;

    public Task<IReadOnlyList<int>> ExecuteAsync(int request, CancellationToken cancellationToken = default)
    {
        if (request <= 0)
            return Task.FromResult<IReadOnlyList<int>>([]);

        var count = Math.Min(request, MaxBlocks);
        IReadOnlyList<int> blocks = Enumerable.Range(1, count).ToList();
        return Task.FromResult(blocks);
    }
}
