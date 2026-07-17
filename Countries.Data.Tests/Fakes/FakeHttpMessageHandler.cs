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
