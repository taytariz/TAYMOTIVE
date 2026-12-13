
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class PublicRegistrationController
    {
        private readonly UsersController usersController;

        public PublicRegistrationController(
            UsersController usersController)
        {
            this.usersController = usersController
                ?? throw new ArgumentNullException(
                    nameof(usersController));
        }

        public bool Register(
            RegistrationRequest request,
            out string message)
        {
            if (request == null)
            {
                message = "La información es obligatoria.";
                return false;
            }

            request.Name = request.Name.Trim();

            request.Username = request.Username
                .Trim()
                .ToLowerInvariant();

            request.Goal = request.Goal.Trim();

            var validationResults =
                new List<ValidationResult>();

            var validationContext =
                new ValidationContext(request);

            bool isValid = Validator.TryValidateObject(
                request,
                validationContext,
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                message = string.Join(
                    " ",
                    validationResults.Select(
                        result => result.ErrorMessage));

                return false;
            }

            if (!double.IsFinite(request.Weight) ||
                !double.IsFinite(request.Height))
            {
                message = "Las mediciones no son válidas.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                message = "La contraseña no es válida.";
                return false;
            }

            if (IsReservedUsername(request.Username))
            {
                message = "El nombre de usuario no está disponible.";
                return false;
            }

            bool usernameExists = usersController
                .GetUsers()
                .Any(user => string.Equals(
                    user.Username,
                    request.Username,
                    StringComparison.OrdinalIgnoreCase));

            if (usernameExists)
            {
                message = "El nombre de usuario ya está registrado.";
                return false;
            }

            bool registered = usersController.RegisterUser(
                request.Name,
                request.Age,
                request.Weight,
                request.Height,
                request.Username,
                request.Password,
                request.Goal);

            if (!registered)
            {
                message = "No fue posible registrar la cuenta.";
                return false;
            }

            message = "Tu cuenta fue creada correctamente.";

            return true;
        }

        private static bool IsReservedUsername(
            string username)
        {
            return username.Equals(
                       "admin",
                       StringComparison.OrdinalIgnoreCase)

                || username.Equals(
                       "administrator",
                       StringComparison.OrdinalIgnoreCase)

                || username.Equals(
                       "administrador",
                       StringComparison.OrdinalIgnoreCase)

                || username.Equals(
                       "root",
                       StringComparison.OrdinalIgnoreCase)

                || username.Equals(
                       "paymentadmin",
                       StringComparison.OrdinalIgnoreCase)

                || username.Equals(
                       "trainer",
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
