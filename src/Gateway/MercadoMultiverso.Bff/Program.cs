using MercadoMultiverso.Bff.Authentication;
using MercadoMultiverso.Bff.Proxy;
using MercadoMultiverso.Bff.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBffAuthentication(
    builder.Configuration);

builder.Services.AddCsrfProtection();

builder.Services.AddMercadoReverseProxy(
    builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    var requiresCsrfValidation =
        HttpMethods.IsPost(context.Request.Method) ||
        HttpMethods.IsPut(context.Request.Method) ||
        HttpMethods.IsPatch(context.Request.Method) ||
        HttpMethods.IsDelete(context.Request.Method);

    var isProtectedPath =
        context.Request.Path.StartsWithSegments("/api") ||
        context.Request.Path.StartsWithSegments("/bff");

    if (!requiresCsrfValidation || !isProtectedPath)
    {
        await next();
        return;
    }

    var antiforgery =
        context.RequestServices
            .GetRequiredService<IAntiforgery>();

    try
    {
        await antiforgery.ValidateRequestAsync(context);

        await next();
    }
    catch (AntiforgeryValidationException)
    {
        context.Response.StatusCode =
            StatusCodes.Status400BadRequest;

        await context.Response.WriteAsJsonAsync(new
        {
            title = "Invalid CSRF token",
            status = StatusCodes.Status400BadRequest
        });
    }
});

app.MapGet(
    "/bff/csrf",
    (HttpContext context, IAntiforgery antiforgery) =>
    {
        var tokens =
            antiforgery.GetAndStoreTokens(context);

        return Results.Ok(new
        {
            token = tokens.RequestToken,
            headerName = tokens.HeaderName
        });
    })
    .RequireAuthorization();

app.MapGet(
    "/bff/login",
    async (HttpContext context) =>
    {
        await context.ChallengeAsync(
            OpenIdConnectDefaults.AuthenticationScheme,
            new AuthenticationProperties
            {
                RedirectUri = "/bff/user"
            });
    });

app.MapGet(
    "/bff/user",
    (HttpContext context) =>
    {
        return Results.Ok(new
        {
            IsAuthenticated =
                context.User.Identity?.IsAuthenticated ?? false,

            Username =
                context.User.Identity?.Name
        });
    })
    .RequireAuthorization();

app.MapPost(
    "/bff/logout",
    async (HttpContext context) =>
    {
        await context.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        await context.SignOutAsync(
            OpenIdConnectDefaults.AuthenticationScheme,
            new AuthenticationProperties
            {
                RedirectUri = "/"
            });
    })
    .RequireAuthorization();

app.MapReverseProxy();

app.Run();