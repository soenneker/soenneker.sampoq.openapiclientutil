using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Sampoq.HttpClients.Abstract;
using Soenneker.Sampoq.OpenApiClientUtil.Abstract;
using Soenneker.Sampoq.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Sampoq.OpenApiClientUtil;

public sealed class SampoqOpenApiClientUtil : ISampoqOpenApiClientUtil
{
    private readonly AsyncSingleton<SampoqOpenApiClient> _client;

    public SampoqOpenApiClientUtil(ISampoqOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<SampoqOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new SampoqOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<SampoqOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
