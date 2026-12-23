using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.OpenFigi.OpenApiClient.Tests;

public sealed class OpenFigiOpenApiClientTests
{
    [Test]
    public async Task SetsDefaultServerAndPreservesOverrides()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        _ = new OpenFigiOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl.TrimEnd('/')).IsEqualTo("https://api.openfigi.com/v3");
        adapter.BaseUrl = "https://example.org";
        _ = new OpenFigiOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl).IsEqualTo("https://example.org");
    }
}
