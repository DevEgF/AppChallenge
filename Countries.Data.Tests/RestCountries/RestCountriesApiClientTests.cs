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
