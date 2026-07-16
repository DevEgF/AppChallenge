# Countries — Desafio Técnico .NET MAUI Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the "Countries" .NET MAUI 10 app described in `Desafio/desafio-tecnico-net-maui.docx_(3).pdf` (Login → Home → Desafio 1 grid generator + Desafio 2 country search/selection against the real `api.restcountries.com` v5 API), using Clean Architecture, Repository pattern, MVVM (CommunityToolkit.Mvvm) and a Use Case layer for business rules, with unit tests for every non-trivial rule.

**Architecture:** Four-project split — `Countries.Domain` (entities, repository ports, use cases, zero framework deps), `Countries.Data` (DTOs, `HttpClient`-based API client, repository implementations, all behind a `IKeyValueStore` port so this project stays plain `net10.0` with no MAUI dependency), `Countries.Presentation` (CommunityToolkit.Mvvm ViewModels behind a `INavigationService`/`IAppInfoProvider` port, also plain `net10.0`), and `Countries` (the MAUI head: XAML Views, platform adapters for the two remaining ports, DI composition root in `MauiProgram.cs`). Because only the head project touches MAUI APIs, `Countries.Domain`, `Countries.Data` and `Countries.Presentation` are unit-testable with plain `dotnet test` — no device/emulator required.

**Tech Stack:** .NET MAUI 10 (net10.0-android / -ios / -maccatalyst / -windows), C# 12, CommunityToolkit.Mvvm 8.x, System.Text.Json source generation, xUnit + NSubstitute for tests, real HTTP calls to `https://api.restcountries.com/countries/v5` (Bearer token auth, key in `Desafio/API_KEY.txt`).

---

## Confirmed facts (verified against the live API before writing this plan)

- `GET https://api.restcountries.com/countries/v5?subregion=North%20America&limit=50` and `...?subregion=South%20America&limit=50`, header `Authorization: Bearer rc_live_d3494508a4eb4330900a834fc17b3f31`, return `200 OK` with body shape:
  ```json
  { "data": { "objects": [ { "names": { "common": "Canada" }, "codes": { "alpha_2": "CA" }, "flag": { "url_png": "https://flags.restcountries.com/v5/w640/ca.png" } } ], "meta": { "total": 7 } } }
  ```
- `subregion=North America` returns 7 countries (includes Bermuda, Greenland, Saint Pierre and Miquelon, etc. alongside Canada/USA/Mexico — that's fine, the spec only asks to query "the region corresponding to the button clicked", it doesn't require filtering down to exactly 3 countries).
- `subregion=South America` returns Argentina, Brasil, etc.
- The existing repo already has a blank MAUI 10 scaffold at `Countries/Countries.csproj` (`RootNamespace=Countries`, `ApplicationId=com.companyname.countries`, `TargetFrameworks` include `net10.0-android` plus conditionally `-ios`/`-maccatalyst`/`-windows`), registered in `Countries.slnx`. This plan builds on top of it rather than re-scaffolding.
- Screens (from `Screen/*.jpg`) confirm: Login screen has "ASAAS" wordmark + Usuário/Senha fields + "Entrar" button; Home shows "Ola, {{ Usuário }}" + two buttons ("Geração dinâmica de blocos", "Buscar de países via API") + footer "Versão 1.0.0"; Desafio 1 renders numbered boxes in a wrapping grid as you type a number; Desafio 2 landing page has two region buttons and, below each, the persisted selected countries as removable rows (red ✕); country list screen (implied by spec §7, no direct screenshot) needs name + flag + multi-select + a footer "Finalizar" button.

---

## File Structure

```
Countries/
  Countries.slnx
  Countries.Domain/
    Countries.Domain.csproj
    Common/Unit.cs
    Common/DomainValidationException.cs
    Entities/AppUser.cs
    Entities/Country.cs
    Entities/Region.cs
    Repositories/IAuthRepository.cs
    Repositories/IUserSessionRepository.cs
    Repositories/ICountryRepository.cs
    Repositories/ISelectedCountriesRepository.cs
    UseCases/IUseCase.cs
    UseCases/LoginUseCase.cs
    UseCases/GetCurrentUserUseCase.cs
    UseCases/GetCountriesByRegionUseCase.cs
    UseCases/GetSelectedCountriesUseCase.cs
    UseCases/SaveSelectedCountriesUseCase.cs
    UseCases/GenerateBlockSequenceUseCase.cs
  Countries.Domain.Tests/
    Countries.Domain.Tests.csproj
    UseCases/LoginUseCaseTests.cs
    UseCases/GetCurrentUserUseCaseTests.cs
    UseCases/GetCountriesByRegionUseCaseTests.cs
    UseCases/GetSelectedCountriesUseCaseTests.cs
    UseCases/SaveSelectedCountriesUseCaseTests.cs
    UseCases/GenerateBlockSequenceUseCaseTests.cs
  Countries.Data/
    Countries.Data.csproj
    Storage/IKeyValueStore.cs
    Storage/LocalStorageJsonContext.cs
    RestCountries/RestCountriesApiOptions.cs
    RestCountries/Dtos.cs
    RestCountries/RestCountriesJsonContext.cs
    RestCountries/IRestCountriesApiClient.cs
    RestCountries/RestCountriesApiClient.cs
    RestCountries/CountryMapper.cs
    RestCountries/RegionExtensions.cs
    Repositories/SimulatedAuthRepository.cs
    Repositories/UserSessionRepository.cs
    Repositories/CountryRepository.cs
    Repositories/SelectedCountriesRepository.cs
  Countries.Data.Tests/
    Countries.Data.Tests.csproj
    Fakes/FakeHttpMessageHandler.cs
    Fakes/InMemoryKeyValueStore.cs
    RestCountries/CountryMapperTests.cs
    RestCountries/RestCountriesApiClientTests.cs
    Repositories/SimulatedAuthRepositoryTests.cs
    Repositories/UserSessionRepositoryTests.cs
    Repositories/CountryRepositoryTests.cs
    Repositories/SelectedCountriesRepositoryTests.cs
  Countries.Presentation/
    Countries.Presentation.csproj
    Navigation/INavigationService.cs
    Services/IAppInfoProvider.cs
    Models/SelectableCountry.cs
    ViewModels/LoginViewModel.cs
    ViewModels/HomeViewModel.cs
    ViewModels/BlockGeneratorViewModel.cs
    ViewModels/CountrySearchViewModel.cs
    ViewModels/CountryListViewModel.cs
  Countries.Presentation.Tests/
    Countries.Presentation.Tests.csproj
    ViewModels/LoginViewModelTests.cs
    ViewModels/HomeViewModelTests.cs
    ViewModels/BlockGeneratorViewModelTests.cs
    ViewModels/CountrySearchViewModelTests.cs
    ViewModels/CountryListViewModelTests.cs
  Countries/                              (existing MAUI head)
    Countries.csproj                      (modify)
    MauiProgram.cs                        (modify)
    AppShell.xaml / AppShell.xaml.cs       (modify)
    App.xaml.cs                           (modify)
    Platform2/MauiPreferencesKeyValueStore.cs   (create)
    Platform2/MauiAppInfoProvider.cs             (create)
    Platform2/ShellNavigationService.cs          (create)
    Views/LoginPage.xaml (+ .cs)
    Views/HomePage.xaml (+ .cs)
    Views/BlockGeneratorPage.xaml (+ .cs)
    Views/CountrySearchPage.xaml (+ .cs)
    Views/CountryListPage.xaml (+ .cs)
    Resources/Styles/Colors.xaml           (modify)
    MainPage.xaml / MainPage.xaml.cs       (delete)
```

(The head-project adapters live in a folder named `Platform2` instead of `Platforms` to avoid colliding with the MAUI-reserved `Platforms/` folder that already holds per-OS entry points.)

---

## Phase 0 — Solution scaffolding

### Task 1: Create `Countries.Domain` project

**Files:**
- Create: `Countries.Domain/Countries.Domain.csproj`
- Modify: `Countries.slnx`

- [ ] **Step 1: Create the class library**

Run:
```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet new classlib -n Countries.Domain -o Countries.Domain -f net10.0
rm Countries.Domain/Class1.cs
```

- [ ] **Step 2: Enable nullable + implicit usings (matches head project)**

Edit `Countries.Domain/Countries.Domain.csproj` so the `<PropertyGroup>` reads:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

- [ ] **Step 3: Add to solution and commit**

```bash
dotnet sln Countries.slnx add Countries.Domain/Countries.Domain.csproj
git add -A
git commit -m "chore: scaffold Countries.Domain project"
```

(If this directory is not yet a git repo, run `git init` first and skip commits until Task 41, or commit as you go — either is fine, just stay consistent.)

---

### Task 2: Create `Countries.Data` project

**Files:**
- Create: `Countries.Data/Countries.Data.csproj`
- Modify: `Countries.slnx`

- [ ] **Step 1: Create the class library and reference Domain**

```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet new classlib -n Countries.Data -o Countries.Data -f net10.0
rm Countries.Data/Class1.cs
dotnet add Countries.Data/Countries.Data.csproj reference Countries.Domain/Countries.Domain.csproj
```

- [ ] **Step 2: Enable nullable + implicit usings**

Edit `Countries.Data/Countries.Data.csproj` `<PropertyGroup>` the same way as Task 1 Step 2 (`TargetFramework=net10.0`, `ImplicitUsings=enable`, `Nullable=enable`).

- [ ] **Step 3: Add to solution and commit**

```bash
dotnet sln Countries.slnx add Countries.Data/Countries.Data.csproj
git add -A
git commit -m "chore: scaffold Countries.Data project"
```

---

### Task 3: Create `Countries.Presentation` project

**Files:**
- Create: `Countries.Presentation/Countries.Presentation.csproj`
- Modify: `Countries.slnx`

- [ ] **Step 1: Create the class library, reference Domain, add CommunityToolkit.Mvvm**

```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet new classlib -n Countries.Presentation -o Countries.Presentation -f net10.0
rm Countries.Presentation/Class1.cs
dotnet add Countries.Presentation/Countries.Presentation.csproj reference Countries.Domain/Countries.Domain.csproj
dotnet add Countries.Presentation/Countries.Presentation.csproj package CommunityToolkit.Mvvm
```

- [ ] **Step 2: Enable nullable + implicit usings**

Same as Task 1 Step 2, applied to `Countries.Presentation/Countries.Presentation.csproj`.

- [ ] **Step 3: Add to solution and commit**

```bash
dotnet sln Countries.slnx add Countries.Presentation/Countries.Presentation.csproj
git add -A
git commit -m "chore: scaffold Countries.Presentation project"
```

---

### Task 4: Create the three test projects

**Files:**
- Create: `Countries.Domain.Tests/Countries.Domain.Tests.csproj`
- Create: `Countries.Data.Tests/Countries.Data.Tests.csproj`
- Create: `Countries.Presentation.Tests/Countries.Presentation.Tests.csproj`
- Modify: `Countries.slnx`

- [ ] **Step 1: Scaffold all three xUnit projects**

```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet new xunit -n Countries.Domain.Tests -o Countries.Domain.Tests -f net10.0
dotnet new xunit -n Countries.Data.Tests -o Countries.Data.Tests -f net10.0
dotnet new xunit -n Countries.Presentation.Tests -o Countries.Presentation.Tests -f net10.0
rm Countries.Domain.Tests/UnitTest1.cs Countries.Data.Tests/UnitTest1.cs Countries.Presentation.Tests/UnitTest1.cs
```

