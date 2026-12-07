using System;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class ProfileController
    {
        private readonly IUserRepository repository;

        public ProfileController()
            : this(new UserRepository())
        {
        }

        public ProfileController(string filePath)
            : this(new FileUserRepository(filePath))
        {
        }

        public ProfileController(IUserRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public User? GetUserProfile(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }

            return repository.GetUserById(userId);
        }

        public bool ChangePassword(
            User currentUser,
            string currentPassword,
            string newPassword)
        {
            if (currentUser == null ||
                currentUser.Id <= 0 ||
                string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 8)
            {
                return false;
            }

            User? user =
                repository.GetUserById(currentUser.Id);

            if (user == null ||
                !user.IsActive ||
                string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            if (!string.Equals(
                user.Username,
                currentUser.Username,
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.Equals(
                currentPassword,
                user.Password,
                StringComparison.Ordinal))
            {
                return false;
            }

            if (string.Equals(
                newPassword,
                user.Password,
                StringComparison.Ordinal))
            {
                return false;
            }

            user.Password = newPassword;

            return repository.UpdateUser(user);
        }
    }
}