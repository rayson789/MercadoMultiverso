namespace MercadoMultiverso.Bff.Security;
public static class CsrfExtensions
{
    public const string HeaderName = "X-CSRF-TOKEN";

    public static IServiceCollection AddCsrfProtection(
        this IServiceCollection services)
    {
        services.AddAntiforgery(options =>
        {
            options.HeaderName = HeaderName;

            options.Cookie.Name =
                "__Host-MercadoMultiverso.Antiforgery";

            options.Cookie.HttpOnly = true;

            options.Cookie.SecurePolicy =
                CookieSecurePolicy.Always;

            options.Cookie.SameSite =
                SameSiteMode.Strict;

            options.Cookie.Path = "/";
        });

        return services;
    }
}
