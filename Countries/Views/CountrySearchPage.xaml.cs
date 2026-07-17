using Countries.Presentation.ViewModels;

namespace Countries.Views;

public partial class CountrySearchPage : ContentPage
{
    private readonly CountrySearchViewModel _viewModel;

    public CountrySearchPage(CountrySearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}
