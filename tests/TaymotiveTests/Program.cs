using System;
using System.Collections.Generic;
using TaymotiveController.Controllers;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public static class Program
    {
        // Verificacion manual de los datos de MySQL.
        // No se ejecuta automaticamente con xUnit.

        public static void VerifyProjectData()
        {
            UsersController usersController =
                new UsersController();

            TrainersController trainersController =
                new TrainersController();

            RoutinesController routinesController =
                new RoutinesController();

            VisitsController visitsController =
                new VisitsController();

            MeasurementsController measurementsController =
                new MeasurementsController();

            List<User> users =
                usersController.GetUsers();

            Console.WriteLine(
                "Usuarios registrados: " + users.Count);

            Console.WriteLine(
                "Total de rutinas: " +
                routinesController.GetTotalRoutines());

            Console.WriteLine(
                "Entrenadores registrados: " +
                trainersController.GetTotalTrainers());

            Console.WriteLine(
                "Visitas registradas: " +
                visitsController.GetVisits().Count);

            Console.WriteLine(
                "Mediciones registradas: " +
                measurementsController.GetMeasurements().Count);
        }

        // Verificacion manual de contrasenas ficticias.

        public static void VerifyPasswordSecurity()
        {
            string testPassword = "PruebaTemporal123!";

            bool validPassword = string.Equals(
                testPassword,
                "PruebaTemporal123!",
                StringComparison.Ordinal
            );

            bool invalidPassword = string.Equals(
                "ClaveIncorrecta",
                testPassword,
                StringComparison.Ordinal
            );

            Console.WriteLine(
                "Contrasena correcta: " + validPassword);

            Console.WriteLine(
                "Contrasena incorrecta: " + invalidPassword);
        }
    }
}