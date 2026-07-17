using CommunityToolkit.Mvvm.ComponentModel;
using Countries.Domain.Entities;

namespace Countries.Presentation.Models;

public sealed partial class SelectableCountry(Country country, bool isSelected) : ObservableObject
{
    public Country Country { get; } = country;

    public string Name => Country.Name;

    public string FlagUrl => Country.FlagUrl;

    [ObservableProperty]
    private bool isSelected = isSelected;
}
