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

    [Fact]
    public async Task SettingCountInput_RapidlyTwice_AppliesOnlyTheLatestResultEvenIfEarlierCallCompletesLast()
    {
        var slowThenFastUseCase = new DelayedThenImmediateUseCase();
        var sut = new BlockGeneratorViewModel(slowThenFastUseCase);

        sut.CountInput = "1"; // survives its own debounce window and starts executing, then blocks
        var firstPending = sut.WaitForPendingUpdateAsync();
        await slowThenFastUseCase.FirstCallStarted; // wait until the "1" call is actually inside ExecuteAsync

        sut.CountInput = "3"; // a later, independent keystroke — completes immediately once its debounce elapses
        await sut.WaitForPendingUpdateAsync();

        slowThenFastUseCase.ReleaseFirstCall(); // now let the stale "1" call finish
        await firstPending;

        Assert.Equal([1, 2, 3], sut.Blocks);
    }

    private sealed class DelayedThenImmediateUseCase : Countries.Domain.UseCases.IUseCase<int, IReadOnlyList<int>>
    {
        private readonly TaskCompletionSource _firstCallGate = new();
        private readonly TaskCompletionSource _firstCallStartedSource = new();
        private bool _isFirstCall = true;

        public Task FirstCallStarted => _firstCallStartedSource.Task;

        public async Task<IReadOnlyList<int>> ExecuteAsync(int request, CancellationToken cancellationToken = default)
        {
            if (_isFirstCall)
            {
                _isFirstCall = false;
                _firstCallStartedSource.SetResult();
                await _firstCallGate.Task; // blocks until ReleaseFirstCall() is called
                return [1];
            }

            return Enumerable.Range(1, request).ToList();
        }

        public void ReleaseFirstCall() => _firstCallGate.SetResult();
    }

    [Fact]
    public async Task RapidCountInputChanges_WithinDebounceWindow_OnlyGenerateOnceForTheFinalValue()
    {
        var callCount = 0;
        var countingUseCase = new CountingUseCase(_generateBlockSequenceUseCase, () => callCount++);
        var sut = new BlockGeneratorViewModel(countingUseCase);

        sut.CountInput = "1";
        sut.CountInput = "2";
        sut.CountInput = "3";
        await sut.WaitForPendingUpdateAsync();

        Assert.Equal(1, callCount);
        Assert.Equal([1, 2, 3], sut.Blocks);
    }

    private sealed class CountingUseCase(
        Countries.Domain.UseCases.IUseCase<int, IReadOnlyList<int>> inner,
        Action onExecute) : Countries.Domain.UseCases.IUseCase<int, IReadOnlyList<int>>
    {
        public Task<IReadOnlyList<int>> ExecuteAsync(int request, CancellationToken cancellationToken = default)
        {
            onExecute();
            return inner.ExecuteAsync(request, cancellationToken);
        }
    }
}
