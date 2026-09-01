using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MercadoMultiverso.Orders.Api.Authentication;
public static class AuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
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

                options.RequireHttpsMetadata = false;

                // Mantém nomes originais das claims do JWT,
                // como "sub" e "preferred_username".
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        NameClaimType = "preferred_username"
                    };
            });

        services.AddAuthorization();

        return services;
    }
}
