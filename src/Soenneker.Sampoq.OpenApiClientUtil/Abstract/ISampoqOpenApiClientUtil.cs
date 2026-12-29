using Soenneker.Sampoq.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Sampoq.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface ISampoqOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Sampoq client.</summary>
    ValueTask<SampoqOpenApiClient> Get(CancellationToken cancellationToken = default);
}
