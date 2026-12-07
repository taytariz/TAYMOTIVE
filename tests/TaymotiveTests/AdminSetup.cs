using System;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class AdminSetup
    {
        public static void CreateTestAccount()
        {
            IUserRepository repository =
                new UserRepository();

            User? admin =
                repository.GetUserByUsername("admin");

            if (admin != null)
            {
                Console.WriteLine(
                    "La cuenta de prueba ya existe.");

                return;
            }

            Console.Write(
                "Contrasena ficticia para admin: ");

            string password =
                Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                Console.WriteLine(
                    "La contrasena debe tener al menos 8 caracteres.");

                return;
            }

            User newAdmin = new User(
                0,
                "Administrador",
                25,
                70,
                1.75,
                "admin",
                password,
                "Administracion del gimnasio"
            );

            newAdmin.Role = "Admin";
            newAdmin.IsActive = true;
            newAdmin.IsActivated = true;

            if (repository.AddUser(newAdmin))
            {
                Console.WriteLine(
                    "Cuenta de prueba creada correctamente.");
            }
            else
            {
                Console.WriteLine(
                    "No se pudo crear la cuenta.");
            }
        }
    }
}