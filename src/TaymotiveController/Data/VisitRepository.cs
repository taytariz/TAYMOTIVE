using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class VisitRepository : IVisitRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public VisitRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<Visit> GetVisits()
        {
            List<Visit> visits = new List<Visit>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, VisitDate, ClassName
                FROM Visits
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                visits.Add(MapVisit(reader));
            }

            return visits;
        }

        public List<Visit> GetVisitsByUser(int userId)
        {
            List<Visit> visits = new List<Visit>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, VisitDate, ClassName
                FROM Visits
                WHERE UserId = @UserId
                ORDER BY VisitDate DESC, Id DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                visits.Add(MapVisit(reader));
            }

            return visits;
        }

        public Visit? GetVisitById(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, VisitDate, ClassName
                FROM Visits
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return MapVisit(reader);
            }

            return null;
        }

        public bool AddVisit(Visit visit)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Visits
                (
                    UserId,
                    VisitDate,
                    ClassName
                )
                VALUES
                (
                    @UserId,
                    @VisitDate,
                    @ClassName
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, visit);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    visit.Id =
                        (int)command.LastInsertedId;
                }

                return inserted;
            }
            catch (MySqlException exception)
                when (exception.Number == 1452 ||
                      exception.Number == 1062)
            {
                return false;
            }
        }

        public bool UpdateVisit(Visit visit)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Visits
                SET UserId = @UserId,
                    VisitDate = @VisitDate,
                    ClassName = @ClassName
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id", visit.Id);

            AddParameters(command, visit);

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (MySqlException exception)
                when (exception.Number == 1452 ||
                      exception.Number == 1062)
            {
                return false;
            }
        }

        public bool DeleteVisit(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Visits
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

        private static Visit MapVisit(
            MySqlDataReader reader)
        {
            return new Visit
            {
                Id = reader.GetInt32("Id"),

                UserId = reader.GetInt32("UserId"),

                VisitDate =
                    reader.GetDateTime("VisitDate"),

                ClassName =
                    reader.GetString("ClassName")
            };
        }

        private static void AddParameters(
            MySqlCommand command,
            Visit visit)
        {
            command.Parameters.AddWithValue(
                "@UserId",
                visit.UserId
            );

            command.Parameters.AddWithValue(
                "@VisitDate",
                visit.VisitDate
            );

            command.Parameters.AddWithValue(
                "@ClassName",
                visit.ClassName
            );
        }
    }
}
