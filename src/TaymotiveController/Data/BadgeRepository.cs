using System;
using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class BadgeRepository : IBadgeRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public BadgeRepository()
        {
            databaseConnection = new DatabaseConnection();
        }

        public List<Badge> GetBadges()
        {
            List<Badge> badges = new List<Badge>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, Name,
                       Description, BadgeType, AwardedDate
                FROM Badges
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                badges.Add(MapBadge(reader));
            }

            return badges;
        }

        public List<Badge> GetBadgesByUser(int userId)
        {
            List<Badge> badges = new List<Badge>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, Name,
                       Description, BadgeType, AwardedDate
                FROM Badges
                WHERE UserId = @UserId
                ORDER BY AwardedDate DESC, Id DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            using MySqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                badges.Add(MapBadge(reader));
            }

            return badges;
        }

        public Badge? GetBadgeById(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, UserId, Name,
                       Description, BadgeType, AwardedDate
                FROM Badges
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader =
                command.ExecuteReader();

            return reader.Read()
                ? MapBadge(reader)
                : null;
        }

        public bool HasBadge(int userId, string badgeName)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT COUNT(*)
                FROM Badges
                WHERE UserId = @UserId
                  AND Name COLLATE utf8mb4_0900_as_ci
                      = @Name";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", userId);

            command.Parameters.AddWithValue(
                "@Name", badgeName);

            return Convert.ToInt32(
                command.ExecuteScalar()) > 0;
        }

        public bool AddBadge(Badge badge)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Badges
                (
                    UserId,
                    Name,
                    Description,
                    BadgeType,
                    AwardedDate
                )
                VALUES
                (
                    @UserId,
                    @Name,
                    @Description,
                    @BadgeType,
                    @AwardedDate
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId", badge.UserId);

            command.Parameters.AddWithValue(
                "@Name", badge.Name);

            command.Parameters.AddWithValue(
                "@Description", badge.Description);

            command.Parameters.AddWithValue(
                "@BadgeType", badge.BadgeType);

            command.Parameters.AddWithValue(
                "@AwardedDate", badge.AwardedDate);

            try
            {
                bool inserted =
                    command.ExecuteNonQuery() > 0;

                if (inserted)
                {
                    badge.Id =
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

        public bool DeleteBadge(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Badges
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        private static Badge MapBadge(
            MySqlDataReader reader)
        {
            return new Badge
            {
                Id = reader.GetInt32("Id"),

                UserId = reader.GetInt32("UserId"),

                Name = reader.GetString("Name"),

                Description = reader.IsDBNull(
                    reader.GetOrdinal("Description"))
                    ? string.Empty
                    : reader.GetString("Description"),

                BadgeType = reader.GetString("BadgeType"),

                AwardedDate =
                    reader.GetDateTime("AwardedDate")
            };
        }
    }
}