using Countries.Domain.Entities;
using Countries.Presentation.ViewModels;

namespace Countries.Views;

[QueryProperty(nameof(Region), "region")]
public partial class CountryListPage : ContentPage
{
    private readonly CountryListViewModel _viewModel;

    public CountryListPage(CountryListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public Countries.Domain.Entities.Region Region
    {
        get => _viewModel.Region;
        set => _viewModel.Region = value;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}
