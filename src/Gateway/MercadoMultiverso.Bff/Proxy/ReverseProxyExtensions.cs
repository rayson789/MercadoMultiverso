using MercadoMultiverso.Bff.Authentication;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;
using Yarp.ReverseProxy.Transforms;

namespace MercadoMultiverso.Bff.Proxy;

public static class ReverseProxyExtensions
{
    public static IServiceCollection AddMercadoReverseProxy(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddReverseProxy()
            .LoadFromConfig(
                configuration.GetSection("ReverseProxy"))
            .AddTransforms(builderContext =>
            {
                builderContext.AddRequestTransform(
                    async transformContext =>
                    {
                        var tokenRefreshService =
                            transformContext.HttpContext
                                .RequestServices
                                .GetRequiredService<TokenRefreshService>();

                        var accessToken =
                            await tokenRefreshService
                                .GetValidAccessTokenAsync(
                                    transformContext.HttpContext,
                                    transformContext.HttpContext.RequestAborted);

                        if (!string.IsNullOrWhiteSpace(accessToken))
                        {
                            transformContext.ProxyRequest
                                .Headers.Authorization =
                                new AuthenticationHeaderValue(
                                    "Bearer",
                                    accessToken);
                        }
                    });
            });

        return services;
    }
}