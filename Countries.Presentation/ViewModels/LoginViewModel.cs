using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;

namespace Countries.Presentation.ViewModels;

public sealed partial class LoginViewModel(IUseCase<LoginRequest, AppUser> loginUseCase, INavigationService navigationService)
    : ObservableObject
{
    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task LoginAsync()
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await loginUseCase.ExecuteAsync(new LoginRequest(Username, Password));
            await navigationService.NavigateToAsync("//home");
        }
        catch (DomainValidationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "Não foi possível entrar. Tente novamente.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
