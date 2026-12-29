using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Sampoq.HttpClients.Registrars;
using Soenneker.Sampoq.OpenApiClientUtil.Abstract;

namespace Soenneker.Sampoq.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class SampoqOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="SampoqOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddSampoqOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddSampoqOpenApiHttpClientAsSingleton()
                .TryAddSingleton<ISampoqOpenApiClientUtil, SampoqOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="SampoqOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddSampoqOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddSampoqOpenApiHttpClientAsSingleton()
                .TryAddScoped<ISampoqOpenApiClientUtil, SampoqOpenApiClientUtil>();

        return services;
    }
}
