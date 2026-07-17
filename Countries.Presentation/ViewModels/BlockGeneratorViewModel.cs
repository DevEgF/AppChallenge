using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Countries.Domain.UseCases;

namespace Countries.Presentation.ViewModels;

public sealed partial class BlockGeneratorViewModel(IUseCase<int, IReadOnlyList<int>> generateBlockSequenceUseCase)
    : ObservableObject
{
    private static readonly TimeSpan DebounceDelay = TimeSpan.FromMilliseconds(300);

    private Task _pendingUpdate = Task.CompletedTask;
    private int _updateGeneration;

    [ObservableProperty]
    private string countInput = string.Empty;

    public ObservableCollection<int> Blocks { get; } = [];

    partial void OnCountInputChanged(string value)
    {
        _pendingUpdate = UpdateBlocksAsync(value, ++_updateGeneration);
    }

    private async Task UpdateBlocksAsync(string value, int generation)
    {
        await Task.Delay(DebounceDelay);

        if (generation != _updateGeneration)
            return; // a newer keystroke arrived during the debounce window; skip this stale call entirely

        var count = int.TryParse(value, out var parsed) ? parsed : 0;
        var blocks = await generateBlockSequenceUseCase.ExecuteAsync(count);

        if (generation != _updateGeneration)
            return; // a newer input change has already superseded this one

        Blocks.Clear();
        foreach (var block in blocks)
            Blocks.Add(block);
    }

    /// Test hook: awaits the in-flight update triggered by the last CountInput change.
    internal Task WaitForPendingUpdateAsync() => _pendingUpdate;
}
