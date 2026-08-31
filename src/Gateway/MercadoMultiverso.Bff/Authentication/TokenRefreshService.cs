using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;

namespace MercadoMultiverso.Bff.Authentication;

public sealed class TokenRefreshService
{
    private static readonly TimeSpan RefreshBeforeExpiration =
        TimeSpan.FromMinutes(1);

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TokenRefreshService> _logger;

    public TokenRefreshService(HttpClient httpClient, IConfiguration configuration, ILogger<TokenRefreshService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string?> GetValidAccessTokenAsync(HttpContext httpContext, CancellationToken cancellationToken = default)
    {
        var authenticationResult =
            await httpContext.AuthenticateAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

        if (!authenticationResult.Succeeded ||
            authenticationResult.Principal is null ||
            authenticationResult.Properties is null)
        {
            return null;
        }

        var properties = authenticationResult.Properties;

        var accessToken =
            properties.GetTokenValue("access_token");

        var expiresAtValue =
            properties.GetTokenValue("expires_at");

        if (IsAccessTokenValid(expiresAtValue))
        {
            return accessToken;
        }

        var refreshToken =
            properties.GetTokenValue("refresh_token");

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        return await RefreshAccessTokenAsync(
            httpContext,
            authenticationResult.Principal,
            properties,
            refreshToken,
            cancellationToken);
    }

    private static bool IsAccessTokenValid(string? expiresAtValue)
    {
        if (string.IsNullOrWhiteSpace(expiresAtValue))
            return false;

        if (!DateTimeOffset.TryParse(
                expiresAtValue,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var expiresAt))
        {
            return false;
        }

        return expiresAt >
               DateTimeOffset.UtcNow + RefreshBeforeExpiration;
    }

    private async Task<string?> RefreshAccessTokenAsync(HttpContext httpContext, ClaimsPrincipal principal, AuthenticationProperties properties, string refreshToken,
        CancellationToken cancellationToken)
    {
        var authority =
            _configuration["Authentication:Authority"]
            ?? throw new InvalidOperationException(
                "Authentication Authority is not configured.");

        var clientId =
            _configuration["Authentication:ClientId"]
            ?? throw new InvalidOperationException(
                "Authentication ClientId is not configured.");

        var clientSecret =
            _configuration["Authentication:ClientSecret"]
            ?? throw new InvalidOperationException(
                "Authentication ClientSecret is not configured.");

        var tokenEndpoint =
            $"{authority.TrimEnd('/')}/protocol/openid-connect/token";

        using var requestContent =
            new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["grant_type"] = "refresh_token",
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["refresh_token"] = refreshToken
                });

        using var response =
            await _httpClient.PostAsync(
                tokenEndpoint,
                requestContent,
                cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "Access token refresh failed with status code {StatusCode}.",
                response.StatusCode);

            await httpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return null;
        }

        var tokenResponse =
            await response.Content.ReadFromJsonAsync<TokenRefreshResponse>(
                cancellationToken);

        if (tokenResponse is null ||
            string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
        {
            return null;
        }

        properties.UpdateTokenValue(
            "access_token",
            tokenResponse.AccessToken);

        if (!string.IsNullOrWhiteSpace(tokenResponse.RefreshToken))
        {
            properties.UpdateTokenValue(
                "refresh_token",
                tokenResponse.RefreshToken);
        }

        properties.UpdateTokenValue(
            "expires_at",
            DateTimeOffset.UtcNow
                .AddSeconds(tokenResponse.ExpiresIn)
                .ToString("O", CultureInfo.InvariantCulture));

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties);

        _logger.LogInformation(
            "Access token refreshed successfully.");

        return tokenResponse.AccessToken;
    }

    private sealed record TokenRefreshResponse(
        [property: JsonPropertyName("access_token")]
        string AccessToken,

        [property: JsonPropertyName("refresh_token")]
        string? RefreshToken,

        [property: JsonPropertyName("expires_in")]
        int ExpiresIn);
}