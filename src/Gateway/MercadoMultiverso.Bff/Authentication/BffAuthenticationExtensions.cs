using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace MercadoMultiverso.Bff.Authentication;

public static class BffAuthenticationExtensions
{
    public static IServiceCollection AddBffAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var authority = configuration["Authentication:Authority"]
            ?? throw new InvalidOperationException(
                "Authentication Authority is not configured.");

        var clientId = configuration["Authentication:ClientId"]
           ?? throw new InvalidOperationException(
               "Authentication ClientId is not configured.");

        var clientSecret = configuration["Authentication:ClientSecret"]
            ?? throw new InvalidOperationException(
                "Authentication ClientSecret is not configured.");

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;

                options.DefaultSignInScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.Cookie.Name =
                    "__Host-MercadoMultiverso.Bff";

                options.Cookie.HttpOnly = true;

                options.Cookie.SecurePolicy =
                    CookieSecurePolicy.Always;

                options.Cookie.SameSite =
                    SameSiteMode.Lax;

                options.Cookie.Path = "/";

                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api") ||
                        context.Request.Path.StartsWithSegments("/bff"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);

                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api") ||
                        context.Request.Path.StartsWithSegments("/bff"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status403Forbidden;

                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);

                    return Task.CompletedTask;
                };
            })
            .AddOpenIdConnect(
                OpenIdConnectDefaults.AuthenticationScheme,
                options =>
                {
                    options.SignInScheme =
                        CookieAuthenticationDefaults.AuthenticationScheme;

                    options.Authority = authority;
                    options.ClientId = clientId;
                    options.ClientSecret = clientSecret;

                    options.ResponseType = "code";
                    options.UsePkce = true;

                    options.SaveTokens = true;

                    // Keycloak local está em HTTP.
                    options.RequireHttpsMetadata = false;

                    options.MapInboundClaims = false;

                    options.Scope.Clear();
                    options.Scope.Add("openid");
                    options.Scope.Add("profile");
                    options.Scope.Add("email");

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            NameClaimType = "preferred_username"
                        };
                });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                "authenticated",
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                });
        });

        services.AddHttpClient<TokenRefreshService>();

        return services;
    }
}