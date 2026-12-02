using System;
using MySqlConnector;

namespace TaymotiveController.Data
{
    public class DatabaseConnection
    {
        private readonly string connectionString;

        public DatabaseConnection()
        {
            connectionString =
                Environment.GetEnvironmentVariable(
                    "TAYMOTIVE_DB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "La conexión a MySQL no está configurada.");
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            using MySqlConnection connection = GetConnection();

            connection.Open();

            return connection.State ==
                System.Data.ConnectionState.Open;
        }
    }
}