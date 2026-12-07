using System;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class LoginController
    {
        private readonly IUserRepository repository;

        public User? CurrentUser { get; private set; }

        public LoginController()
            : this(new UserRepository())
        {
        }

        public LoginController(string filePath)
            : this(new FileUserRepository(filePath))
        {
        }

        public LoginController(IUserRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public bool ValidateUser(
            string username,
            string password)
        {
            CurrentUser = null;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            User? user = repository.GetUserByUsername(
                username.Trim());

            if (user == null)
            {
                return false;
            }

            if (!user.IsActive)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            if (!string.Equals(
                password,
                user.Password,
                StringComparison.Ordinal))
            {
                return false;
            }

            CurrentUser = user;

            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}