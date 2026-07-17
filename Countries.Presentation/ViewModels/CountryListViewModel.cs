using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Models;
using Countries.Presentation.Navigation;

namespace Countries.Presentation.ViewModels;

public sealed partial class CountryListViewModel(
    IUseCase<Region, IReadOnlyList<Country>> getCountriesByRegionUseCase,
    IUseCase<Region, IReadOnlyList<Country>> getSelectedCountriesUseCase,
    IUseCase<SaveSelectedCountriesRequest, Unit> saveSelectedCountriesUseCase,
    INavigationService navigationService) : ObservableObject
{
    private bool _hasLoadedSuccessfully;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private Region region;

    public ObservableCollection<SelectableCountry> Countries { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var countries = await getCountriesByRegionUseCase.ExecuteAsync(Region);
            var selected = await getSelectedCountriesUseCase.ExecuteAsync(Region);
            var selectedCodes = selected.Select(c => c.Code).ToHashSet();

            Countries.Clear();
            foreach (var country in countries)
                Countries.Add(new SelectableCountry(country, selectedCodes.Contains(country.Code)));

            _hasLoadedSuccessfully = true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Swallow: on network failure, the list just stays empty; the user can retry by leaving and reopening.
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task FinalizeAsync()
    {
        if (!_hasLoadedSuccessfully)
            return;

        IReadOnlyList<Country> selected = Countries.Where(c => c.IsSelected).Select(c => c.Country).ToList();
        await saveSelectedCountriesUseCase.ExecuteAsync(new SaveSelectedCountriesRequest(Region, selected));
        await navigationService.GoBackAsync();
    }
}
