using System;
using TaymotiveController.Data;
using TaymotiveController.Security;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class LoginController
    {
        private readonly IUserRepository repository;

        // Usuario que inicio sesion.
        public User? CurrentUser { get; private set; }

        // Constructor para V2 con MySQL.
        public LoginController()
            : this(new UserRepository())
        {
        }

        // Compatibilidad temporal con V1.
        public LoginController(string filePath)
            : this(new FileUserRepository(filePath))
        {
        }

        // Inyeccion de dependencias para testing.
        public LoginController(IUserRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository)
                );
        }

        // Validar credenciales del usuario.
        public bool ValidateUser(
            string username,
            string password)
        {
            // Limpiar cualquier sesion anterior.
            CurrentUser = null;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            User? user =
                repository.GetUserByUsername(
                    username.Trim()
                );

            if (user == null)
            {
                return false;
            }

            // Impedir el acceso a cuentas desactivadas.
            if (!user.IsActive)
            {
                return false;
            }

            // Las cuentas sin contrasena no pueden
            // iniciar sesion.
            if (string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            // Verificar la contrasena protegida.
            bool validPassword =
                PasswordHelper.VerifyPassword(
                    password,
                    user.Password
                );

            if (!validPassword)
            {
                return false;
            }

            // Conservar el usuario autenticado.
            CurrentUser = user;

            return true;
        }

        // Cerrar sesion.
        public void Logout()
        {
            CurrentUser = null;
        }
    }
}