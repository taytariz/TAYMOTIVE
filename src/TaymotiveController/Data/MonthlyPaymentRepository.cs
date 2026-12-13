
using System;
using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class MonthlyPaymentRepository
        : IMonthlyPaymentRepository
    {
        private readonly DatabaseConnection databaseConnection;

        private const string SelectPayments = @"
            SELECT
                Id,
                UserId,
                Amount,
                BillingMonth,
                DueDate,
                PaymentDate,
                IsPaid
            FROM MonthlyPayments";

        public MonthlyPaymentRepository(
            DatabaseConnection databaseConnection)
        {
            this.databaseConnection =
                databaseConnection
                ?? throw new ArgumentNullException(
                    nameof(databaseConnection)
                );
        }

        public List<MonthlyPayment> GetPayments()
        {
            return ReadPayments(
                SelectPayments +
                " ORDER BY BillingMonth DESC, Id DESC"
            );
        }

        public List<MonthlyPayment> GetPaymentsByUser(
            int userId)
        {
            if (userId <= 0)
            {
                return new List<MonthlyPayment>();
            }

            return ReadPayments(
                SelectPayments +
                @" WHERE UserId = @Id
                   ORDER BY BillingMonth DESC, Id DESC",
                userId
            );
        }

        public MonthlyPayment? GetPaymentById(
            int paymentId)
        {
            if (paymentId <= 0)
            {
                return null;
            }

            List<MonthlyPayment> payments =
                ReadPayments(
                    SelectPayments +
                    " WHERE Id = @Id",
                    paymentId
                );

            return payments.Count > 0
                ? payments[0]
                : null;
        }

        public bool AddPayment(
            MonthlyPayment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            const string query = @"
                INSERT INTO MonthlyPayments
                (
                    UserId,
                    Amount,
                    BillingMonth,
                    DueDate,
                    PaymentDate,
                    IsPaid
                )
                SELECT
                    Id,
                    @Amount,
                    @BillingMonth,
                    @DueDate,
                    NULL,
                    FALSE
                FROM Users
                WHERE Id = @UserId
                  AND Role = 'User'
                  AND IsActive = TRUE";

            using var connection =
                databaseConnection.GetConnection();

            connection.Open();

            using var command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                payment.UserId
            );

            command.Parameters.AddWithValue(
                "@Amount",
                payment.Amount
            );

            command.Parameters.AddWithValue(
                "@BillingMonth",
                payment.BillingMonth.Date
            );

            command.Parameters.AddWithValue(
                "@DueDate",
                payment.DueDate.Date
            );

            try
            {
                return command.ExecuteNonQuery() == 1;
            }
            catch (MySqlException ex)
                when (ex.Number == 1062)
            {
                return false;
            }
        }

        public bool RegisterPayment(
            int paymentId,
            DateTime paymentDate)
        {
            if (paymentId <= 0 ||
                paymentDate == default ||
                paymentDate.Date > DateTime.Today)
            {
                return false;
            }

            const string query = @"
                UPDATE MonthlyPayments
                SET
                    IsPaid = TRUE,
                    PaymentDate = @PaymentDate
                WHERE Id = @PaymentId
                  AND IsPaid = FALSE
                  AND PaymentDate IS NULL";

            using var connection =
                databaseConnection.GetConnection();

            connection.Open();

            using var command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@PaymentId",
                paymentId
            );

            command.Parameters.AddWithValue(
                "@PaymentDate",
                paymentDate.Date
            );

            return command.ExecuteNonQuery() == 1;
        }

        private List<MonthlyPayment> ReadPayments(
            string query,
            int? id = null)
        {
            List<MonthlyPayment> payments = new();

            using var connection =
                databaseConnection.GetConnection();

            connection.Open();

            using var command =
                new MySqlCommand(query, connection);

            if (id.HasValue)
            {
                command.Parameters.AddWithValue(
                    "@Id",
                    id.Value
                );
            }

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                payments.Add(MapPayment(reader));
            }

            return payments;
        }

        private static MonthlyPayment MapPayment(
            MySqlDataReader reader)
        {
            return new MonthlyPayment
            {
                Id = reader.GetInt32(
                    reader.GetOrdinal("Id")
                ),

                UserId = reader.GetInt32(
                    reader.GetOrdinal("UserId")
                ),

                Amount = reader.GetDecimal(
                    reader.GetOrdinal("Amount")
                ),

                BillingMonth = reader.GetDateTime(
                    reader.GetOrdinal("BillingMonth")
                ),

                DueDate = reader.GetDateTime(
                    reader.GetOrdinal("DueDate")
                ),

                PaymentDate = reader.IsDBNull(
                    reader.GetOrdinal("PaymentDate")
                )
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("PaymentDate")
                    ),

                IsPaid = reader.GetBoolean(
                    reader.GetOrdinal("IsPaid")
                )
            };
        }
    }
}
