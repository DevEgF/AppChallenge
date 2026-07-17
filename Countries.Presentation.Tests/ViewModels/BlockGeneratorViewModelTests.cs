using Countries.Domain.UseCases;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class BlockGeneratorViewModelTests
{
    private readonly GenerateBlockSequenceUseCase _generateBlockSequenceUseCase = new();
    private readonly BlockGeneratorViewModel _sut;

    public BlockGeneratorViewModelTests()
    {
        _sut = new BlockGeneratorViewModel(_generateBlockSequenceUseCase);
    }

    [Fact]
    public async Task SettingCountInput_ToAValidNumber_PopulatesBlocks()
    {
        _sut.CountInput = "5";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Equal([1, 2, 3, 4, 5], _sut.Blocks);
    }

    [Fact]
    public async Task SettingCountInput_ToNonNumericText_ClearsBlocks()
    {
        _sut.CountInput = "5";
        await _sut.WaitForPendingUpdateAsync();

        _sut.CountInput = "abc";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Empty(_sut.Blocks);
    }

    [Fact]
    public async Task SettingCountInput_ToEmptyString_ClearsBlocks()
    {
        _sut.CountInput = "";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Empty(_sut.Blocks);
    }
}
