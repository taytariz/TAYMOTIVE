using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class RoutineProgressRepository
        : IRoutineProgressRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public RoutineProgressRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<RoutineProgress> GetProgress()
        {
            List<RoutineProgress> records =
                new List<RoutineProgress>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, RoutineId,
                       ExerciseName, Weight, ProgressDate
                FROM RoutineProgress
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(MapProgress(reader));
            }

            return records;
        }

        public List<RoutineProgress> GetProgressByUser(
            int userId)
        {
            List<RoutineProgress> records =
                new List<RoutineProgress>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, RoutineId,
                       ExerciseName, Weight, ProgressDate
                FROM RoutineProgress
                WHERE UserId = @UserId
                ORDER BY ProgressDate DESC, Id DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(MapProgress(reader));
            }

            return records;
        }

        public List<RoutineProgress> GetProgressByRoutine(
            int userId,
            int routineId)
        {
            List<RoutineProgress> records =
                new List<RoutineProgress>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, RoutineId,
                       ExerciseName, Weight, ProgressDate
                FROM RoutineProgress
                WHERE UserId = @UserId
                  AND RoutineId = @RoutineId
                ORDER BY ProgressDate, Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            command.Parameters.AddWithValue(
                "@RoutineId", routineId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(MapProgress(reader));
            }

            return records;
        }

        public bool AddProgress(RoutineProgress progress)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO RoutineProgress
                (
                    UserId,
                    RoutineId,
                    ExerciseName,
                    Weight,
                    ProgressDate
                )
                VALUES
                (
                    @UserId,
                    @RoutineId,
                    @ExerciseName,
                    @Weight,
                    @ProgressDate
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", progress.UserId);

            command.Parameters.AddWithValue(
                "@RoutineId", progress.RoutineId);

            command.Parameters.AddWithValue(
                "@ExerciseName", progress.ExerciseName);

            command.Parameters.AddWithValue(
                "@Weight", progress.Weight);

            command.Parameters.AddWithValue(
                "@ProgressDate", progress.ProgressDate);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    progress.Id =
                        (int)command.LastInsertedId;
                }

                return inserted;
            }
            catch (MySqlException exception)
                when (exception.Number == 1452)
            {
                return false;
            }
        }

        public bool DeleteProgress(
            int progressId,
            int userId)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM RoutineProgress
                WHERE Id = @Id
                  AND UserId = @UserId";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id", progressId);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            return command.ExecuteNonQuery() > 0;
        }

        private static RoutineProgress MapProgress(
            MySqlDataReader reader)
        {
            return new RoutineProgress
            {
                Id = reader.GetInt32("Id"),

                UserId = reader.GetInt32("UserId"),

                RoutineId = reader.GetInt32("RoutineId"),

                ExerciseName =
                    reader.GetString("ExerciseName"),

                Weight = reader.GetDouble("Weight"),

                ProgressDate =
                    reader.GetDateTime("ProgressDate")
            };
        }
    }
}