
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using TaymotiveController.Controllers;

namespace TaymotiveWeb.Services
{
    public static class PaymentAdminAccess
    {
        public static async Task<bool> IsAuthorizedAsync(
            AuthenticationStateProvider authentication,
            UsersController usersController)
        {
            var authenticationState =
                await authentication.GetAuthenticationStateAsync();

            var principal = authenticationState.User;

            if (principal.Identity?.IsAuthenticated != true)
            {
                return false;
            }

            if (!principal.IsInRole("PaymentAdmin"))
            {
                return false;
            }

            string? userIdValue =
                principal.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

            if (!int.TryParse(userIdValue, out int userId) ||
                userId <= 0)
            {
                return false;
            }

            var user = usersController.GetUserById(userId);

            return user != null &&
                   user.IsActive &&
                   user.IsPaymentAdmin;
        }
    }
}
