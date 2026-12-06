using System;
using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public UserRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        // Obtener todos los usuarios.
        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, Name, Age, Weight, Height,
                       Username, Password, Goal, Role,
                       ActivationCodeHash,
                       ActivationCodeExpiration,
                       IsActivated, IsActive
                FROM Users
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using (MySqlDataReader reader =
                command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(MapUser(reader));
                }
            }

            foreach (User user in users)
            {
                LoadRoutines(connection, user);
            }

            return users;
        }

        // Buscar usuario por ID.
        public User? GetUserById(int id)
        {
            return GetUsers().Find(
                user => user.Id == id
            );
        }

        // Buscar usuario por nombre de usuario.
        public User? GetUserByUsername(string username)
        {
            return GetUsers().Find(
                user => string.Equals(
                    user.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        // Registrar usuario.
        public bool AddUser(User user)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Users
                (
                    Name, Age, Weight, Height,
                    Username, Password, Goal, Role,
                    ActivationCodeHash,
                    ActivationCodeExpiration,
                    IsActivated, IsActive
                )
                VALUES
                (
                    @Name, @Age, @Weight, @Height,
                    @Username, @Password, @Goal, @Role,
                    @ActivationCodeHash,
                    @ActivationCodeExpiration,
                    @IsActivated, @IsActive
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, user);

            try
            {
                bool result =
                    command.ExecuteNonQuery() > 0;

                if (result)
                {
                    user.Id = (int)command.LastInsertedId;
                }

                return result;
            }
            catch (MySqlException exception)
                when (exception.Number == 1062)
            {
                return false;
            }
        }

        // Actualizar usuario.
        public bool UpdateUser(User user)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Users
                SET Name = @Name,
                    Age = @Age,
                    Weight = @Weight,
                    Height = @Height,
                    Username = @Username,
                    Password = @Password,
                    Goal = @Goal,
                    Role = @Role,
                    ActivationCodeHash =
                        @ActivationCodeHash,
                    ActivationCodeExpiration =
                        @ActivationCodeExpiration,
                    IsActivated = @IsActivated,
                    IsActive = @IsActive
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, user);

            command.Parameters.AddWithValue(
                "@Id", user.Id
            );

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (MySqlException exception)
                when (exception.Number == 1062)
            {
                return false;
            }
        }

        // Eliminar usuario sin registros relacionados.
        public bool DeleteUser(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Users
                WHERE Id = @Id
                AND Role = 'User'";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id", id
            );

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (MySqlException exception)
                when (exception.Number == 1451)
            {
                return false;
            }
        }

        // Convertir un registro de MySQL en un usuario.
        private static User MapUser(
            MySqlDataReader reader)
        {
            int expirationIndex =
                reader.GetOrdinal(
                    "ActivationCodeExpiration"
                );

            return new User
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Age = reader.GetInt32("Age"),
                Weight = reader.GetDouble("Weight"),
                Height = reader.GetDouble("Height"),
                Username = reader.GetString("Username"),
                Password = reader.GetString("Password"),
                Goal = reader.GetString("Goal"),
                Role = reader.GetString("Role"),

                ActivationCodeHash =
                    reader.GetString(
                        "ActivationCodeHash"
                    ),

                ActivationCodeExpiration =
                    reader.IsDBNull(expirationIndex)
                        ? null
                        : reader.GetDateTime(
                            expirationIndex
                        ),

                IsActivated =
                    reader.GetBoolean("IsActivated"),

                IsActive =
                    reader.GetBoolean("IsActive")
            };
        }

        // Obtener las rutinas asignadas al usuario.
        private static void LoadRoutines(
            MySqlConnection connection,
            User user)
        {
            const string query = @"
                SELECT Id, Name, Description,
                       Duration, StartDate, EndDate,
                       TrainerId, Sets, Repetitions
                FROM Routines
                WHERE UserId = @UserId
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", user.Id
            );

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                int trainerIndex =
                    reader.GetOrdinal("TrainerId");

                int descriptionIndex =
                    reader.GetOrdinal("Description");

                Routine routine = new Routine
                {
                    Id = reader.GetInt32("Id"),

                    Name = reader.GetString("Name"),

                    Description =
                        reader.IsDBNull(descriptionIndex)
                            ? string.Empty
                            : reader.GetString(
                                descriptionIndex
                            ),

                    Duration =
                        reader.GetInt32("Duration"),

                    StartDate =
                        reader.GetDateTime("StartDate"),

                    EndDate =
                        reader.GetDateTime("EndDate"),

                    TrainerId =
                        reader.IsDBNull(trainerIndex)
                            ? 0
                            : reader.GetInt32(
                                trainerIndex
                            ),

                    Sets = reader.GetInt32("Sets"),

                    Repetitions =
                        reader.GetInt32("Repetitions")
                };

                user.Routines.Add(routine);
            }
        }

        // Agregar parametros de forma segura.
        private static void AddParameters(
            MySqlCommand command,
            User user)
        {
            command.Parameters.AddWithValue(
                "@Name", user.Name
            );

            command.Parameters.AddWithValue(
                "@Age", user.Age
            );

            command.Parameters.AddWithValue(
                "@Weight", user.Weight
            );

            command.Parameters.AddWithValue(
                "@Height", user.Height
            );

            command.Parameters.AddWithValue(
                "@Username", user.Username
            );

            command.Parameters.AddWithValue(
                "@Password", user.Password
            );

            command.Parameters.AddWithValue(
                "@Goal", user.Goal
            );

            command.Parameters.AddWithValue(
                "@Role", user.Role
            );

            command.Parameters.AddWithValue(
                "@ActivationCodeHash",
                user.ActivationCodeHash
            );

            command.Parameters.AddWithValue(
                "@ActivationCodeExpiration",
                (object?)user.ActivationCodeExpiration
                    ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@IsActivated", user.IsActivated
            );

            command.Parameters.AddWithValue(
                "@IsActive", user.IsActive
            );
        }
    }
}