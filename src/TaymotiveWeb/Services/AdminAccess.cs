using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using TaymotiveController.Controllers;

namespace TaymotiveWeb.Services
{
    public static class AdminAccess
    {
        public static async Task<bool> IsAuthorizedAsync(
            AuthenticationStateProvider authentication,
            UsersController usersController)
        {
            AuthenticationState state =
                await authentication.GetAuthenticationStateAsync();

            ClaimsPrincipal principal = state.User;

            if (principal.Identity?.IsAuthenticated != true ||
                !principal.IsInRole("Admin"))
            {
                return false;
            }

            string? identifier = principal.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(identifier, out int userId))
            {
                return false;
            }

            var user = usersController.GetUserById(userId);

            return user != null &&
                user.IsActive &&
                user.IsAdmin;
        }
    }
}