using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FitnessGoalRepository
        : IFitnessGoalRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public FitnessGoalRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<FitnessGoal> GetGoals()
        {
            List<FitnessGoal> goals = new List<FitnessGoal>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, GoalType,
                       InitialValue, TargetValue,
                       CurrentValue, StartDate,
                       EndDate, IsCompleted
                FROM FitnessGoals
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                goals.Add(MapGoal(reader));
            }

            return goals;
        }

        public List<FitnessGoal> GetGoalsByUser(int userId)
        {
            List<FitnessGoal> goals = new List<FitnessGoal>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, GoalType,
                       InitialValue, TargetValue,
                       CurrentValue, StartDate,
                       EndDate, IsCompleted
                FROM FitnessGoals
                WHERE UserId = @UserId
                ORDER BY EndDate";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                goals.Add(MapGoal(reader));
            }

            return goals;
        }

        public FitnessGoal? GetGoalById(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, GoalType,
                       InitialValue, TargetValue,
                       CurrentValue, StartDate,
                       EndDate, IsCompleted
                FROM FitnessGoals
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader =
                command.ExecuteReader();

            return reader.Read()
                ? MapGoal(reader)
                : null;
        }

        public bool AddGoal(FitnessGoal goal)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO FitnessGoals
                (
                    UserId, GoalType,
                    InitialValue, TargetValue,
                    CurrentValue, StartDate,
                    EndDate, IsCompleted
                )
                VALUES
                (
                    @UserId, @GoalType,
                    @InitialValue, @TargetValue,
                    @CurrentValue, @StartDate,
                    @EndDate, @IsCompleted
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, goal);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    goal.Id = (int)command.LastInsertedId;
                }

                return inserted;
            }
            catch (MySqlException exception)
                when (exception.Number == 1452)
            {
                return false;
            }
        }

        public bool UpdateGoal(FitnessGoal goal)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE FitnessGoals
                SET UserId = @UserId,
                    GoalType = @GoalType,
                    InitialValue = @InitialValue,
                    TargetValue = @TargetValue,
                    CurrentValue = @CurrentValue,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    IsCompleted = @IsCompleted
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id", goal.Id);

            AddParameters(command, goal);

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

        public bool DeleteGoal(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM FitnessGoals
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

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

        private static FitnessGoal MapGoal(
            MySqlDataReader reader)
        {
            return new FitnessGoal
            {
                Id = reader.GetInt32("Id"),
                UserId = reader.GetInt32("UserId"),
                GoalType = reader.GetString("GoalType"),
                InitialValue = reader.GetDouble("InitialValue"),
                TargetValue = reader.GetDouble("TargetValue"),
                CurrentValue = reader.GetDouble("CurrentValue"),
                StartDate = reader.GetDateTime("StartDate"),
                EndDate = reader.GetDateTime("EndDate"),
                IsCompleted = reader.GetBoolean("IsCompleted")
            };
        }

        private static void AddParameters(
            MySqlCommand command,
            FitnessGoal goal)
        {
            command.Parameters.AddWithValue(
                "@UserId", goal.UserId);

            command.Parameters.AddWithValue(
                "@GoalType", goal.GoalType);

            command.Parameters.AddWithValue(
                "@InitialValue", goal.InitialValue);

            command.Parameters.AddWithValue(
                "@TargetValue", goal.TargetValue);

            command.Parameters.AddWithValue(
                "@CurrentValue", goal.CurrentValue);

            command.Parameters.AddWithValue(
                "@StartDate", goal.StartDate);

            command.Parameters.AddWithValue(
                "@EndDate", goal.EndDate);

            command.Parameters.AddWithValue(
                "@IsCompleted", goal.IsCompleted);
        }
    }
}