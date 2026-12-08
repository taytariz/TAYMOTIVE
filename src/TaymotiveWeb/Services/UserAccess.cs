
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using TaymotiveController.Controllers;
using TaymotiveModels.Models;

namespace TaymotiveWeb.Services
{
    public static class UserAccess
    {
        public static async Task<User?> GetCurrentUserAsync(
            AuthenticationStateProvider authentication,
            ProfileController profileController)
        {
            AuthenticationState state =
                await authentication.GetAuthenticationStateAsync();

            ClaimsPrincipal principal = state.User;

            if (principal.Identity?.IsAuthenticated != true ||
                !principal.IsInRole("User"))
            {
                return null;
            }

            string? identifier = principal.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(identifier, out int userId) ||
                userId <= 0)
            {
                return null;
            }

            User? user =
                profileController.GetUserProfile(userId);

            if (user == null ||
                !user.IsActive ||
                user.Role != "User")
            {
                return null;
            }

            return user;
        }
    }
}
