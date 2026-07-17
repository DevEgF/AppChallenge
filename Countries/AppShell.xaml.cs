using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Views;

namespace Countries;

public partial class AppShell : Shell
{
    private readonly IUseCase<AppUser?> _getCurrentUserUseCase;

    public AppShell(IUseCase<AppUser?> getCurrentUserUseCase)
    {
        InitializeComponent();
        _getCurrentUserUseCase = getCurrentUserUseCase;

        Routing.RegisterRoute("home", typeof(HomePage));
        Routing.RegisterRoute("blockgenerator", typeof(BlockGeneratorPage));
        Routing.RegisterRoute("countrysearch", typeof(CountrySearchPage));
        Routing.RegisterRoute("countrylist", typeof(CountryListPage));

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnLoaded;

        try
        {
            var currentUser = await _getCurrentUserUseCase.ExecuteAsync();
            if (currentUser is not null)
                await GoToAsync("//home");
        }
        catch (Exception)
        {
            // Swallow: if the session check or redirect fails, the user just stays on Login and can sign in manually.
        }
    }
}
