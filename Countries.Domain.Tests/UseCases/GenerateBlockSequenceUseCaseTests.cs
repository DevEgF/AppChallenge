using Countries.Domain.UseCases;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GenerateBlockSequenceUseCaseTests
{
    private readonly GenerateBlockSequenceUseCase _sut = new();

    [Fact]
    public async Task ExecuteAsync_WithPositiveCount_ReturnsSequenceStartingAtOne()
    {
        var result = await _sut.ExecuteAsync(8);

        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task ExecuteAsync_WithZeroOrNegativeCount_ReturnsEmpty(int input)
    {
        var result = await _sut.ExecuteAsync(input);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ExecuteAsync_WithCountAboveMax_IsClampedToMax()
    {
        var result = await _sut.ExecuteAsync(GenerateBlockSequenceUseCase.MaxBlocks + 1000);

        Assert.Equal(GenerateBlockSequenceUseCase.MaxBlocks, result.Count);
        Assert.Equal(GenerateBlockSequenceUseCase.MaxBlocks, result[^1]);
    }
}
