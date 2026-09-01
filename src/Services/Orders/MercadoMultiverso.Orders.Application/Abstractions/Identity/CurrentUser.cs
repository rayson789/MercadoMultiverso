using Microsoft.AspNetCore.Http;

namespace MercadoMultiverso.Orders.Application.Abstractions.Identity;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserId
    {
        get
        {
            var user =
                _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                throw new InvalidOperationException(
                    "The current user is not authenticated.");
            }

            var userId =
                user.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException(
                    "The authenticated user does not contain a subject identifier.");
            }

            return userId;
        }
    }
}