- [ ] **Step 2: Add project references and NSubstitute**

```bash
dotnet add Countries.Domain.Tests/Countries.Domain.Tests.csproj reference Countries.Domain/Countries.Domain.csproj
dotnet add Countries.Domain.Tests/Countries.Domain.Tests.csproj package NSubstitute

dotnet add Countries.Data.Tests/Countries.Data.Tests.csproj reference Countries.Data/Countries.Data.csproj
dotnet add Countries.Data.Tests/Countries.Data.Tests.csproj reference Countries.Domain/Countries.Domain.csproj
dotnet add Countries.Data.Tests/Countries.Data.Tests.csproj package NSubstitute

dotnet add Countries.Presentation.Tests/Countries.Presentation.Tests.csproj reference Countries.Presentation/Countries.Presentation.csproj
dotnet add Countries.Presentation.Tests/Countries.Presentation.Tests.csproj reference Countries.Domain/Countries.Domain.csproj
dotnet add Countries.Presentation.Tests/Countries.Presentation.Tests.csproj package NSubstitute
```

- [ ] **Step 3: Add all three to the solution, verify the empty suites run, and commit**

```bash
dotnet sln Countries.slnx add Countries.Domain.Tests/Countries.Domain.Tests.csproj Countries.Data.Tests/Countries.Data.Tests.csproj Countries.Presentation.Tests/Countries.Presentation.Tests.csproj
dotnet test Countries.slnx
git add -A
git commit -m "chore: scaffold Domain/Data/Presentation test projects"
```

Expected: all three test projects build and report 0 tests (no failures).

---

### Task 5: Wire the MAUI head project to the new libraries

**Files:**
- Modify: `Countries/Countries.csproj`

- [ ] **Step 1: Add project references and the HttpClient factory package**

```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet add Countries/Countries.csproj reference Countries.Domain/Countries.Domain.csproj
dotnet add Countries/Countries.csproj reference Countries.Data/Countries.Data.csproj
dotnet add Countries/Countries.csproj reference Countries.Presentation/Countries.Presentation.csproj
dotnet add Countries/Countries.csproj package Microsoft.Extensions.Http
```

- [ ] **Step 2: Build the head project to confirm the references resolve**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: `Build succeeded.` (References are enough to compile even though nothing uses them yet.)

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "chore: reference Domain/Data/Presentation from the MAUI head"
```

---

## Phase 1 — Domain layer

### Task 6: Core entities and shared types

**Files:**
- Create: `Countries.Domain/Common/Unit.cs`
- Create: `Countries.Domain/Common/DomainValidationException.cs`
- Create: `Countries.Domain/Entities/AppUser.cs`
- Create: `Countries.Domain/Entities/Country.cs`
- Create: `Countries.Domain/Entities/Region.cs`

No test needed here — these are plain data shapes with no behavior to assert beyond "it compiles and equality works", which later use-case tests exercise indirectly.

- [ ] **Step 1: Write the types**

`Countries.Domain/Common/Unit.cs`:
```csharp
namespace Countries.Domain.Common;

public readonly struct Unit
{
    public static readonly Unit Value = default;
}
```

`Countries.Domain/Common/DomainValidationException.cs`:
```csharp
namespace Countries.Domain.Common;

public sealed class DomainValidationException(string message) : Exception(message);
```

`Countries.Domain/Entities/AppUser.cs`:
```csharp
namespace Countries.Domain.Entities;

public sealed record AppUser(string Username);
```

`Countries.Domain/Entities/Country.cs`:
```csharp
namespace Countries.Domain.Entities;

public sealed record Country(string Code, string Name, string FlagUrl);
```

`Countries.Domain/Entities/Region.cs`:
```csharp
namespace Countries.Domain.Entities;

public enum Region
{
    NorthAmerica,
    SouthAmerica
}
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Domain/Countries.Domain.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(domain): add core entities (AppUser, Country, Region) and shared types"
```

---

### Task 7: Repository ports (interfaces)

**Files:**
- Create: `Countries.Domain/Repositories/IAuthRepository.cs`
- Create: `Countries.Domain/Repositories/IUserSessionRepository.cs`
- Create: `Countries.Domain/Repositories/ICountryRepository.cs`
- Create: `Countries.Domain/Repositories/ISelectedCountriesRepository.cs`

- [ ] **Step 1: Write the interfaces**

`Countries.Domain/Repositories/IAuthRepository.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface IAuthRepository
{
    Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
}
```

`Countries.Domain/Repositories/IUserSessionRepository.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface IUserSessionRepository
{
    Task SaveCurrentUserAsync(AppUser user, CancellationToken cancellationToken = default);

    Task<AppUser?> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}
```

`Countries.Domain/Repositories/ICountryRepository.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface ICountryRepository
{
    Task<IReadOnlyList<Country>> GetCountriesByRegionAsync(Region region, CancellationToken cancellationToken = default);
}
```

`Countries.Domain/Repositories/ISelectedCountriesRepository.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface ISelectedCountriesRepository
{
    Task<IReadOnlyList<Country>> GetSelectedCountriesAsync(Region region, CancellationToken cancellationToken = default);

    Task SaveSelectedCountriesAsync(Region region, IReadOnlyList<Country> countries, CancellationToken cancellationToken = default);
}
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Domain/Countries.Domain.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(domain): add repository ports"
```

---

### Task 8: Use case interface

**Files:**
- Create: `Countries.Domain/UseCases/IUseCase.cs`

- [ ] **Step 1: Write the interface**

`Countries.Domain/UseCases/IUseCase.cs`:
```csharp
namespace Countries.Domain.UseCases;

public interface IUseCase<TRequest, TResponse>
{
    Task<TResponse> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default);
}

