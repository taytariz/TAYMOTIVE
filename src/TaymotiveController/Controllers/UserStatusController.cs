
using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class UserStatusController
    {
        private readonly IUserRepository userRepository;

        public UserStatusController(
            IUserRepository userRepository)
        {
            this.userRepository = userRepository
                ?? throw new ArgumentNullException(
                    nameof(userRepository)
                );
        }

        public List<User> GetManagedUsers(
            int administratorId)
        {
            if (!IsAuthorizedAdministrator(
                administratorId))
            {
                throw new UnauthorizedAccessException(
                    "No tiene permisos para consultar usuarios."
                );
            }

            return userRepository
                .GetUsers()
                .Where(IsEligibleUser)
                .Select(user => new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Username = user.Username,
                    Role = user.Role,
                    IsActive = user.IsActive
                })
                .OrderBy(user => user.Name)
                .ThenBy(user => user.Id)
                .ToList();
        }

        public bool SetUserActive(
            int administratorId,
            int userId,
            bool isActive)
        {
            if (!IsAuthorizedAdministrator(
                administratorId))
            {
                return false;
            }

            if (userId <= 0 ||
                userId == administratorId)
            {
                return false;
            }

            User? user =
                userRepository.GetUserById(userId);

            if (user == null ||
                !IsEligibleUser(user))
            {
                return false;
            }

            if (user.IsActive == isActive)
            {
                return true;
            }

            user.IsActive = isActive;

            return userRepository.UpdateUser(user);
        }

        private bool IsAuthorizedAdministrator(
            int administratorId)
        {
            if (administratorId <= 0)
            {
                return false;
            }

            User? administrator =
                userRepository.GetUserById(
                    administratorId
                );

            return administrator != null &&
                   administrator.IsActive &&
                   administrator.IsPaymentAdmin;
        }

        private static bool IsEligibleUser(User user)
        {
            return user.Role == "User" &&
                   !user.IsAdmin &&
                   !user.IsPaymentAdmin &&
                   !string.Equals(
                       user.Username,
                       "admin",
                       StringComparison.OrdinalIgnoreCase
                   );
        }
    }
}
