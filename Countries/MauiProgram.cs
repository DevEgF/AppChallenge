using System.Net.Http.Headers;
using CommunityToolkit.Mvvm.ComponentModel;
using Countries.Data.Repositories;
using Countries.Data.RestCountries;
using Countries.Data.Storage;
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using Countries.Platform2;
using Countries.Presentation.Navigation;
using Countries.Presentation.Services;
using Countries.Presentation.ViewModels;
using Countries.Views;
using Microsoft.Extensions.Logging;

namespace Countries;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        RegisterServices(builder.Services);
        RegisterUseCases(builder.Services);
        RegisterViewModelsAndPages(builder.Services);

        return builder.Build();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddHttpClient<IRestCountriesApiClient, RestCountriesApiClient>(client =>
        {
            client.BaseAddress = new Uri(RestCountriesApiOptions.BaseAddress);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", RestCountriesApiOptions.ApiKey);
        });

        services.AddSingleton<IKeyValueStore, MauiPreferencesKeyValueStore>();
        services.AddSingleton<IAppInfoProvider, MauiAppInfoProvider>();
        services.AddSingleton<INavigationService, ShellNavigationService>();

        services.AddSingleton<IAuthRepository>(new SimulatedAuthRepository());
        services.AddSingleton<IUserSessionRepository, UserSessionRepository>();
        services.AddSingleton<ICountryRepository, CountryRepository>();
        services.AddSingleton<ISelectedCountriesRepository, SelectedCountriesRepository>();
    }

    private static void RegisterUseCases(IServiceCollection services)
    {
        services.AddTransient<IUseCase<LoginRequest, AppUser>, LoginUseCase>();
        services.AddTransient<IUseCase<AppUser?>, GetCurrentUserUseCase>();
        services.AddTransient<IUseCase<Domain.Entities.Region, IReadOnlyList<Domain.Entities.Country>>, GetCountriesByRegionUseCase>();
        services.AddTransient<IUseCase<SaveSelectedCountriesRequest, Unit>, SaveSelectedCountriesUseCase>();
        services.AddTransient<IUseCase<int, IReadOnlyList<int>>, GenerateBlockSequenceUseCase>();

        // Two different use cases share the same (Region -> IReadOnlyList<Country>) shape
        // (fetch-from-API vs read-persisted-selection), so they're keyed explicitly below
        // instead of both being registered against IUseCase<Region, IReadOnlyList<Country>>.
        services.AddTransient<GetCountriesByRegionUseCase>();
        services.AddTransient<GetSelectedCountriesUseCase>();
    }

    private static void RegisterViewModelsAndPages(IServiceCollection services)
    {
        services.AddTransient<AppShell>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<BlockGeneratorViewModel>();
        services.AddTransient(sp => new CountrySearchViewModel(
            sp.GetRequiredService<GetSelectedCountriesUseCase>(),
            sp.GetRequiredService<IUseCase<SaveSelectedCountriesRequest, Unit>>(),
            sp.GetRequiredService<INavigationService>()));
        services.AddTransient(sp => new CountryListViewModel(
            sp.GetRequiredService<GetCountriesByRegionUseCase>(),
            sp.GetRequiredService<GetSelectedCountriesUseCase>(),
            sp.GetRequiredService<IUseCase<SaveSelectedCountriesRequest, Unit>>(),
            sp.GetRequiredService<INavigationService>()));

        services.AddTransient<LoginPage>();
        services.AddTransient<HomePage>();
        services.AddTransient<BlockGeneratorPage>();
        services.AddTransient<CountrySearchPage>();
        services.AddTransient<CountryListPage>();
    }
}
