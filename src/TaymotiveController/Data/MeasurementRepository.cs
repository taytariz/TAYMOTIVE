using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class MeasurementRepository : IMeasurementRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public MeasurementRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<Measurement> GetMeasurements()
        {
            List<Measurement> measurements =
                new List<Measurement>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, MeasurementDate,
                       Weight, Height, BMI
                FROM Measurements
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                measurements.Add(MapMeasurement(reader));
            }

            return measurements;
        }

        public List<Measurement> GetMeasurementsByUser(
            int userId)
        {
            List<Measurement> measurements =
                new List<Measurement>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, MeasurementDate,
                       Weight, Height, BMI
                FROM Measurements
                WHERE UserId = @UserId
                ORDER BY MeasurementDate DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                measurements.Add(MapMeasurement(reader));
            }

            return measurements;
        }

        public Measurement? GetMeasurementById(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, MeasurementDate,
                       Weight, Height, BMI
                FROM Measurements
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return MapMeasurement(reader);
            }

            return null;
        }

        public bool AddMeasurement(Measurement measurement)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Measurements
                (
                    UserId,
                    MeasurementDate,
                    Weight,
                    Height,
                    BMI
                )
                VALUES
                (
                    @UserId,
                    @MeasurementDate,
                    @Weight,
                    @Height,
                    @BMI
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, measurement);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    measurement.Id =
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

        public bool UpdateMeasurement(
            Measurement measurement)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Measurements
                SET UserId = @UserId,
                    MeasurementDate = @MeasurementDate,
                    Weight = @Weight,
                    Height = @Height,
                    BMI = @BMI
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id", measurement.Id);

            AddParameters(command, measurement);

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

        public bool DeleteMeasurement(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Measurements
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

        private static Measurement MapMeasurement(
            MySqlDataReader reader)
        {
            return new Measurement
            {
                Id = reader.GetInt32("Id"),

                UserId = reader.GetInt32("UserId"),

                MeasurementDate =
                    reader.GetDateTime("MeasurementDate"),

                Weight = reader.GetDouble("Weight"),

                Height = reader.GetDouble("Height"),

                BMI = reader.GetDouble("BMI")
            };
        }

        private static void AddParameters(
            MySqlCommand command,
            Measurement measurement)
        {
            command.Parameters.AddWithValue(
                "@UserId",
                measurement.UserId
            );

            command.Parameters.AddWithValue(
                "@MeasurementDate",
                measurement.MeasurementDate
            );

            command.Parameters.AddWithValue(
                "@Weight",
                measurement.Weight
            );

            command.Parameters.AddWithValue(
                "@Height",
                measurement.Height
            );

            command.Parameters.AddWithValue(
                "@BMI",
                measurement.BMI
            );
        }
    }
}
