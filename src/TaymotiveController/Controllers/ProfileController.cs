using System;
using TaymotiveController.Data;
using TaymotiveController.Security;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class ProfileController
    {
        private readonly IUserRepository repository;

        // Constructor para MySQL.
        public ProfileController()
            : this(new UserRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public ProfileController(string filePath)
            : this(new FileUserRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public ProfileController(IUserRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        // Consultar informacion del usuario.
        public User? GetUserProfile(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }

            return repository.GetUserById(userId);
        }

        // Cambiar la contrasena de la cuenta autenticada.
        public bool ChangePassword(
            User currentUser,
            string currentPassword,
            string newPassword)
        {
            if (currentUser == null ||
                currentUser.Id <= 0 ||
                string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 12)
            {
                return false;
            }

            User? user = repository.GetUserById(
                currentUser.Id);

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

            bool validPassword =
                PasswordHelper.VerifyPassword(
                    currentPassword,
                    user.Password);

            if (!validPassword)
            {
                return false;
            }

            // Evitar reutilizar la contrasena actual.
            if (PasswordHelper.VerifyPassword(
                newPassword,
                user.Password))
            {
                return false;
            }

            // Guardar la nueva contrasena mediante hash.
            user.Password =
                PasswordHelper.HashPassword(newPassword);

            return repository.UpdateUser(user);
        }
    }
}