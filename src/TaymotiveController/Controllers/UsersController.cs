using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using TaymotiveController.Data;
using TaymotiveController.Security;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class UsersController
    {
        private readonly IUserRepository repository;

        // Constructor para la version web con MySQL.
        public UsersController()
            : this(new UserRepository())
        {
        }

        // Compatibilidad temporal con V1.
        public UsersController(string filePath)
            : this(new FileUserRepository(filePath))
        {
        }

        // Inyeccion de dependencias para testing.
        public UsersController(IUserRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository)
                );
        }

        // Obtener todos los usuarios.
        public List<User> GetUsers()
        {
            return repository.GetUsers();
        }

        // Obtener la cantidad total de usuarios.
        public int GetTotalUsers()
        {
            return GetUsers().Count;
        }

        // Buscar un usuario por su ID.
        public User? GetUserById(int id)
        {
            return repository.GetUserById(id);
        }

        // Registrar un nuevo usuario.
        public bool RegisterUser(
            string name,
            int age,
            double weight,
            double height,
            string username,
            string password,
            string goal)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                age <= 0 ||
                weight <= 0 ||
                height <= 0 ||
                password.Length < 12)
            {
                return false;
            }

            if (repository.GetUserByUsername(
                username.Trim()) != null)
            {
                return false;
            }

            User newUser = new User(
                0,
                name.Trim(),
                age,
                weight,
                height,
                username.Trim(),
                PasswordHelper.HashPassword(password),
                goal.Trim()
            );

            newUser.IsActivated = true;
            newUser.IsActive = true;
            newUser.Role = "User";

            return repository.AddUser(newUser);
        }

        // Modificar un usuario existente.
        public bool UpdateUser(
            int id,
            string name,
            int age,
            double weight,
            double height,
            string username,
            string goal)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(username) ||
                age <= 0 ||
                weight <= 0 ||
                height <= 0)
            {
                return false;
            }

            User? userToUpdate =
                repository.GetUserById(id);

            if (userToUpdate == null)
            {
                return false;
            }

            User? existingUser =
                repository.GetUserByUsername(
                    username.Trim()
                );

            if (existingUser != null &&
                existingUser.Id != id)
            {
                return false;
            }

            userToUpdate.Name = name.Trim();
            userToUpdate.Age = age;
            userToUpdate.Weight = weight;
            userToUpdate.Height = height;
            userToUpdate.Username = username.Trim();
            userToUpdate.Goal = goal.Trim();

            return repository.UpdateUser(userToUpdate);
        }

        // Generar codigo de activacion.
        public string? GenerateActivationCode(
            int administratorId,
            int userId)
        {
            User? administrator =
                repository.GetUserById(administratorId);

            if (administrator == null ||
                !administrator.IsAdmin ||
                !administrator.IsActive)
            {
                return null;
            }

            User? userToActivate =
                repository.GetUserById(userId);

            if (userToActivate == null ||
                IsProtectedAccount(userToActivate) ||
                !userToActivate.IsActive)
            {
                return null;
            }

            if (userToActivate.IsActivated ||
                !string.IsNullOrWhiteSpace(
                    userToActivate.Password))
            {
                return null;
            }

            // Generar un codigo de 18 caracteres.
            byte[] randomBytes =
                RandomNumberGenerator.GetBytes(9);

            string activationCode =
                Convert.ToHexString(randomBytes);

            userToActivate.ActivationCodeHash =
                PasswordHelper.HashPassword(
                    activationCode
                );

            userToActivate.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(24);

            if (!repository.UpdateUser(userToActivate))
            {
                return null;
            }

            return activationCode;
        }

        // Activar cuenta con codigo y contrasena.
        public bool ActivateAccount(
            string username,
            string activationCode,
            string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(activationCode) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 12)
            {
                return false;
            }

            User? user =
                repository.GetUserByUsername(
                    username.Trim()
                );

            if (user == null ||
                IsProtectedAccount(user) ||
                !user.IsActive ||
                user.IsActivated ||
                !string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    user.ActivationCodeHash) ||
                user.ActivationCodeExpiration == null)
            {
                return false;
            }

            if (DateTime.UtcNow >
                user.ActivationCodeExpiration.Value)
            {
                return false;
            }

            bool validCode =
                PasswordHelper.VerifyPassword(
                    activationCode.Trim(),
                    user.ActivationCodeHash
                );

            if (!validCode)
            {
                return false;
            }

            user.Password =
                PasswordHelper.HashPassword(
                    newPassword
                );

            user.IsActivated = true;

            user.ActivationCodeHash = string.Empty;
            user.ActivationCodeExpiration = null;

            return repository.UpdateUser(user);
        }

        // Consultar si un usuario esta activado.
        public bool IsUserActivated(int userId)
        {
            User? user = GetUserById(userId);

            if (user == null)
            {
                return false;
            }

            return user.IsActivated ||
                !string.IsNullOrWhiteSpace(
                    user.Password
                );
        }

        // Restablecer contrasena.
        public bool ResetUserPassword(
            int userId,
            string newPassword)
        {
            if (userId <= 0 ||
                string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 12)
            {
                return false;
            }

            User? user =
                repository.GetUserById(userId);

            if (user == null ||
                IsProtectedAccount(user))
            {
                return false;
            }

            user.Password =
                PasswordHelper.HashPassword(
                    newPassword
                );

            user.IsActivated = true;

            user.ActivationCodeHash = string.Empty;
            user.ActivationCodeExpiration = null;

            return repository.UpdateUser(user);
        }

        // Eliminar un usuario existente.
        public bool DeleteUser(int id)
        {
            User? userToDelete =
                repository.GetUserById(id);

            if (userToDelete == null ||
                IsProtectedAccount(userToDelete))
            {
                return false;
            }

            return repository.DeleteUser(id);
        }

        // Proteger cuentas administrativas.
        private static bool IsProtectedAccount(User user)
        {
            return user.IsAdmin ||
                user.IsPaymentAdmin ||
                string.Equals(
                    user.Username,
                    "admin",
                    StringComparison.OrdinalIgnoreCase
                );
        }
    }
}
