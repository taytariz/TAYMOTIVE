
using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class MonthlyPaymentsController
    {
        private readonly IMonthlyPaymentRepository paymentRepository;

        private readonly IUserRepository userRepository;

        public MonthlyPaymentsController(
            IMonthlyPaymentRepository paymentRepository,
            IUserRepository userRepository)
        {
            this.paymentRepository =
                paymentRepository
                ?? throw new ArgumentNullException(
                    nameof(paymentRepository)
                );

            this.userRepository =
                userRepository
                ?? throw new ArgumentNullException(
                    nameof(userRepository)
                );
        }

        public List<MonthlyPayment> GetPayments(
            int administratorId)
        {
            EnsureAuthorized(administratorId);

            return paymentRepository
                .GetPayments()
                .OrderByDescending(
                    payment => payment.BillingMonth
                )
                .ThenByDescending(
                    payment => payment.Id
                )
                .ToList();
        }

        public MonthlyPayment? GetPaymentById(
            int administratorId,
            int paymentId)
        {
            EnsureAuthorized(administratorId);

            if (paymentId <= 0)
            {
                return null;
            }

            return paymentRepository.GetPaymentById(
                paymentId
            );
        }

        public List<User> GetManagedUsers(
            int administratorId)
        {
            EnsureAuthorized(administratorId);

            return userRepository
                .GetUsers()
                .Where(IsNormalUser)
                .Select(user => new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Username = user.Username,
                    Role = user.Role,
                    IsActive = user.IsActive
                })
                .OrderBy(user => user.Name)
                .ThenBy(user => user.Id)
                .ToList();
        }

        public bool RegisterMonthlyPayment(
            int administratorId,
            int userId,
            decimal amount,
            DateTime billingMonth,
            DateTime dueDate)
        {
            EnsureAuthorized(administratorId);

            ValidatePayment(
                amount,
                billingMonth,
                dueDate
            );

            if (userId <= 0)
            {
                return false;
            }

            User? user =
                userRepository.GetUserById(userId);

            if (user == null ||
                !IsNormalUser(user) ||
                !user.IsActive)
            {
                return false;
            }

            DateTime normalizedMonth = new DateTime(
                billingMonth.Year,
                billingMonth.Month,
                1,
                0,
                0,
                0,
                DateTimeKind.Unspecified
            );

            bool alreadyExists = paymentRepository
                .GetPaymentsByUser(userId)
                .Any(payment =>
                    payment.BillingMonth.Date ==
                    normalizedMonth
                );

            if (alreadyExists)
            {
                return false;
            }

            MonthlyPayment payment = new(
                0,
                userId,
                amount,
                normalizedMonth,
                dueDate
            );

            return paymentRepository.AddPayment(payment);
        }

        public (int Created, int Skipped)
            GenerateMonthlyPayments(
                int administratorId,
                decimal amount,
                DateTime billingMonth,
                DateTime dueDate)
        {
            EnsureAuthorized(administratorId);

            ValidatePayment(
                amount,
                billingMonth,
                dueDate
            );

            List<User> activeUsers =
                userRepository
                    .GetUsers()
                    .Where(user =>
                        IsNormalUser(user) &&
                        user.IsActive
                    )
                    .ToList();

            int created = 0;

            int skipped = 0;

            foreach (User user in activeUsers)
            {
                bool registered =
                    RegisterMonthlyPayment(
                        administratorId,
                        user.Id,
                        amount,
                        billingMonth,
                        dueDate
                    );

                if (registered)
                {
                    created++;
                }
                else
                {
                    skipped++;
                }
            }

            return (created, skipped);
        }

        public bool RegisterPayment(
            int administratorId,
            int paymentId,
            DateTime paymentDate)
        {
            EnsureAuthorized(administratorId);

            if (paymentId <= 0)
            {
                return false;
            }

            if (paymentDate == default)
            {
                throw new ArgumentException(
                    "Debes indicar la fecha del pago."
                );
            }

            if (paymentDate.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "La fecha del pago no puede ser futura."
                );
            }

            MonthlyPayment? payment =
                paymentRepository.GetPaymentById(
                    paymentId
                );

            if (payment == null ||
                payment.IsPaid ||
                payment.PaymentDate.HasValue)
            {
                return false;
            }

            User? user =
                userRepository.GetUserById(
                    payment.UserId
                );

            if (user == null ||
                !IsNormalUser(user))
            {
                return false;
            }

            return paymentRepository.RegisterPayment(
                paymentId,
                paymentDate.Date
            );
        }

        private void EnsureAuthorized(
            int administratorId)
        {
            User? administrator =
                administratorId > 0
                    ? userRepository.GetUserById(
                        administratorId
                    )
                    : null;

            if (administrator == null ||
                !administrator.IsActive ||
                !administrator.IsPaymentAdmin)
            {
                throw new UnauthorizedAccessException(
                    "Operación exclusiva del administrador de pagos."
                );
            }
        }

        private static bool IsNormalUser(User user)
        {
            return user.Role == "User" &&
                   !user.IsAdmin &&
                   !user.IsPaymentAdmin &&
                   !string.Equals(
                       user.Username,
                       "admin",
                       StringComparison.OrdinalIgnoreCase
                   );
        }

        private static void ValidatePayment(
            decimal amount,
            DateTime billingMonth,
            DateTime dueDate)
        {
            if (amount <= 0 ||
                amount > 99999999.99m ||
                decimal.Round(amount, 2) != amount)
            {
                throw new ArgumentException(
                    "Ingresa un monto válido, mayor que cero " +
                    "y con un máximo de dos decimales."
                );
            }

            if (billingMonth == default ||
                dueDate == default)
            {
                throw new ArgumentException(
                    "Debes indicar las fechas de cobro y vencimiento."
                );
            }

            DateTime firstDay = new DateTime(
                billingMonth.Year,
                billingMonth.Month,
                1,
                0,
                0,
                0,
                DateTimeKind.Unspecified
            );

            if (dueDate.Date < firstDay)
            {
                throw new ArgumentException(
                    "El vencimiento no puede ser anterior " +
                    "al mes de cobro."
                );
            }
        }
    }
}
