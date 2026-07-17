using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.Services;

namespace Countries.Presentation.ViewModels;

public sealed partial class HomeViewModel : ObservableObject
{
    private readonly IUseCase<AppUser?> _getCurrentUserUseCase;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string? username;

    public string AppVersion { get; }

    public HomeViewModel(IUseCase<AppUser?> getCurrentUserUseCase, INavigationService navigationService, IAppInfoProvider appInfoProvider)
    {
        _getCurrentUserUseCase = getCurrentUserUseCase;
        _navigationService = navigationService;
        AppVersion = appInfoProvider.VersionString;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var user = await _getCurrentUserUseCase.ExecuteAsync();
            Username = user?.Username;
        }
        catch (Exception)
        {
            // Swallow: if the session can't be read, the user just appears logged out on this screen.
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private Task NavigateToBlocksAsync() => _navigationService.NavigateToAsync("blockgenerator");

    [RelayCommand(AllowConcurrentExecutions = false)]
    private Task NavigateToCountrySearchAsync() => _navigationService.NavigateToAsync("countrysearch");
}
