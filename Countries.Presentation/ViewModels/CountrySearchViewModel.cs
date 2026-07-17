using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;

namespace Countries.Presentation.ViewModels;

public sealed partial class CountrySearchViewModel(
    IUseCase<Region, IReadOnlyList<Country>> getSelectedCountriesUseCase,
    IUseCase<SaveSelectedCountriesRequest, Unit> saveSelectedCountriesUseCase,
    INavigationService navigationService) : ObservableObject
{
    public ObservableCollection<Country> SouthAmericaSelection { get; } = [];

    public ObservableCollection<Country> NorthAmericaSelection { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            await ReloadRegionAsync(Region.SouthAmerica, SouthAmericaSelection);
            await ReloadRegionAsync(Region.NorthAmerica, NorthAmericaSelection);
        }
        catch (Exception)
        {
            // Swallow: if persisted selections can't be read, the screen just starts with empty lists.
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private Task NavigateToSouthAmericaAsync() => NavigateToRegionAsync(Region.SouthAmerica);

    [RelayCommand(AllowConcurrentExecutions = false)]
    private Task NavigateToNorthAmericaAsync() => NavigateToRegionAsync(Region.NorthAmerica);

    [RelayCommand]
    private Task RemoveFromSouthAmericaAsync(Country country) => RemoveCountryAsync(Region.SouthAmerica, SouthAmericaSelection, country);

    [RelayCommand]
    private Task RemoveFromNorthAmericaAsync(Country country) => RemoveCountryAsync(Region.NorthAmerica, NorthAmericaSelection, country);

    private Task NavigateToRegionAsync(Region region) =>
        navigationService.NavigateToAsync("countrylist", new Dictionary<string, object> { ["region"] = region });

    private async Task RemoveCountryAsync(Region region, ObservableCollection<Country> list, Country country)
    {
        list.Remove(country);
        await saveSelectedCountriesUseCase.ExecuteAsync(new SaveSelectedCountriesRequest(region, list.ToList()));
    }

    private async Task ReloadRegionAsync(Region region, ObservableCollection<Country> target)
    {
        var countries = await getSelectedCountriesUseCase.ExecuteAsync(region);
        target.Clear();
        foreach (var country in countries)
            target.Add(country);
    }
}
