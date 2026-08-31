using MercadoMultiverso.Catalog.Api.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text.Json;

namespace MercadoMultiverso.Catalog.Api.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var authority = configuration["Authentication:Authority"]
            ?? throw new InvalidOperationException(
                "Authentication Authority is not configured.");

        var audience = configuration["Authentication:Audience"]
            ?? throw new InvalidOperationException(
                "Authentication Audience is not configured.");

        services
           .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
           .AddJwtBearer(options =>
           {
               options.Authority = authority;
               options.Audience = audience;

               // Somente desenvolvimento local.
               options.RequireHttpsMetadata = false;

               options.TokenValidationParameters =
                   new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateLifetime = true,
                       ValidateIssuerSigningKey = true,

                       NameClaimType = "preferred_username",
                       RoleClaimType = ClaimTypes.Role
                   };

               options.Events = new JwtBearerEvents
               {
                   OnTokenValidated = context =>
                   {
                       MapRealmRoles(context.Principal);
                       return Task.CompletedTask;
                   }
               };
           });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                AuthorizationPolicies.ManageCatalog,
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireRole(AuthorizationRoles.Admin);
                });
        });

        return services;
    }

    private static void MapRealmRoles(ClaimsPrincipal? principal)
    {
        if (principal?.Identity is not ClaimsIdentity identity)
            return;

        var realmAccessClaim = principal.FindFirst("realm_access");

        if (realmAccessClaim is null)
            return;

        using var document = JsonDocument.Parse(
            realmAccessClaim.Value);

        if (!document.RootElement.TryGetProperty(
                "roles",
                out var roles))
        {
            return;
        }

        foreach (var role in roles.EnumerateArray())
        {
            var roleName = role.GetString();

            if (!string.IsNullOrWhiteSpace(roleName))
            {
                identity.AddClaim(
                    new Claim(
                        ClaimTypes.Role,
                        roleName));
            }
        }
    }
}

