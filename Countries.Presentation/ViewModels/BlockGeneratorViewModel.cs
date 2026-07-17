using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Countries.Domain.UseCases;

namespace Countries.Presentation.ViewModels;

public sealed partial class BlockGeneratorViewModel(IUseCase<int, IReadOnlyList<int>> generateBlockSequenceUseCase)
    : ObservableObject
{
    private Task _pendingUpdate = Task.CompletedTask;

    [ObservableProperty]
    private string countInput = string.Empty;

    public ObservableCollection<int> Blocks { get; } = [];

    partial void OnCountInputChanged(string value)
    {
        _pendingUpdate = UpdateBlocksAsync(value);
    }

    private async Task UpdateBlocksAsync(string value)
    {
        var count = int.TryParse(value, out var parsed) ? parsed : 0;
        var blocks = await generateBlockSequenceUseCase.ExecuteAsync(count);

        Blocks.Clear();
        foreach (var block in blocks)
            Blocks.Add(block);
    }

    /// Test hook: awaits the in-flight update triggered by the last CountInput change.
    public Task WaitForPendingUpdateAsync() => _pendingUpdate;
}