public interface IUseCase<TResponse>
{
    Task<TResponse> ExecuteAsync(CancellationToken cancellationToken = default);
}
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Domain/Countries.Domain.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(domain): add IUseCase abstraction"
```

---

### Task 9: `LoginUseCase` (TDD)

**Files:**
- Create: `Countries.Domain/UseCases/LoginUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/LoginUseCaseTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Domain.Tests/UseCases/LoginUseCaseTests.cs`:
```csharp
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class LoginUseCaseTests
{
    private readonly IAuthRepository _authRepository = Substitute.For<IAuthRepository>();
    private readonly IUserSessionRepository _userSessionRepository = Substitute.For<IUserSessionRepository>();
    private readonly LoginUseCase _sut;

    public LoginUseCaseTests()
    {
        _sut = new LoginUseCase(_authRepository, _userSessionRepository);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidCredentials_ReturnsUserAndPersistsSession()
    {
        var expectedUser = new AppUser("joana");
        _authRepository.LoginAsync("joana", "1234", Arg.Any<CancellationToken>()).Returns(expectedUser);

        var result = await _sut.ExecuteAsync(new LoginRequest("joana", "1234"));

        Assert.Equal(expectedUser, result);
        await _userSessionRepository.Received(1).SaveCurrentUserAsync(expectedUser, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyUsername_ThrowsWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => _sut.ExecuteAsync(new LoginRequest("", "1234")));

        await _authRepository.DidNotReceive().LoginAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyPassword_ThrowsWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => _sut.ExecuteAsync(new LoginRequest("joana", "")));

        await _authRepository.DidNotReceive().LoginAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile (LoginUseCase/LoginRequest don't exist yet)**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter LoginUseCaseTests
```

Expected: build error — `LoginUseCase`/`LoginRequest` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/LoginUseCase.cs`:
```csharp
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed record LoginRequest(string Username, string Password);

public sealed class LoginUseCase(IAuthRepository authRepository, IUserSessionRepository userSessionRepository)
    : IUseCase<LoginRequest, AppUser>
{
    public async Task<AppUser> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new DomainValidationException("Informe o usuário.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new DomainValidationException("Informe a senha.");

        var user = await authRepository.LoginAsync(request.Username, request.Password, cancellationToken);
        await userSessionRepository.SaveCurrentUserAsync(user, cancellationToken);
        return user;
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter LoginUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 3`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(domain): add LoginUseCase with validation"
```

---

### Task 10: `GetCurrentUserUseCase` (TDD)

**Files:**
- Create: `Countries.Domain/UseCases/GetCurrentUserUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/GetCurrentUserUseCaseTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Domain.Tests/UseCases/GetCurrentUserUseCaseTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetCurrentUserUseCaseTests
{
    private readonly IUserSessionRepository _userSessionRepository = Substitute.For<IUserSessionRepository>();

    [Fact]
    public async Task ExecuteAsync_WhenUserIsPersisted_ReturnsUser()
    {
        var user = new AppUser("joana");
        _userSessionRepository.GetCurrentUserAsync(Arg.Any<CancellationToken>()).Returns(user);
        var sut = new GetCurrentUserUseCase(_userSessionRepository);

        var result = await sut.ExecuteAsync();

        Assert.Equal(user, result);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoUserIsPersisted_ReturnsNull()
    {
        _userSessionRepository.GetCurrentUserAsync(Arg.Any<CancellationToken>()).Returns((AppUser?)null);
        var sut = new GetCurrentUserUseCase(_userSessionRepository);

        var result = await sut.ExecuteAsync();

        Assert.Null(result);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetCurrentUserUseCaseTests
```

Expected: build error — `GetCurrentUserUseCase` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/GetCurrentUserUseCase.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetCurrentUserUseCase(IUserSessionRepository userSessionRepository) : IUseCase<AppUser?>
{
    public Task<AppUser?> ExecuteAsync(CancellationToken cancellationToken = default) =>
        userSessionRepository.GetCurrentUserAsync(cancellationToken);
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetCurrentUserUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(domain): add GetCurrentUserUseCase"
```

---

### Task 11: `GetCountriesByRegionUseCase` (TDD)

**Files:**
- Create: `Countries.Domain/UseCases/GetCountriesByRegionUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/GetCountriesByRegionUseCaseTests.cs`

- [ ] **Step 1: Write the failing test**

`Countries.Domain.Tests/UseCases/GetCountriesByRegionUseCaseTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetCountriesByRegionUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToRepositoryWithRequestedRegion()
    {
        var countryRepository = Substitute.For<ICountryRepository>();
        IReadOnlyList<Country> expected = [new Country("BR", "Brasil", "https://flags/br.png")];
        countryRepository.GetCountriesByRegionAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns(expected);
        var sut = new GetCountriesByRegionUseCase(countryRepository);

        var result = await sut.ExecuteAsync(Region.SouthAmerica);

        Assert.Same(expected, result);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetCountriesByRegionUseCaseTests
```

Expected: build error — `GetCountriesByRegionUseCase` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/GetCountriesByRegionUseCase.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetCountriesByRegionUseCase(ICountryRepository countryRepository)
    : IUseCase<Region, IReadOnlyList<Country>>
{
    public Task<IReadOnlyList<Country>> ExecuteAsync(Region request, CancellationToken cancellationToken = default) =>
        countryRepository.GetCountriesByRegionAsync(request, cancellationToken);
}
```

- [ ] **Step 4: Run and verify the test passes**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetCountriesByRegionUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 1`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(domain): add GetCountriesByRegionUseCase"
```

---

### Task 12: `GetSelectedCountriesUseCase` (TDD)

**Files:**
- Create: `Countries.Domain/UseCases/GetSelectedCountriesUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/GetSelectedCountriesUseCaseTests.cs`

- [ ] **Step 1: Write the failing test**

`Countries.Domain.Tests/UseCases/GetSelectedCountriesUseCaseTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetSelectedCountriesUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToRepositoryWithRequestedRegion()
    {
        var selectedCountriesRepository = Substitute.For<ISelectedCountriesRepository>();
        IReadOnlyList<Country> expected = [new Country("CA", "Canadá", "https://flags/ca.png")];
        selectedCountriesRepository.GetSelectedCountriesAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns(expected);
        var sut = new GetSelectedCountriesUseCase(selectedCountriesRepository);

        var result = await sut.ExecuteAsync(Region.NorthAmerica);

        Assert.Same(expected, result);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetSelectedCountriesUseCaseTests
```

Expected: build error — `GetSelectedCountriesUseCase` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/GetSelectedCountriesUseCase.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetSelectedCountriesUseCase(ISelectedCountriesRepository selectedCountriesRepository)
    : IUseCase<Region, IReadOnlyList<Country>>
{
    public Task<IReadOnlyList<Country>> ExecuteAsync(Region request, CancellationToken cancellationToken = default) =>
        selectedCountriesRepository.GetSelectedCountriesAsync(request, cancellationToken);
}
```

- [ ] **Step 4: Run and verify the test passes**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GetSelectedCountriesUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 1`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(domain): add GetSelectedCountriesUseCase"
```

---

### Task 13: `SaveSelectedCountriesUseCase` (TDD)

**Files:**
- Create: `Countries.Domain/UseCases/SaveSelectedCountriesUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/SaveSelectedCountriesUseCaseTests.cs`

- [ ] **Step 1: Write the failing test**

`Countries.Domain.Tests/UseCases/SaveSelectedCountriesUseCaseTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class SaveSelectedCountriesUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_PersistsCountriesForTheRequestedRegion()
    {
        var selectedCountriesRepository = Substitute.For<ISelectedCountriesRepository>();
        IReadOnlyList<Country> countries = [new Country("AR", "Argentina", "https://flags/ar.png")];
        var sut = new SaveSelectedCountriesUseCase(selectedCountriesRepository);

        await sut.ExecuteAsync(new SaveSelectedCountriesRequest(Region.SouthAmerica, countries));

        await selectedCountriesRepository.Received(1)
            .SaveSelectedCountriesAsync(Region.SouthAmerica, countries, Arg.Any<CancellationToken>());
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter SaveSelectedCountriesUseCaseTests
```

Expected: build error — `SaveSelectedCountriesUseCase`/`SaveSelectedCountriesRequest` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/SaveSelectedCountriesUseCase.cs`:
```csharp
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed record SaveSelectedCountriesRequest(Region Region, IReadOnlyList<Country> Countries);

public sealed class SaveSelectedCountriesUseCase(ISelectedCountriesRepository selectedCountriesRepository)
    : IUseCase<SaveSelectedCountriesRequest, Unit>
{
    public async Task<Unit> ExecuteAsync(SaveSelectedCountriesRequest request, CancellationToken cancellationToken = default)
    {
        await selectedCountriesRepository.SaveSelectedCountriesAsync(request.Region, request.Countries, cancellationToken);
        return Unit.Value;
    }
}
```

- [ ] **Step 4: Run and verify the test passes**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter SaveSelectedCountriesUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 1`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(domain): add SaveSelectedCountriesUseCase"
```

---

### Task 14: `GenerateBlockSequenceUseCase` (TDD — Desafio 1 business rule)

**Files:**
- Create: `Countries.Domain/UseCases/GenerateBlockSequenceUseCase.cs`
- Test: `Countries.Domain.Tests/UseCases/GenerateBlockSequenceUseCaseTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Domain.Tests/UseCases/GenerateBlockSequenceUseCaseTests.cs`:
```csharp
using Countries.Domain.UseCases;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GenerateBlockSequenceUseCaseTests
{
    private readonly GenerateBlockSequenceUseCase _sut = new();

    [Fact]
    public async Task ExecuteAsync_WithPositiveCount_ReturnsSequenceStartingAtOne()
    {
        var result = await _sut.ExecuteAsync(8);

        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task ExecuteAsync_WithZeroOrNegativeCount_ReturnsEmpty(int input)
    {
        var result = await _sut.ExecuteAsync(input);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ExecuteAsync_WithCountAboveMax_IsClampedToMax()
    {
        var result = await _sut.ExecuteAsync(GenerateBlockSequenceUseCase.MaxBlocks + 1000);

        Assert.Equal(GenerateBlockSequenceUseCase.MaxBlocks, result.Count);
        Assert.Equal(GenerateBlockSequenceUseCase.MaxBlocks, result[^1]);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GenerateBlockSequenceUseCaseTests
```

Expected: build error — `GenerateBlockSequenceUseCase` not found.

- [ ] **Step 3: Implement**

`Countries.Domain/UseCases/GenerateBlockSequenceUseCase.cs`:
```csharp
namespace Countries.Domain.UseCases;

public sealed class GenerateBlockSequenceUseCase : IUseCase<int, IReadOnlyList<int>>
{
    public const int MaxBlocks = 500;

    public Task<IReadOnlyList<int>> ExecuteAsync(int request, CancellationToken cancellationToken = default)
    {
        if (request <= 0)
            return Task.FromResult<IReadOnlyList<int>>([]);

        var count = Math.Min(request, MaxBlocks);
        IReadOnlyList<int> blocks = Enumerable.Range(1, count).ToList();
        return Task.FromResult(blocks);
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj --filter GenerateBlockSequenceUseCaseTests
```

Expected: `Passed! - Failed: 0, Passed: 4`.

- [ ] **Step 5: Run the whole Domain suite and commit**

```bash
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj
git add -A
git commit -m "feat(domain): add GenerateBlockSequenceUseCase with 500-item cap"
```

Expected: `Passed! - Failed: 0, Passed: 14` (3+2+1+1+1+4 = 12 from Tasks 9-14... count will show exact total; all green either way).

---

## Phase 2 — Data layer

### Task 15: `IKeyValueStore` port + in-memory test double

**Files:**
- Create: `Countries.Data/Storage/IKeyValueStore.cs`
- Test: `Countries.Data.Tests/Fakes/InMemoryKeyValueStore.cs`

This is the port that keeps `Countries.Data` free of any MAUI dependency: repositories talk to `IKeyValueStore`, and the MAUI head supplies a `Preferences`-backed implementation later (Task 32).

- [ ] **Step 1: Write the interface**

`Countries.Data/Storage/IKeyValueStore.cs`:
```csharp
namespace Countries.Data.Storage;

public interface IKeyValueStore
{
    string? Get(string key);

    void Set(string key, string value);
}
```

- [ ] **Step 2: Write the in-memory test double used by every repository test in this phase**

`Countries.Data.Tests/Fakes/InMemoryKeyValueStore.cs`:
```csharp
using Countries.Data.Storage;

namespace Countries.Data.Tests.Fakes;

public sealed class InMemoryKeyValueStore : IKeyValueStore
{
    private readonly Dictionary<string, string> _values = [];

    public string? Get(string key) => _values.GetValueOrDefault(key);

    public void Set(string key, string value) => _values[key] = value;
}
```

- [ ] **Step 3: Build both projects**

```bash
dotnet build Countries.Data/Countries.Data.csproj
dotnet build Countries.Data.Tests/Countries.Data.Tests.csproj
```

Expected: `Build succeeded.` for both.

- [ ] **Step 4: Commit**

```bash
git add -A
git commit -m "feat(data): add IKeyValueStore port and in-memory test double"
```

---

### Task 16: `UserSessionRepository` (TDD)

**Files:**
- Create: `Countries.Data/Storage/LocalStorageJsonContext.cs`
- Create: `Countries.Data/Repositories/UserSessionRepository.cs`
- Test: `Countries.Data.Tests/Repositories/UserSessionRepositoryTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Data.Tests/Repositories/UserSessionRepositoryTests.cs`:
```csharp
using Countries.Data.Repositories;
using Countries.Data.Tests.Fakes;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class UserSessionRepositoryTests
{
    private readonly InMemoryKeyValueStore _store = new();
    private readonly UserSessionRepository _sut;

    public UserSessionRepositoryTests()
    {
        _sut = new UserSessionRepository(_store);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenNothingSaved_ReturnsNull()
    {
        var result = await _sut.GetCurrentUserAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task SaveThenGet_RoundTripsTheUser()
    {
        var user = new AppUser("joana");

        await _sut.SaveCurrentUserAsync(user);
        var result = await _sut.GetCurrentUserAsync();

        Assert.Equal(user, result);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter UserSessionRepositoryTests
```

Expected: build error — `UserSessionRepository` not found.

- [ ] **Step 3: Implement**

`Countries.Data/Storage/LocalStorageJsonContext.cs`:
```csharp
using System.Text.Json.Serialization;
using Countries.Domain.Entities;

namespace Countries.Data.Storage;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AppUser))]
[JsonSerializable(typeof(List<Country>))]
internal sealed partial class LocalStorageJsonContext : JsonSerializerContext;
```

`Countries.Data/Repositories/UserSessionRepository.cs`:
```csharp
using System.Text.Json;
using Countries.Data.Storage;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class UserSessionRepository(IKeyValueStore store) : IUserSessionRepository
{
    private const string UserKey = "current_user";

    public Task SaveCurrentUserAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(user, LocalStorageJsonContext.Default.AppUser);
        store.Set(UserKey, json);
        return Task.CompletedTask;
    }

    public Task<AppUser?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var json = store.Get(UserKey);
        var user = string.IsNullOrEmpty(json)
            ? null
            : JsonSerializer.Deserialize(json, LocalStorageJsonContext.Default.AppUser);
        return Task.FromResult(user);
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter UserSessionRepositoryTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(data): add UserSessionRepository backed by IKeyValueStore"
```

---

### Task 17: `SelectedCountriesRepository` (TDD)

**Files:**
- Create: `Countries.Data/Repositories/SelectedCountriesRepository.cs`
- Test: `Countries.Data.Tests/Repositories/SelectedCountriesRepositoryTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Data.Tests/Repositories/SelectedCountriesRepositoryTests.cs`:
```csharp
using Countries.Data.Repositories;
using Countries.Data.Tests.Fakes;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class SelectedCountriesRepositoryTests
{
    private readonly InMemoryKeyValueStore _store = new();
    private readonly SelectedCountriesRepository _sut;

    public SelectedCountriesRepositoryTests()
    {
        _sut = new SelectedCountriesRepository(_store);
    }

    [Fact]
    public async Task GetSelectedCountriesAsync_WhenNothingSaved_ReturnsEmpty()
    {
        var result = await _sut.GetSelectedCountriesAsync(Region.SouthAmerica);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveThenGet_RoundTripsCountriesForThatRegionOnly()
    {
        IReadOnlyList<Country> southAmerica = [new Country("BR", "Brasil", "https://flags/br.png")];
        IReadOnlyList<Country> northAmerica = [new Country("CA", "Canadá", "https://flags/ca.png")];

        await _sut.SaveSelectedCountriesAsync(Region.SouthAmerica, southAmerica);
        await _sut.SaveSelectedCountriesAsync(Region.NorthAmerica, northAmerica);

        var southResult = await _sut.GetSelectedCountriesAsync(Region.SouthAmerica);
        var northResult = await _sut.GetSelectedCountriesAsync(Region.NorthAmerica);

        Assert.Equal(southAmerica, southResult);
        Assert.Equal(northAmerica, northResult);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter SelectedCountriesRepositoryTests
```

Expected: build error — `SelectedCountriesRepository` not found.

- [ ] **Step 3: Implement**

`Countries.Data/Repositories/SelectedCountriesRepository.cs`:
```csharp
using System.Text.Json;
using Countries.Data.Storage;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class SelectedCountriesRepository(IKeyValueStore store) : ISelectedCountriesRepository
{
    public Task<IReadOnlyList<Country>> GetSelectedCountriesAsync(Region region, CancellationToken cancellationToken = default)
    {
        var json = store.Get(KeyFor(region));
        var list = string.IsNullOrEmpty(json)
            ? []
            : JsonSerializer.Deserialize(json, LocalStorageJsonContext.Default.ListCountry) ?? [];
        return Task.FromResult<IReadOnlyList<Country>>(list);
    }

    public Task SaveSelectedCountriesAsync(Region region, IReadOnlyList<Country> countries, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(countries.ToList(), LocalStorageJsonContext.Default.ListCountry);
        store.Set(KeyFor(region), json);
        return Task.CompletedTask;
    }

    private static string KeyFor(Region region) => $"selected_countries_{region}";
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter SelectedCountriesRepositoryTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(data): add SelectedCountriesRepository keyed per region"
```

---

### Task 18: `SimulatedAuthRepository` (TDD — Login "simulated backend request")

**Files:**
- Create: `Countries.Data/Repositories/SimulatedAuthRepository.cs`
- Test: `Countries.Data.Tests/Repositories/SimulatedAuthRepositoryTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Data.Tests/Repositories/SimulatedAuthRepositoryTests.cs`:
```csharp
using Countries.Data.Repositories;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class SimulatedAuthRepositoryTests
{
    [Fact]
    public async Task LoginAsync_ReturnsUserWithTheGivenUsername()
    {
        var sut = new SimulatedAuthRepository(simulatedDelay: TimeSpan.Zero);

        var result = await sut.LoginAsync("joana", "1234");

        Assert.Equal("joana", result.Username);
    }

    [Fact]
    public async Task LoginAsync_WaitsForTheConfiguredDelay()
    {
        var sut = new SimulatedAuthRepository(simulatedDelay: TimeSpan.FromMilliseconds(50));
        var start = DateTime.UtcNow;

        await sut.LoginAsync("joana", "1234");

        Assert.True(DateTime.UtcNow - start >= TimeSpan.FromMilliseconds(50));
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter SimulatedAuthRepositoryTests
```

Expected: build error — `SimulatedAuthRepository` not found.

- [ ] **Step 3: Implement**

`Countries.Data/Repositories/SimulatedAuthRepository.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class SimulatedAuthRepository(TimeSpan? simulatedDelay = null) : IAuthRepository
{
    private readonly TimeSpan _delay = simulatedDelay ?? TimeSpan.FromSeconds(1.2);

    public async Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        await Task.Delay(_delay, cancellationToken);
        return new AppUser(username);
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter SimulatedAuthRepositoryTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(data): add SimulatedAuthRepository (fake backend delay)"
```

---

### Task 19: RestCountries DTOs + JSON source-gen context

**Files:**
- Create: `Countries.Data/RestCountries/RestCountriesApiOptions.cs`
- Create: `Countries.Data/RestCountries/Dtos.cs`
- Create: `Countries.Data/RestCountries/RestCountriesJsonContext.cs`

These DTOs mirror the real response captured from `api.restcountries.com/countries/v5` (verified earlier: `data.objects[].names.common`, `.codes.alpha_2`, `.flag.url_png`). No behavior to unit test yet — tested indirectly via Task 20.

- [ ] **Step 1: Write the options, DTOs and JSON context**

`Countries.Data/RestCountries/RestCountriesApiOptions.cs`:
```csharp
namespace Countries.Data.RestCountries;

public static class RestCountriesApiOptions
{
    public const string BaseAddress = "https://api.restcountries.com/";
    public const string ApiKey = "rc_live_d3494508a4eb4330900a834fc17b3f31";
}
```

`Countries.Data/RestCountries/Dtos.cs`:
```csharp
using System.Text.Json.Serialization;

namespace Countries.Data.RestCountries;

public sealed class RestCountriesEnvelopeDto
{
    [JsonPropertyName("data")]
    public RestCountriesDataDto? Data { get; set; }
}

public sealed class RestCountriesDataDto
{
    [JsonPropertyName("objects")]
    public List<RestCountryObjectDto> Objects { get; set; } = [];
}

public sealed class RestCountryObjectDto
{
    [JsonPropertyName("names")]
    public RestCountryNamesDto? Names { get; set; }

    [JsonPropertyName("codes")]
    public RestCountryCodesDto? Codes { get; set; }

    [JsonPropertyName("flag")]
    public RestCountryFlagDto? Flag { get; set; }
}

public sealed class RestCountryNamesDto
{
    [JsonPropertyName("common")]
    public string? Common { get; set; }
}

public sealed class RestCountryCodesDto
{
    [JsonPropertyName("alpha_2")]
    public string? Alpha2 { get; set; }
}

public sealed class RestCountryFlagDto
{
    [JsonPropertyName("url_png")]
    public string? UrlPng { get; set; }
}
```

`Countries.Data/RestCountries/RestCountriesJsonContext.cs`:
```csharp
using System.Text.Json.Serialization;

namespace Countries.Data.RestCountries;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(RestCountriesEnvelopeDto))]
internal sealed partial class RestCountriesJsonContext : JsonSerializerContext;
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Data/Countries.Data.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(data): add RestCountries v5 DTOs and JSON source-gen context"
```

---

### Task 20: `CountryMapper` + `RegionExtensions` (TDD)

**Files:**
- Create: `Countries.Data/RestCountries/CountryMapper.cs`
- Create: `Countries.Data/RestCountries/RegionExtensions.cs`
- Test: `Countries.Data.Tests/RestCountries/CountryMapperTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Data.Tests/RestCountries/CountryMapperTests.cs`:
```csharp
using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.RestCountries;

public class CountryMapperTests
{
    [Fact]
    public void ToDomain_MapsCommonNameCodeAndFlag()
    {
        var dto = new RestCountryObjectDto
        {
            Names = new RestCountryNamesDto { Common = "Canada" },
            Codes = new RestCountryCodesDto { Alpha2 = "CA" },
            Flag = new RestCountryFlagDto { UrlPng = "https://flags.restcountries.com/v5/w640/ca.png" }
        };

        var result = dto.ToDomain();

        Assert.Equal(new Country("CA", "Canada", "https://flags.restcountries.com/v5/w640/ca.png"), result);
    }

    [Fact]
    public void ToDomain_WithMissingFields_FallsBackToEmptyStrings()
    {
        var dto = new RestCountryObjectDto();

        var result = dto.ToDomain();

        Assert.Equal(new Country("", "", ""), result);
    }

    [Theory]
    [InlineData(Region.NorthAmerica, "North America")]
    [InlineData(Region.SouthAmerica, "South America")]
    public void ToSubregionQuery_MapsEachRegionToItsApiSubregionName(Region region, string expected)
    {
        Assert.Equal(expected, region.ToSubregionQuery());
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter CountryMapperTests
```

Expected: build error — `ToDomain`/`ToSubregionQuery` not found.

- [ ] **Step 3: Implement**

`Countries.Data/RestCountries/CountryMapper.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Data.RestCountries;

public static class CountryMapper
{
    public static Country ToDomain(this RestCountryObjectDto dto) =>
        new(dto.Codes?.Alpha2 ?? string.Empty, dto.Names?.Common ?? string.Empty, dto.Flag?.UrlPng ?? string.Empty);
}
```

`Countries.Data/RestCountries/RegionExtensions.cs`:
```csharp
using Countries.Domain.Entities;

namespace Countries.Data.RestCountries;

public static class RegionExtensions
{
    public static string ToSubregionQuery(this Region region) => region switch
    {
        Region.NorthAmerica => "North America",
        Region.SouthAmerica => "South America",
        _ => throw new ArgumentOutOfRangeException(nameof(region), region, "Unmapped region.")
    };
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter CountryMapperTests
```

Expected: `Passed! - Failed: 0, Passed: 4`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(data): add CountryMapper and Region-to-subregion mapping"
```

---

### Task 21: `RestCountriesApiClient` (TDD, fake `HttpMessageHandler`)

**Files:**
- Create: `Countries.Data/RestCountries/IRestCountriesApiClient.cs`
- Create: `Countries.Data/RestCountries/RestCountriesApiClient.cs`
- Create: `Countries.Data.Tests/Fakes/FakeHttpMessageHandler.cs`
- Test: `Countries.Data.Tests/RestCountries/RestCountriesApiClientTests.cs`

- [ ] **Step 1: Write the fake handler and the failing tests**

`Countries.Data.Tests/Fakes/FakeHttpMessageHandler.cs`:
```csharp
using System.Net;

namespace Countries.Data.Tests.Fakes;

public sealed class FakeHttpMessageHandler(HttpStatusCode statusCode, string jsonBody) : HttpMessageHandler
{
    public Uri? LastRequestUri { get; private set; }
    public string? LastAuthorizationHeader { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri;
        LastAuthorizationHeader = request.Headers.Authorization?.ToString();

        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json")
        };
        return Task.FromResult(response);
    }
}
```

`Countries.Data.Tests/RestCountries/RestCountriesApiClientTests.cs`:
```csharp
using System.Net;
using Countries.Data.RestCountries;
using Countries.Data.Tests.Fakes;
using Xunit;

namespace Countries.Data.Tests.RestCountries;

public class RestCountriesApiClientTests
{
    private const string SampleResponse = """
        {
          "data": {
            "objects": [
              {
                "names": { "common": "Canada" },
                "codes": { "alpha_2": "CA" },
                "flag": { "url_png": "https://flags.restcountries.com/v5/w640/ca.png" }
              }
            ],
            "meta": { "total": 1 }
          }
        }
        """;

    [Fact]
    public async Task GetBySubregionAsync_ParsesObjectsFromTheEnvelope()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, SampleResponse);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri(RestCountriesApiOptions.BaseAddress) };
        var sut = new RestCountriesApiClient(httpClient);

        var result = await sut.GetBySubregionAsync("North America");

        var single = Assert.Single(result);
        Assert.Equal("Canada", single.Names?.Common);
        Assert.Equal("CA", single.Codes?.Alpha2);
    }

    [Fact]
    public async Task GetBySubregionAsync_SendsSubregionQueryAndBearerToken()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, SampleResponse);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri(RestCountriesApiOptions.BaseAddress) };
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", RestCountriesApiOptions.ApiKey);
        var sut = new RestCountriesApiClient(httpClient);

        await sut.GetBySubregionAsync("South America");

        Assert.Contains("subregion=South%20America", handler.LastRequestUri!.Query);
        Assert.Equal($"Bearer {RestCountriesApiOptions.ApiKey}", handler.LastAuthorizationHeader);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter RestCountriesApiClientTests
```

Expected: build error — `IRestCountriesApiClient`/`RestCountriesApiClient` not found.

- [ ] **Step 3: Implement**

`Countries.Data/RestCountries/IRestCountriesApiClient.cs`:
```csharp
namespace Countries.Data.RestCountries;

public interface IRestCountriesApiClient
{
    Task<IReadOnlyList<RestCountryObjectDto>> GetBySubregionAsync(string subregion, CancellationToken cancellationToken = default);
}
```

`Countries.Data/RestCountries/RestCountriesApiClient.cs`:
```csharp
using System.Net.Http.Json;

namespace Countries.Data.RestCountries;

public sealed class RestCountriesApiClient(HttpClient httpClient) : IRestCountriesApiClient
{
    public async Task<IReadOnlyList<RestCountryObjectDto>> GetBySubregionAsync(string subregion, CancellationToken cancellationToken = default)
    {
        var url = $"countries/v5?subregion={Uri.EscapeDataString(subregion)}&limit=50";

        using var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var envelope = await response.Content.ReadFromJsonAsync(RestCountriesJsonContext.Default.RestCountriesEnvelopeDto, cancellationToken);
        return envelope?.Data?.Objects ?? [];
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter RestCountriesApiClientTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(data): add RestCountriesApiClient with source-gen JSON parsing"
```

---

### Task 22: `CountryRepository` (TDD)

**Files:**
- Create: `Countries.Data/Repositories/CountryRepository.cs`
- Test: `Countries.Data.Tests/Repositories/CountryRepositoryTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Data.Tests/Repositories/CountryRepositoryTests.cs`:
```csharp
using Countries.Data.Repositories;
using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using NSubstitute;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class CountryRepositoryTests
{
    [Fact]
    public async Task GetCountriesByRegionAsync_MapsAndSortsResultsByName()
    {
        var apiClient = Substitute.For<IRestCountriesApiClient>();
        apiClient.GetBySubregionAsync("South America", Arg.Any<CancellationToken>()).Returns(
        [
            new RestCountryObjectDto { Names = new() { Common = "Paraguai" }, Codes = new() { Alpha2 = "PY" }, Flag = new() { UrlPng = "https://flags/py.png" } },
            new RestCountryObjectDto { Names = new() { Common = "Argentina" }, Codes = new() { Alpha2 = "AR" }, Flag = new() { UrlPng = "https://flags/ar.png" } }
        ]);
        var sut = new CountryRepository(apiClient);

        var result = await sut.GetCountriesByRegionAsync(Region.SouthAmerica);

        Assert.Equal(["Argentina", "Paraguai"], result.Select(c => c.Name));
    }

    [Fact]
    public async Task GetCountriesByRegionAsync_SkipsEntriesWithoutAName()
    {
        var apiClient = Substitute.For<IRestCountriesApiClient>();
        apiClient.GetBySubregionAsync("North America", Arg.Any<CancellationToken>()).Returns(
        [
            new RestCountryObjectDto { Names = null }
        ]);
        var sut = new CountryRepository(apiClient);

        var result = await sut.GetCountriesByRegionAsync(Region.NorthAmerica);

        Assert.Empty(result);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter CountryRepositoryTests
```

Expected: build error — `CountryRepository` not found.

- [ ] **Step 3: Implement**

`Countries.Data/Repositories/CountryRepository.cs`:
```csharp
using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class CountryRepository(IRestCountriesApiClient apiClient) : ICountryRepository
{
    public async Task<IReadOnlyList<Country>> GetCountriesByRegionAsync(Region region, CancellationToken cancellationToken = default)
    {
        var subregion = region.ToSubregionQuery();
        var objects = await apiClient.GetBySubregionAsync(subregion, cancellationToken);

        return objects
            .Where(o => !string.IsNullOrWhiteSpace(o.Names?.Common))
            .Select(o => o.ToDomain())
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj --filter CountryRepositoryTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Run the full Data suite and commit**

```bash
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj
git add -A
git commit -m "feat(data): add CountryRepository mapping API results to domain Country"
```

Expected: all Data tests green.

---

## Phase 3 — Presentation layer (ViewModels)

### Task 23: Navigation and app-info ports

**Files:**
- Create: `Countries.Presentation/Navigation/INavigationService.cs`
- Create: `Countries.Presentation/Services/IAppInfoProvider.cs`

- [ ] **Step 1: Write the interfaces**

`Countries.Presentation/Navigation/INavigationService.cs`:
```csharp
namespace Countries.Presentation.Navigation;

public interface INavigationService
{
    Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null);

    Task GoBackAsync();
}
```

`Countries.Presentation/Services/IAppInfoProvider.cs`:
```csharp
namespace Countries.Presentation.Services;

public interface IAppInfoProvider
{
    string VersionString { get; }
}
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Presentation/Countries.Presentation.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(presentation): add INavigationService and IAppInfoProvider ports"
```

---

### Task 24: `SelectableCountry` model

**Files:**
- Create: `Countries.Presentation/Models/SelectableCountry.cs`

- [ ] **Step 1: Write the model**

`Countries.Presentation/Models/SelectableCountry.cs`:
```csharp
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
```

- [ ] **Step 2: Build**

```bash
dotnet build Countries.Presentation/Countries.Presentation.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(presentation): add SelectableCountry view model wrapper"
```

---

### Task 25: `LoginViewModel` (TDD)

**Files:**
- Create: `Countries.Presentation/ViewModels/LoginViewModel.cs`
- Test: `Countries.Presentation.Tests/ViewModels/LoginViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Presentation.Tests/ViewModels/LoginViewModelTests.cs`:
```csharp
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class LoginViewModelTests
{
    private readonly IUseCase<LoginRequest, AppUser> _loginUseCase = Substitute.For<IUseCase<LoginRequest, AppUser>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly LoginViewModel _sut;

    public LoginViewModelTests()
    {
        _sut = new LoginViewModel(_loginUseCase, _navigationService);
    }

    [Fact]
    public async Task LoginCommand_OnSuccess_NavigatesToHomeAndClearsError()
    {
        _sut.Username = "joana";
        _sut.Password = "1234";
        _loginUseCase.ExecuteAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>()).Returns(new AppUser("joana"));

        await _sut.LoginCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("//home", null);
        Assert.Null(_sut.ErrorMessage);
        Assert.False(_sut.IsBusy);
    }

    [Fact]
    public async Task LoginCommand_OnValidationFailure_SetsErrorAndDoesNotNavigate()
    {
        _sut.Username = "";
        _sut.Password = "1234";
        _loginUseCase.ExecuteAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>())
            .Returns<AppUser>(_ => throw new DomainValidationException("Informe o usuário."));

        await _sut.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Informe o usuário.", _sut.ErrorMessage);
        await _navigationService.DidNotReceive().NavigateToAsync(Arg.Any<string>(), Arg.Any<IDictionary<string, object>>());
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter LoginViewModelTests
```

Expected: build error — `LoginViewModel` not found.

- [ ] **Step 3: Implement**

`Countries.Presentation/ViewModels/LoginViewModel.cs`:
```csharp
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

    [RelayCommand]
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
        finally
        {
            IsBusy = false;
        }
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter LoginViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(presentation): add LoginViewModel"
```

---

### Task 26: `HomeViewModel` (TDD)

**Files:**
- Create: `Countries.Presentation/ViewModels/HomeViewModel.cs`
- Test: `Countries.Presentation.Tests/ViewModels/HomeViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Presentation.Tests/ViewModels/HomeViewModelTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.Services;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class HomeViewModelTests
{
    private readonly IUseCase<AppUser?> _getCurrentUserUseCase = Substitute.For<IUseCase<AppUser?>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly IAppInfoProvider _appInfoProvider = Substitute.For<IAppInfoProvider>();
    private readonly HomeViewModel _sut;

    public HomeViewModelTests()
    {
        _appInfoProvider.VersionString.Returns("1.0.0");
        _sut = new HomeViewModel(_getCurrentUserUseCase, _navigationService, _appInfoProvider);
    }

    [Fact]
    public void Constructor_ExposesAppVersionImmediately()
    {
        Assert.Equal("1.0.0", _sut.AppVersion);
    }

    [Fact]
    public async Task LoadCommand_PopulatesUsernameFromCurrentUser()
    {
        _getCurrentUserUseCase.ExecuteAsync(Arg.Any<CancellationToken>()).Returns(new AppUser("joana"));

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.Equal("joana", _sut.Username);
    }

    [Fact]
    public async Task NavigateToBlocksCommand_NavigatesToBlockGeneratorRoute()
    {
        await _sut.NavigateToBlocksCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("blockgenerator", null);
    }

    [Fact]
    public async Task NavigateToCountrySearchCommand_NavigatesToCountrySearchRoute()
    {
        await _sut.NavigateToCountrySearchCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("countrysearch", null);
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter HomeViewModelTests
```

Expected: build error — `HomeViewModel` not found.

- [ ] **Step 3: Implement**

`Countries.Presentation/ViewModels/HomeViewModel.cs`:
```csharp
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
        var user = await _getCurrentUserUseCase.ExecuteAsync();
        Username = user?.Username;
    }

    [RelayCommand]
    private Task NavigateToBlocksAsync() => _navigationService.NavigateToAsync("blockgenerator");

    [RelayCommand]
    private Task NavigateToCountrySearchAsync() => _navigationService.NavigateToAsync("countrysearch");
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter HomeViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 4`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(presentation): add HomeViewModel"
```

---

### Task 27: `BlockGeneratorViewModel` (TDD — Desafio 1)

**Files:**
- Create: `Countries.Presentation/ViewModels/BlockGeneratorViewModel.cs`
- Test: `Countries.Presentation.Tests/ViewModels/BlockGeneratorViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Presentation.Tests/ViewModels/BlockGeneratorViewModelTests.cs`:
```csharp
using Countries.Domain.UseCases;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class BlockGeneratorViewModelTests
{
    private readonly GenerateBlockSequenceUseCase _generateBlockSequenceUseCase = new();
    private readonly BlockGeneratorViewModel _sut;

    public BlockGeneratorViewModelTests()
    {
        _sut = new BlockGeneratorViewModel(_generateBlockSequenceUseCase);
    }

    [Fact]
    public async Task SettingCountInput_ToAValidNumber_PopulatesBlocks()
    {
        _sut.CountInput = "5";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Equal([1, 2, 3, 4, 5], _sut.Blocks);
    }

    [Fact]
    public async Task SettingCountInput_ToNonNumericText_ClearsBlocks()
    {
        _sut.CountInput = "5";
        await _sut.WaitForPendingUpdateAsync();

        _sut.CountInput = "abc";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Empty(_sut.Blocks);
    }

    [Fact]
    public async Task SettingCountInput_ToEmptyString_ClearsBlocks()
    {
        _sut.CountInput = "";
        await _sut.WaitForPendingUpdateAsync();

        Assert.Empty(_sut.Blocks);
    }
}
```

`WaitForPendingUpdateAsync` lets the test await the async update triggered by the `partial void On...Changed` hook without a real UI dispatcher.

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter BlockGeneratorViewModelTests
```

Expected: build error — `BlockGeneratorViewModel` not found.

- [ ] **Step 3: Implement**

`Countries.Presentation/ViewModels/BlockGeneratorViewModel.cs`:
```csharp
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
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter BlockGeneratorViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 3`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(presentation): add BlockGeneratorViewModel"
```

---

### Task 28: `CountrySearchViewModel` (TDD — Desafio 2 landing page)

**Files:**
- Create: `Countries.Presentation/ViewModels/CountrySearchViewModel.cs`
- Test: `Countries.Presentation.Tests/ViewModels/CountrySearchViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Presentation.Tests/ViewModels/CountrySearchViewModelTests.cs`:
```csharp
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class CountrySearchViewModelTests
{
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getSelectedCountriesUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<SaveSelectedCountriesRequest, Countries.Domain.Common.Unit> _saveSelectedCountriesUseCase = Substitute.For<IUseCase<SaveSelectedCountriesRequest, Countries.Domain.Common.Unit>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly CountrySearchViewModel _sut;

    public CountrySearchViewModelTests()
    {
        _sut = new CountrySearchViewModel(_getSelectedCountriesUseCase, _saveSelectedCountriesUseCase, _navigationService);
    }

    [Fact]
    public async Task LoadCommand_PopulatesBothRegionListsFromPersistedSelections()
    {
        IReadOnlyList<Country> south = [new Country("BR", "Brasil", "https://flags/br.png")];
        IReadOnlyList<Country> north = [new Country("CA", "Canadá", "https://flags/ca.png")];
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns(south);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns(north);

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Brasil"], _sut.SouthAmericaSelection.Select(c => c.Name));
        Assert.Equal(["Canadá"], _sut.NorthAmericaSelection.Select(c => c.Name));
    }

    [Fact]
    public async Task NavigateToSouthAmericaCommand_NavigatesWithRegionParameter()
    {
        await _sut.NavigateToSouthAmericaCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync(
            "countrylist",
            Arg.Is<IDictionary<string, object>>(d => (Region)d["region"] == Region.SouthAmerica));
    }

    [Fact]
    public async Task RemoveCountryCommand_RemovesFromListAndPersists()
    {
        var country = new Country("BR", "Brasil", "https://flags/br.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([country]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        await _sut.LoadCommand.ExecuteAsync(null);

        await _sut.RemoveCountryCommand.ExecuteAsync((Region.SouthAmerica, country));

        Assert.Empty(_sut.SouthAmericaSelection);
        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.SouthAmerica && r.Countries.Count == 0),
            Arg.Any<CancellationToken>());
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter CountrySearchViewModelTests
```

Expected: build error — `CountrySearchViewModel` not found.

- [ ] **Step 3: Implement**

`Countries.Presentation/ViewModels/CountrySearchViewModel.cs`:
```csharp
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
        await ReloadRegionAsync(Region.SouthAmerica, SouthAmericaSelection);
        await ReloadRegionAsync(Region.NorthAmerica, NorthAmericaSelection);
    }

    [RelayCommand]
    private Task NavigateToSouthAmericaAsync() => NavigateToRegionAsync(Region.SouthAmerica);

    [RelayCommand]
    private Task NavigateToNorthAmericaAsync() => NavigateToRegionAsync(Region.NorthAmerica);

    [RelayCommand]
    private async Task RemoveCountryAsync((Region Region, Country Country) target)
    {
        var list = target.Region == Region.SouthAmerica ? SouthAmericaSelection : NorthAmericaSelection;
        list.Remove(target.Country);
        await saveSelectedCountriesUseCase.ExecuteAsync(new SaveSelectedCountriesRequest(target.Region, list.ToList()));
    }

    private Task NavigateToRegionAsync(Region region) =>
        navigationService.NavigateToAsync("countrylist", new Dictionary<string, object> { ["region"] = region });

    private async Task ReloadRegionAsync(Region region, ObservableCollection<Country> target)
    {
        var countries = await getSelectedCountriesUseCase.ExecuteAsync(region);
        target.Clear();
        foreach (var country in countries)
            target.Add(country);
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter CountrySearchViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 3`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(presentation): add CountrySearchViewModel"
```

---

### Task 29: `CountryListViewModel` (TDD — API-backed list + multi-select + Finalizar)

**Files:**
- Create: `Countries.Presentation/ViewModels/CountryListViewModel.cs`
- Test: `Countries.Presentation.Tests/ViewModels/CountryListViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

`Countries.Presentation.Tests/ViewModels/CountryListViewModelTests.cs`:
```csharp
using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class CountryListViewModelTests
{
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getCountriesByRegionUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getSelectedCountriesUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<SaveSelectedCountriesRequest, Unit> _saveSelectedCountriesUseCase = Substitute.For<IUseCase<SaveSelectedCountriesRequest, Unit>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly CountryListViewModel _sut;

    public CountryListViewModelTests()
    {
        _sut = new CountryListViewModel(_getCountriesByRegionUseCase, _getSelectedCountriesUseCase, _saveSelectedCountriesUseCase, _navigationService);
    }

    [Fact]
    public async Task LoadCommand_TogglesIsLoadingAndPreChecksAlreadySelectedCountries()
    {
        var brasil = new Country("BR", "Brasil", "https://flags/br.png");
        var argentina = new Country("AR", "Argentina", "https://flags/ar.png");
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([argentina, brasil]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([brasil]);
        _sut.Region = Region.SouthAmerica;

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.False(_sut.IsLoading);
        Assert.Equal(2, _sut.Countries.Count);
        Assert.True(_sut.Countries.Single(c => c.Name == "Brasil").IsSelected);
        Assert.False(_sut.Countries.Single(c => c.Name == "Argentina").IsSelected);
    }

    [Fact]
    public async Task FinalizeCommand_SavesOnlySelectedCountriesAndNavigatesBack()
    {
        var brasil = new Country("BR", "Brasil", "https://flags/br.png");
        var argentina = new Country("AR", "Argentina", "https://flags/ar.png");
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([argentina, brasil]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        _sut.Region = Region.SouthAmerica;
        await _sut.LoadCommand.ExecuteAsync(null);
        _sut.Countries.Single(c => c.Name == "Brasil").IsSelected = true;

        await _sut.FinalizeCommand.ExecuteAsync(null);

        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.SouthAmerica && r.Countries.Single().Name == "Brasil"),
            Arg.Any<CancellationToken>());
        await _navigationService.Received(1).GoBackAsync();
    }
}
```

- [ ] **Step 2: Run and verify it fails to compile**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter CountryListViewModelTests
```

Expected: build error — `CountryListViewModel` not found.

- [ ] **Step 3: Implement**

`Countries.Presentation/ViewModels/CountryListViewModel.cs`:
```csharp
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
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task FinalizeAsync()
    {
        IReadOnlyList<Country> selected = Countries.Where(c => c.IsSelected).Select(c => c.Country).ToList();
        await saveSelectedCountriesUseCase.ExecuteAsync(new SaveSelectedCountriesRequest(Region, selected));
        await navigationService.GoBackAsync();
    }
}
```

- [ ] **Step 4: Run and verify the tests pass**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter CountryListViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 2`.

- [ ] **Step 5: Run the full Presentation suite and commit**

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj
git add -A
git commit -m "feat(presentation): add CountryListViewModel"
```

Expected: all Presentation tests green. At this point run `dotnet test Countries.slnx` once to confirm all three test projects (Domain/Data/Presentation) are green together.

---

## Phase 4 — MAUI head: platform adapters, DI, navigation, views

### Task 30: Platform adapters (`IKeyValueStore`, `IAppInfoProvider`, `INavigationService`)

**Files:**
- Create: `Countries/Platform2/MauiPreferencesKeyValueStore.cs`
- Create: `Countries/Platform2/MauiAppInfoProvider.cs`
- Create: `Countries/Platform2/ShellNavigationService.cs`

These are the only classes in the whole solution allowed to touch `Microsoft.Maui.Storage`/`Microsoft.Maui.ApplicationModel`/`Shell` — everything else depends on the ports. No unit tests here (they wrap static MAUI singletons that only work inside a running app); they get exercised by the manual verification pass in Task 40.

- [ ] **Step 1: Write the adapters**

`Countries/Platform2/MauiPreferencesKeyValueStore.cs`:
```csharp
using Countries.Data.Storage;

namespace Countries.Platform2;

public sealed class MauiPreferencesKeyValueStore : IKeyValueStore
{
    public string? Get(string key) => Preferences.Default.Get<string?>(key, null);

    public void Set(string key, string value) => Preferences.Default.Set(key, value);
}
```

`Countries/Platform2/MauiAppInfoProvider.cs`:
```csharp
using Countries.Presentation.Services;

namespace Countries.Platform2;

public sealed class MauiAppInfoProvider : IAppInfoProvider
{
    public string VersionString => AppInfo.Current.VersionString;
}
```

`Countries/Platform2/ShellNavigationService.cs`:
```csharp
using Countries.Presentation.Navigation;

namespace Countries.Platform2;

public sealed class ShellNavigationService : INavigationService
{
    public Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null) =>
        parameters is null
            ? Shell.Current.GoToAsync(route)
            : Shell.Current.GoToAsync(route, parameters);

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
```

- [ ] **Step 2: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(app): add MAUI-specific adapters for storage, app info and navigation"
```

---

### Task 31: DI composition root in `MauiProgram.cs`

**Files:**
- Modify: `Countries/MauiProgram.cs`

- [ ] **Step 1: Read the current file to see the exact insertion point**

```bash
cat "D:\dev\android\project_asaas\Countries\Countries\MauiProgram.cs"
```

- [ ] **Step 2: Replace `MauiProgram.cs` with the full DI-wired version**

`Countries/MauiProgram.cs`:
```csharp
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
        services.AddTransient<IUseCase<Region, IReadOnlyList<Domain.Entities.Country>>, GetCountriesByRegionUseCase>();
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
```

`GetCountriesByRegionUseCase` and `GetSelectedCountriesUseCase` both implement `IUseCase<Region, IReadOnlyList<Country>>`, so `CountrySearchViewModel`/`CountryListViewModel` ask for the concrete classes directly (registered above) instead of the shared interface, which avoids ambiguous DI resolution while keeping every constructor parameter typed against the `IUseCase<,>` port (satisfied by both concrete classes) for unit testing.

- [ ] **Step 3: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: build error only about missing `Countries.Views.*` page classes (created in Tasks 33-37) — everything else should resolve. If other errors appear, fix them before proceeding.

- [ ] **Step 4: Commit**

```bash
git add -A
git commit -m "feat(app): wire dependency injection in MauiProgram"
```

---

### Task 32: `AppShell` routes and startup redirect

**Files:**
- Modify: `Countries/AppShell.xaml`
- Modify: `Countries/AppShell.xaml.cs`

Implements spec §3.5 ("reabertura do app deve ir direto pra Home") and the initial navigation flow.

- [ ] **Step 1: Replace `AppShell.xaml`**

`Countries/AppShell.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Shell
    x:Class="Countries.AppShell"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:views="clr-namespace:Countries.Views"
    Shell.FlyoutBehavior="Disabled"
    Shell.NavBarIsVisible="False">

    <ShellContent
        Route="login"
        ContentTemplate="{DataTemplate views:LoginPage}" />

</Shell>
```

- [ ] **Step 2: Replace `AppShell.xaml.cs`**

`Countries/AppShell.xaml.cs`:
```csharp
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

        var currentUser = await _getCurrentUserUseCase.ExecuteAsync();
        if (currentUser is not null)
            await GoToAsync("//home");
    }
}
```

- [ ] **Step 3: Register `AppShell` in DI (`App.xaml.cs`) so the constructor above resolves**

Read the current file first:
```bash
cat "D:\dev\android\project_asaas\Countries\Countries\App.xaml.cs"
```

Replace `Countries/App.xaml.cs` with:
```csharp
namespace Countries;

public partial class App : Application
{
    public App(AppShell shell)
    {
        InitializeComponent();
        MainPage = shell;
    }
}
```

Add `services.AddTransient<AppShell>();` to `RegisterViewModelsAndPages` in `Countries/MauiProgram.cs` (Task 31), right above `services.AddTransient<LoginPage>();`.

- [ ] **Step 4: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: same "missing page classes" errors as Task 31 Step 3 (resolved in the next tasks); no new errors related to `AppShell`/`App`.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(app): register shell routes and auto-redirect to Home when a session exists"
```

---

### Task 33: `LoginPage`

**Files:**
- Create: `Countries/Views/LoginPage.xaml`
- Create: `Countries/Views/LoginPage.xaml.cs`
- Delete: `Countries/MainPage.xaml`, `Countries/MainPage.xaml.cs`

- [ ] **Step 1: Remove the template's `MainPage`**

```bash
rm "D:\dev\android\project_asaas\Countries\Countries\MainPage.xaml" "D:\dev\android\project_asaas\Countries\Countries\MainPage.xaml.cs"
```

- [ ] **Step 2: Write the view**

`Countries/Views/LoginPage.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<ContentPage
    x:Class="Countries.Views.LoginPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:viewModels="clr-namespace:Countries.Presentation.ViewModels;assembly=Countries.Presentation"
    x:DataType="viewModels:LoginViewModel"
    BackgroundColor="White">

    <VerticalStackLayout Padding="24" Spacing="16" VerticalOptions="Center">

        <Label
            Text="ASAAS"
            FontSize="36"
            FontAttributes="Bold"
            TextColor="#0033CC"
            HorizontalOptions="Center"
            Margin="0,0,0,32" />

        <Entry Placeholder="Usuário" Text="{Binding Username}" />

        <Entry Placeholder="Senha" Text="{Binding Password}" IsPassword="True" />

        <Label
            Text="{Binding ErrorMessage}"
            TextColor="Red"
            IsVisible="{Binding ErrorMessage, Converter={StaticResource StringNotEmptyConverter}}" />

        <Button
            Text="Entrar"
            Command="{Binding LoginCommand}"
            IsEnabled="{Binding IsBusy, Converter={StaticResource InvertedBoolConverter}}"
            BackgroundColor="#0033CC"
            TextColor="White"
            CornerRadius="24"
            HeightRequest="52" />

        <ActivityIndicator IsRunning="{Binding IsBusy}" IsVisible="{Binding IsBusy}" />

    </VerticalStackLayout>
</ContentPage>
```

`Countries/Views/LoginPage.xaml.cs`:
```csharp
using Countries.Presentation.ViewModels;

namespace Countries.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

- [ ] **Step 3: Build for Android (converters referenced above are added in Task 38)**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: build errors about missing `StringNotEmptyConverter`/`InvertedBoolConverter` resources and other still-missing pages — both resolved by Task 38 and Tasks 34-37. Confirm no *other* unexpected errors.

- [ ] **Step 4: Commit**

```bash
git add -A
git commit -m "feat(app): add LoginPage view"
```

---

### Task 34: `HomePage`

**Files:**
- Create: `Countries/Views/HomePage.xaml`
- Create: `Countries/Views/HomePage.xaml.cs`

- [ ] **Step 1: Write the view**

`Countries/Views/HomePage.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<ContentPage
    x:Class="Countries.Views.HomePage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:viewModels="clr-namespace:Countries.Presentation.ViewModels;assembly=Countries.Presentation"
    x:DataType="viewModels:HomeViewModel"
    BackgroundColor="White">

    <Grid Padding="24" RowDefinitions="Auto,*,Auto">

        <Label
            Grid.Row="0"
            Text="{Binding Username, StringFormat='Olá, {0}'}"
            FontSize="24"
            FontAttributes="Bold" />

        <VerticalStackLayout Grid.Row="1" Spacing="16" VerticalOptions="Center">
            <Button
                Text="Geração dinâmica de blocos"
                Command="{Binding NavigateToBlocksCommand}"
                BackgroundColor="#0033CC"
                TextColor="White"
                CornerRadius="24"
                HeightRequest="52" />

            <Button
                Text="Buscar de países via API"
                Command="{Binding NavigateToCountrySearchCommand}"
                BackgroundColor="#0033CC"
                TextColor="White"
                CornerRadius="24"
                HeightRequest="52" />
        </VerticalStackLayout>

        <Label
            Grid.Row="2"
            Text="{Binding AppVersion, StringFormat='Versão {0}'}"
            HorizontalOptions="Center"
            FontAttributes="Bold" />

    </Grid>
</ContentPage>
```

`Countries/Views/HomePage.xaml.cs`:
```csharp
using Countries.Presentation.ViewModels;

namespace Countries.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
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
```

- [ ] **Step 2: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: only the remaining missing-page/converter errors from earlier tasks.

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(app): add HomePage view"
```

---

### Task 35: `BlockGeneratorPage` (Desafio 1)

**Files:**
- Create: `Countries/Views/BlockGeneratorPage.xaml`
- Create: `Countries/Views/BlockGeneratorPage.xaml.cs`

- [ ] **Step 1: Write the view**

The wrapping "boxes fill left-to-right, new row when full" behavior from spec §5.1 is exactly what `FlexLayout` with `Wrap="Wrap"` gives for free — no manual row/column math needed.

`Countries/Views/BlockGeneratorPage.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<ContentPage
    x:Class="Countries.Views.BlockGeneratorPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:viewModels="clr-namespace:Countries.Presentation.ViewModels;assembly=Countries.Presentation"
    x:DataType="viewModels:BlockGeneratorViewModel"
    Title="Geração dinâmica de blocos"
    BackgroundColor="White">

    <VerticalStackLayout Padding="16" Spacing="16">

        <Entry
            Placeholder="Quantidade"
            Text="{Binding CountInput}"
            Keyboard="Numeric" />

        <FlexLayout Wrap="Wrap" Direction="Row" JustifyContent="Start" BindableLayout.ItemsSource="{Binding Blocks}">
            <BindableLayout.ItemTemplate>
                <DataTemplate x:DataType="x:Int32">
                    <Border
                        BackgroundColor="#0033CC"
                        StrokeShape="RoundRectangle 12"
                        Margin="4"
                        Padding="20,16">
                        <Label Text="{Binding .}" TextColor="White" FontAttributes="Bold" HorizontalTextAlignment="Center" />
                    </Border>
                </DataTemplate>
            </BindableLayout.ItemTemplate>
        </FlexLayout>

    </VerticalStackLayout>
</ContentPage>
```

`Countries/Views/BlockGeneratorPage.xaml.cs`:
```csharp
using Countries.Presentation.ViewModels;

namespace Countries.Views;

public partial class BlockGeneratorPage : ContentPage
{
    public BlockGeneratorPage(BlockGeneratorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

- [ ] **Step 2: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: only the remaining missing-page/converter errors from earlier tasks.

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(app): add BlockGeneratorPage view (Desafio 1)"
```

---

### Task 36: `CountrySearchPage` (Desafio 2 landing)

**Files:**
- Create: `Countries/Views/CountrySearchPage.xaml`
- Create: `Countries/Views/CountrySearchPage.xaml.cs`

- [ ] **Step 1: Write the view**

`Countries/Views/CountrySearchPage.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<ContentPage
    x:Class="Countries.Views.CountrySearchPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:viewModels="clr-namespace:Countries.Presentation.ViewModels;assembly=Countries.Presentation"
    xmlns:entities="clr-namespace:Countries.Domain.Entities;assembly=Countries.Domain"
    x:DataType="viewModels:CountrySearchViewModel"
    Title="Buscar de países via API"
    BackgroundColor="White">

    <ScrollView>
        <VerticalStackLayout Padding="16" Spacing="12">

            <Button
                Text="Países da América do Sul"
                Command="{Binding NavigateToSouthAmericaCommand}"
                BackgroundColor="#0033CC"
                TextColor="White"
                CornerRadius="24"
                HeightRequest="52" />

            <CollectionView ItemsSource="{Binding SouthAmericaSelection}" x:DataType="viewModels:CountrySearchViewModel">
                <CollectionView.ItemTemplate>
                    <DataTemplate x:DataType="entities:Country">
                        <Grid ColumnDefinitions="*,Auto" Padding="12" Margin="0,4">
                            <Label Text="{Binding Name}" VerticalOptions="Center" />
                            <Button
                                Grid.Column="1"
                                Text="✕"
                                BackgroundColor="Red"
                                TextColor="White"
                                WidthRequest="36"
                                HeightRequest="36"
                                CornerRadius="18"
                                Command="{Binding Source={RelativeSource AncestorType={x:Type viewModels:CountrySearchViewModel}}, Path=RemoveCountryCommand}"
                                CommandParameter="{Binding Source={RelativeSource AncestorType={x:Type entities:Country}}}" />
                        </Grid>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>

            <Button
                Text="Países da América do Norte"
                Command="{Binding NavigateToNorthAmericaCommand}"
                BackgroundColor="#0033CC"
                TextColor="White"
                CornerRadius="24"
                HeightRequest="52" />

            <CollectionView ItemsSource="{Binding NorthAmericaSelection}">
                <CollectionView.ItemTemplate>
                    <DataTemplate x:DataType="entities:Country">
                        <Grid ColumnDefinitions="*,Auto" Padding="12" Margin="0,4">
                            <Label Text="{Binding Name}" VerticalOptions="Center" />
                            <Button
                                Grid.Column="1"
                                Text="✕"
                                BackgroundColor="Red"
                                TextColor="White"
                                WidthRequest="36"
                                HeightRequest="36"
                                CornerRadius="18"
                                Command="{Binding Source={RelativeSource AncestorType={x:Type viewModels:CountrySearchViewModel}}, Path=RemoveCountryCommand}"
                                CommandParameter="{Binding Source={RelativeSource AncestorType={x:Type entities:Country}}}" />
                        </Grid>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>

        </VerticalStackLayout>
    </ScrollView>
</ContentPage>
```

`RemoveCountryCommand` expects a `(Region, Country)` tuple (Task 28); binding a bare `Country` from XAML compiles but needs a small adapter. Simplify by giving the ViewModel two dedicated commands instead of a tuple-taking one — apply this correction now:

- [ ] **Step 2: Simplify `CountrySearchViewModel.RemoveCountryCommand` into two explicit commands**

Modify `Countries.Presentation/ViewModels/CountrySearchViewModel.cs`: replace the single `RemoveCountryAsync((Region, Country) target)` method with two methods:

```csharp
    [RelayCommand]
    private Task RemoveFromSouthAmericaAsync(Country country) => RemoveCountryAsync(Region.SouthAmerica, SouthAmericaSelection, country);

    [RelayCommand]
    private Task RemoveFromNorthAmericaAsync(Country country) => RemoveCountryAsync(Region.NorthAmerica, NorthAmericaSelection, country);

    private async Task RemoveCountryAsync(Region region, ObservableCollection<Country> list, Country country)
    {
        list.Remove(country);
        await saveSelectedCountriesUseCase.ExecuteAsync(new SaveSelectedCountriesRequest(region, list.ToList()));
    }
```

Update `Countries.Presentation.Tests/ViewModels/CountrySearchViewModelTests.cs`'s `RemoveCountryCommand_RemovesFromListAndPersists` test accordingly:

```csharp
    [Fact]
    public async Task RemoveFromSouthAmericaCommand_RemovesFromListAndPersists()
    {
        var country = new Country("BR", "Brasil", "https://flags/br.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([country]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        await _sut.LoadCommand.ExecuteAsync(null);

        await _sut.RemoveFromSouthAmericaCommand.ExecuteAsync(country);

        Assert.Empty(_sut.SouthAmericaSelection);
        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.SouthAmerica && r.Countries.Count == 0),
            Arg.Any<CancellationToken>());
    }
```

Now fix the XAML above: replace both `Command="{Binding ... RemoveCountryCommand}"` bindings — the South America list uses `RemoveFromSouthAmericaCommand`, the North America list uses `RemoveFromNorthAmericaCommand` — and simplify `CommandParameter` to `{Binding .}` (the `Country` itself, since `x:DataType` on the `DataTemplate` is already `entities:Country`).

Run the updated test to confirm the refactor is still green:

```bash
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj --filter CountrySearchViewModelTests
```

Expected: `Passed! - Failed: 0, Passed: 3`.

`Countries/Views/CountrySearchPage.xaml.cs`:
```csharp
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
```

- [ ] **Step 3: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: only the remaining missing-`CountryListPage` error and converter errors (Tasks 37-38).

- [ ] **Step 4: Commit**

```bash
git add -A
git commit -m "feat(app): add CountrySearchPage view (Desafio 2 landing) and split RemoveCountryCommand per region"
```

---

### Task 37: `CountryListPage` (fetch, multi-select, Finalizar)

**Files:**
- Create: `Countries/Views/CountryListPage.xaml`
- Create: `Countries/Views/CountryListPage.xaml.cs`

- [ ] **Step 1: Write the view**

`Countries/Views/CountryListPage.xaml`:
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<ContentPage
    x:Class="Countries.Views.CountryListPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:viewModels="clr-namespace:Countries.Presentation.ViewModels;assembly=Countries.Presentation"
    xmlns:models="clr-namespace:Countries.Presentation.Models;assembly=Countries.Presentation"
    x:DataType="viewModels:CountryListViewModel"
    Title="Lista de países"
    BackgroundColor="White">

    <Grid RowDefinitions="*,Auto">

        <Grid Grid.Row="0" IsVisible="{Binding IsLoading}">
            <VerticalStackLayout VerticalOptions="Center" Spacing="12">
                <Label Text="Carregando países..." HorizontalOptions="Center" FontAttributes="Bold" />
                <ActivityIndicator IsRunning="{Binding IsLoading}" />
            </VerticalStackLayout>
        </Grid>

        <CollectionView Grid.Row="0" IsVisible="{Binding IsLoading, Converter={StaticResource InvertedBoolConverter}}" ItemsSource="{Binding Countries}">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:SelectableCountry">
                    <Grid ColumnDefinitions="Auto,Auto,*" Padding="12" ColumnSpacing="12">
                        <CheckBox Grid.Column="0" IsChecked="{Binding IsSelected}" />
                        <Image Grid.Column="1" Source="{Binding FlagUrl}" WidthRequest="40" HeightRequest="28" Aspect="AspectFill" />
                        <Label Grid.Column="2" Text="{Binding Name}" VerticalOptions="Center" />
                    </Grid>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

        <Button
            Grid.Row="1"
            Text="Finalizar"
            Command="{Binding FinalizeCommand}"
            BackgroundColor="#0033CC"
            TextColor="White"
            CornerRadius="24"
            HeightRequest="52"
            Margin="16" />

    </Grid>
</ContentPage>
```

`Countries/Views/CountryListPage.xaml.cs`:
```csharp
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

    public Region Region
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
```

- [ ] **Step 2: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: only the two converter-resource errors remain (fixed in Task 38).

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "feat(app): add CountryListPage view (Desafio 2 country list, multi-select, Finalizar)"
```

---

### Task 38: Converters + brand colors

**Files:**
- Create: `Countries/Converters/InvertedBoolConverter.cs`
- Create: `Countries/Converters/StringNotEmptyConverter.cs`
- Modify: `Countries/App.xaml`
- Modify: `Countries/Resources/Styles/Colors.xaml`

- [ ] **Step 1: Write the converters**

`Countries/Converters/InvertedBoolConverter.cs`:
```csharp
using System.Globalization;

namespace Countries.Converters;

public sealed class InvertedBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : value!;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : value!;
}
```

`Countries/Converters/StringNotEmptyConverter.cs`:
```csharp
using System.Globalization;

namespace Countries.Converters;

public sealed class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        !string.IsNullOrEmpty(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
```

- [ ] **Step 2: Read `App.xaml` and register the converters as global resources**

```bash
cat "D:\dev\android\project_asaas\Countries\Countries\App.xaml"
```

Add the converters to `App.xaml`'s `<ResourceDictionary>` (inside the `<Application.Resources>` merged dictionary, alongside the existing `Colors.xaml`/`Styles.xaml` merges):

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Application
    x:Class="Countries.App"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:converters="clr-namespace:Countries.Converters">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="Resources/Styles/Colors.xaml" />
                <ResourceDictionary Source="Resources/Styles/Styles.xaml" />
            </ResourceDictionary.MergedDictionaries>

            <converters:InvertedBoolConverter x:Key="InvertedBoolConverter" />
            <converters:StringNotEmptyConverter x:Key="StringNotEmptyConverter" />
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

(Keep whatever `MergedDictionaries` entries already exist in the file — just add the two `converters:` lines and the `xmlns:converters` namespace.)

- [ ] **Step 3: Set the ASAAS brand blue as the primary color**

Open `Countries/Resources/Styles/Colors.xaml` and set (or add, if the key doesn't already exist):

```xml
<Color x:Key="Primary">#0033CC</Color>
```

- [ ] **Step 4: Build for Android — this should now be a clean build**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: `Build succeeded.` with no errors.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "feat(app): add value converters and ASAAS brand color"
```

---

### Task 39: App version and display name

**Files:**
- Modify: `Countries/Countries.csproj`

Spec §4.3 requires the footer to show the app version; `HomeViewModel` (Task 26) already reads it from `IAppInfoProvider` → `AppInfo.Current.VersionString`, which MAUI derives from `ApplicationDisplayVersion`. Align it with the screenshot ("Versão 1.0.0").

- [ ] **Step 1: Confirm/update the version property**

In `Countries/Countries.csproj`, confirm:
```xml
<ApplicationDisplayVersion>1.0.0</ApplicationDisplayVersion>
<ApplicationVersion>1</ApplicationVersion>
```

- [ ] **Step 2: Build for Android**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add -A
git commit -m "chore: set app display version to 1.0.0"
```

---

### Task 40: Full solution build, full test run, manual verification on device/emulator

**Files:** none (verification only)

- [ ] **Step 1: Run every unit test in the solution**

```bash
cd "D:\dev\android\project_asaas\Countries"
dotnet test Countries.Domain.Tests/Countries.Domain.Tests.csproj
dotnet test Countries.Data.Tests/Countries.Data.Tests.csproj
dotnet test Countries.Presentation.Tests/Countries.Presentation.Tests.csproj
```

Expected: all three green, 0 failures.

- [ ] **Step 2: Build the app for Android in Release configuration (matches the "must compile and run" delivery requirement)**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android -c Release
```

Expected: `Build succeeded.`

- [ ] **Step 3: Run on an Android emulator or connected device and manually walk the flow**

```bash
dotnet build Countries/Countries.csproj -f net10.0-android -t:Run
```

Manually verify against the spec, in order:
1. Login screen shows Usuário/Senha/Entrar; entering any non-empty username+password and tapping "Entrar" shows a brief busy state, then navigates to Home.
2. Home shows "Olá, {username}" at the top and "Versão 1.0.0" at the bottom, plus the two challenge buttons.
3. "Geração dinâmica de blocos" → typing `8` renders 8 numbered boxes wrapping left-to-right into a new row when the previous one fills.
4. "Buscar de países via API" → tapping "Países da América do Sul" navigates to the country list, which shows a loading state then a real list of South American countries with flags; select 2-3, tap "Finalizar", confirm you land back on the search page with those countries listed under the South America button, each removable via the ✕ button.
5. Repeat step 4 for "Países da América do Norte".
6. Force-close and reopen the app: it must land directly on Home (not Login), with the same username and the same previously-selected countries still shown under Desafio 2 when you navigate back into it.

- [ ] **Step 4: Record the result**

If every check in Step 3 passes, the implementation satisfies every requirement in `desafio-tecnico-net-maui.docx_(3).pdf`. If any step fails, use `superpowers:systematic-debugging` to isolate and fix before packaging for delivery.

- [ ] **Step 5: Package for delivery (spec §8.1)**

```bash
cd "D:\dev\android\project_asaas"
find Countries -type d \( -name bin -o -name obj \) -prune -o -type f -print | zip Countries-delivery.zip -@
```

(On Windows PowerShell, zip everything except `bin`/`obj` via Explorer or `Compress-Archive` with an exclude filter instead — the goal is just: no `bin`/`obj` folders in the final zip.)

---

## Self-review notes

- **Spec coverage:** §3 Login (Tasks 9, 18, 25, 33) ✓ · §3.5 persistence/auto-redirect (Tasks 16, 32) ✓ · §4 Home incl. username + version footer (Tasks 10, 23, 26, 30, 34, 39) ✓ · §5 Desafio 1 dynamic grid (Tasks 14, 27, 35) ✓ · §6 Desafio 2 region buttons + persisted selection list (Tasks 17, 28, 36) ✓ · §7 country list fetch/select/Finalizar against the real API (Tasks 19-22, 29, 37) ✓ · §8.1 compiles/runs on Android + delivery zip (Task 40) ✓. Unit tests exist for every use case, repository, mapper, API client and ViewModel (Tasks 9-22, 25-29), fulfilling "testes unitários" beyond the spec's own "opcional" bar.
- **Placeholder scan:** no "TBD"/"similar to Task N" left in any step; every code block is complete and copy-pasteable.
- **Type consistency:** `IUseCase<TRequest,TResponse>`/`IUseCase<TResponse>` (Task 8) are used identically across Domain (Tasks 9-14), Presentation (Tasks 25-29) and DI wiring (Task 31). `Region`, `Country`, `AppUser`, `Unit` are defined once (Task 6) and referenced everywhere by the same names. `CountrySearchViewModel.RemoveCountryCommand` was corrected to two region-specific commands in Task 36 Step 2 — the corresponding test in Task 28 is superseded by the updated test shown in Task 36 Step 2; when executing Task 28, use the version from Task 36 if implementing both in one session, or apply Task 36's Step 2 diff immediately after Task 28.
