using System.Threading.Tasks;
using Soenneker.Sampoq.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Sampoq.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SampoqOpenApiClientUtilTests : HostedUnitTest
{
    private readonly ISampoqOpenApiClientUtil _openapiclientutil;

    public SampoqOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<ISampoqOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Datasets.SupplyChain.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/datasets/supply-chain");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
