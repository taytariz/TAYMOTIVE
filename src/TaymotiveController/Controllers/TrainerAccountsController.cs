
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MySqlConnector;
using TaymotiveController.Data;

namespace TaymotiveController.Controllers
{
    public class TrainerAccountsController
    {
        private readonly DatabaseConnection database;
        private readonly IUserRepository users;

        public TrainerAccountsController(
            DatabaseConnection database,
            IUserRepository users)
        {
            this.database = database
                ?? throw new ArgumentNullException(nameof(database));

            this.users = users
                ?? throw new ArgumentNullException(nameof(users));
        }

        private bool IsAdministrator(int administratorId)
        {
            var administrator = users.GetUserById(administratorId);

            return administrator != null &&
                   administrator.IsActive &&
                   administrator.IsAdmin;
        }

        private static bool ValidCredentials(
            string username,
            string password)
        {
            return !string.IsNullOrWhiteSpace(username) &&
                   username.Length >= 4 &&
                   username.Length <= 100 &&
                   Regex.IsMatch(
                       username,
                       @"^[a-zA-Z0-9_.-]+$",
                       RegexOptions.None,
                       TimeSpan.FromSeconds(1)) &&
                   !username.Equals(
                       "admin",
                       StringComparison.OrdinalIgnoreCase) &&
                   !string.IsNullOrWhiteSpace(password) &&
                   password.Length >= 8 &&
                   password.Length <= 100;
        }

        public int GetTrainerId(int userId)
        {
            var user = users.GetUserById(userId);

            if (user == null ||
                !user.IsActive ||
                user.Role != "Trainer")
            {
                return 0;
            }

            using var connection = database.GetConnection();

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT TrainerId
                FROM TrainerAccounts
                WHERE UserId = @UserId";

            command.Parameters.AddWithValue(
                "@UserId", userId);

            object? result = command.ExecuteScalar();

            return result == null
                ? 0
                : Convert.ToInt32(result);
        }

        public Dictionary<int, string> GetAccounts(
            int administratorId)
        {
            if (!IsAdministrator(administratorId))
            {
                throw new UnauthorizedAccessException();
            }

            var accounts = new Dictionary<int, string>();

            using var connection = database.GetConnection();

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT ta.TrainerId, u.Username
                FROM TrainerAccounts ta
                INNER JOIN Users u
                    ON ta.UserId = u.Id
                WHERE u.Role = 'Trainer'";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                accounts[reader.GetInt32(0)] =
                    reader.GetString(1);
            }

            return accounts;
        }

        public bool RegisterTrainerWithAccount(
            int administratorId,
            string name,
            int age,
            double weight,
            double height,
            string specialty,
            bool isPersonalTrainer,
            string username,
            string password)
        {
            if (!IsAdministrator(administratorId))
            {
                return false;
            }

            username = username.Trim().ToLowerInvariant();

            if (!ValidCredentials(username, password) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(specialty) ||
                name.Length > 150 ||
                specialty.Length > 100 ||
                age <= 0 ||
                !double.IsFinite(weight) ||
                !double.IsFinite(height) ||
                weight <= 0 ||
                height <= 0)
            {
                return false;
            }

            using var connection = database.GetConnection();

            connection.Open();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                using var command = connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Trainers
                    (
                        Name, Age, Weight, Height,
                        Specialty, IsPersonalTrainer
                    )
                    VALUES
                    (
                        @Name, @Age, @Weight, @Height,
                        @Specialty, @IsPersonalTrainer
                    )";

                command.Parameters.AddWithValue(
                    "@Name", name.Trim());

                command.Parameters.AddWithValue(
                    "@Age", age);

                command.Parameters.AddWithValue(
                    "@Weight", weight);

                command.Parameters.AddWithValue(
                    "@Height", height);

                command.Parameters.AddWithValue(
                    "@Specialty", specialty.Trim());

                command.Parameters.AddWithValue(
                    "@IsPersonalTrainer", isPersonalTrainer);

                if (command.ExecuteNonQuery() != 1)
                {
                    transaction.Rollback();

                    return false;
                }

                int trainerId =
                    Convert.ToInt32(command.LastInsertedId);

                if (!InsertAccount(
                    connection,
                    transaction,
                    trainerId,
                    username,
                    password))
                {
                    transaction.Rollback();

                    return false;
                }

                transaction.Commit();

                return true;
            }
            catch (MySqlException ex)
                when (ex.Number == 1062 ||
                      ex.Number == 1452)
            {
                transaction.Rollback();

                return false;
            }
        }

        public bool CreateAccount(
            int administratorId,
            int trainerId,
            string username,
            string password)
        {
            if (!IsAdministrator(administratorId))
            {
                return false;
            }

            username = username.Trim().ToLowerInvariant();

            if (trainerId <= 0 ||
                !ValidCredentials(username, password))
            {
                return false;
            }

            using var connection = database.GetConnection();

            connection.Open();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                if (!InsertAccount(
                    connection,
                    transaction,
                    trainerId,
                    username,
                    password))
                {
                    transaction.Rollback();

                    return false;
                }

                transaction.Commit();

                return true;
            }
            catch (MySqlException ex)
                when (ex.Number == 1062 ||
                      ex.Number == 1452)
            {
                transaction.Rollback();

                return false;
            }
        }

        private static bool InsertAccount(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int trainerId,
            string username,
            string password)
        {
            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = @"
                INSERT INTO Users
                (
                    Name, Age, Weight, Height,
                    Username, Password, Goal,
                    Role, ActivationCodeHash,
                    ActivationCodeExpiration,
                    IsActivated, IsActive
                )
                SELECT
                    Name, Age, Weight, Height,
                    @Username, @Password, '',
                    'Trainer', '', NULL,
                    TRUE, TRUE
                FROM Trainers
                WHERE Id = @TrainerId";

            command.Parameters.AddWithValue(
                "@Username", username);

            command.Parameters.AddWithValue(
                "@Password", password);

            command.Parameters.AddWithValue(
                "@TrainerId", trainerId);

            if (command.ExecuteNonQuery() != 1)
            {
                return false;
            }

            long userId = command.LastInsertedId;

            using var relation = connection.CreateCommand();

            relation.Transaction = transaction;

            relation.CommandText = @"
                INSERT INTO TrainerAccounts
                (UserId, TrainerId)
                VALUES (@UserId, @TrainerId)";

            relation.Parameters.AddWithValue(
                "@UserId", userId);

            relation.Parameters.AddWithValue(
                "@TrainerId", trainerId);

            return relation.ExecuteNonQuery() == 1;
        }
    }
}
