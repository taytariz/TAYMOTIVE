using System;
using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class RoutineRepository : IRoutineRepository
    {
        private readonly DatabaseConnection databaseConnection;

        private const string SelectRoutines = @"
            SELECT Id, Name, Description, Duration,
                   StartDate, EndDate, TrainerId,
                   Sets, Repetitions
            FROM Routines";

        public RoutineRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<Routine> GetRoutines()
        {
            return ReadRoutines(
                SelectRoutines + " ORDER BY Id"
            );
        }

        public List<Routine> GetRoutinesByUser(int userId)
        {
            return ReadRoutines(
                SelectRoutines +
                " WHERE UserId = @Id ORDER BY Id",
                userId
            );
        }

        public List<Routine> GetRoutinesByTrainer(int trainerId)
        {
            return ReadRoutines(
                SelectRoutines +
                " WHERE TrainerId = @Id ORDER BY EndDate",
                trainerId
            );
        }

        public Routine? GetRoutineById(int routineId)
        {
            List<Routine> routines = ReadRoutines(
                SelectRoutines + " WHERE Id = @Id",
                routineId
            );

            return routines.Count > 0
                ? routines[0]
                : null;
        }

        public bool AddRoutine(int userId, Routine routine)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Routines
                (
                    UserId,
                    TrainerId,
                    Name,
                    Description,
                    Duration,
                    StartDate,
                    EndDate,
                    Sets,
                    Repetitions
                )
                VALUES
                (
                    @UserId,
                    @TrainerId,
                    @Name,
                    @Description,
                    @Duration,
                    @StartDate,
                    @EndDate,
                    @Sets,
                    @Repetitions
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            command.Parameters.AddWithValue(
                "@TrainerId",
                routine.TrainerId > 0
                    ? (object)routine.TrainerId
                    : DBNull.Value
            );

            AddRoutineParameters(command, routine);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    routine.Id =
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

        public bool UpdateRoutine(Routine routine)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Routines
                SET Name = @Name,
                    Description = @Description,
                    Duration = @Duration,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    Sets = @Sets,
                    Repetitions = @Repetitions
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                routine.Id
            );

            AddRoutineParameters(command, routine);

            return command.ExecuteNonQuery() > 0;
        }

        public bool DeleteRoutine(int routineId)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Routines
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                routineId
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

        public bool AssignTrainerToRoutine(
            int routineId,
            int trainerId)
        {
            if (routineId <= 0 || trainerId <= 0)
            {
                return false;
            }

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Routines
                SET TrainerId = @TrainerId
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                routineId
            );

            command.Parameters.AddWithValue(
                "@TrainerId",
                trainerId
            );

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (MySqlException exception)
                when (exception.Number == 1452)
            {
                return false;
            }
        }

        private List<Routine> ReadRoutines(
            string query,
            int? id = null)
        {
            List<Routine> routines =
                new List<Routine>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            if (id.HasValue)
            {
                command.Parameters.AddWithValue(
                    "@Id",
                    id.Value
                );
            }

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                routines.Add(MapRoutine(reader));
            }

            return routines;
        }

        private static Routine MapRoutine(
            MySqlDataReader reader)
        {
            int descriptionIndex =
                reader.GetOrdinal("Description");

            int trainerIndex =
                reader.GetOrdinal("TrainerId");

            return new Routine
            {
                Id = reader.GetInt32("Id"),

                Name = reader.GetString("Name"),

                Description =
                    reader.IsDBNull(descriptionIndex)
                        ? string.Empty
                        : reader.GetString("Description"),

                Duration =
                    reader.GetInt32("Duration"),

                StartDate =
                    reader.GetDateTime("StartDate"),

                EndDate =
                    reader.GetDateTime("EndDate"),

                TrainerId =
                    reader.IsDBNull(trainerIndex)
                        ? 0
                        : reader.GetInt32("TrainerId"),

                Sets =
                    reader.GetInt32("Sets"),

                Repetitions =
                    reader.GetInt32("Repetitions")
            };
        }

        private static void AddRoutineParameters(
            MySqlCommand command,
            Routine routine)
        {
            command.Parameters.AddWithValue(
                "@Name",
                routine.Name
            );

            command.Parameters.AddWithValue(
                "@Description",
                routine.Description
            );

            command.Parameters.AddWithValue(
                "@Duration",
                routine.Duration
            );

            command.Parameters.AddWithValue(
                "@StartDate",
                routine.StartDate
            );

            command.Parameters.AddWithValue(
                "@EndDate",
                routine.EndDate
            );

            command.Parameters.AddWithValue(
                "@Sets",
                routine.Sets
            );

            command.Parameters.AddWithValue(
                "@Repetitions",
                routine.Repetitions
            );
        }
    }
}