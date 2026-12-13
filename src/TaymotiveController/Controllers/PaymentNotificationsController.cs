
using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class PaymentNotificationsController
    {
        public const int ReminderDays = 5;

        private readonly IMonthlyPaymentRepository
            paymentRepository;

        private readonly IUserRepository
            userRepository;

        public PaymentNotificationsController(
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

        public List<PaymentNotification>
            GetAdministratorNotifications(
                int administratorId)
        {
            EnsurePaymentAdministrator(
                administratorId
            );

            DateTime today = DateTime.Today;

            Dictionary<int, User> users =
                userRepository
                    .GetUsers()
                    .Where(IsNormalUser)
                    .ToDictionary(user => user.Id);

            List<PaymentNotification> notifications =
                new();

            foreach (MonthlyPayment payment
                in paymentRepository.GetPayments())
            {
                if (!ShouldNotify(payment, today))
                {
                    continue;
                }

                if (!users.TryGetValue(
                    payment.UserId,
                    out User? user))
                {
                    continue;
                }

                notifications.Add(
                    CreateNotification(
                        payment,
                        user,
                        today
                    )
                );
            }

            return notifications
                .OrderBy(
                    notification => notification.DueDate
                )
                .ThenBy(
                    notification => notification.PaymentId
                )
                .ToList();
        }

        public List<PaymentNotification>
            GetUserNotifications(int userId)
        {
            User? user = userId > 0
                ? userRepository.GetUserById(userId)
                : null;

            if (user == null ||
                !user.IsActive ||
                !IsNormalUser(user))
            {
                throw new UnauthorizedAccessException(
                    "Usuario no autorizado."
                );
            }

            DateTime today = DateTime.Today;

            return paymentRepository
                .GetPaymentsByUser(userId)
                .Where(payment =>
                    payment.UserId == userId &&
                    ShouldNotify(payment, today)
                )
                .Select(payment =>
                    CreateNotification(
                        payment,
                        user,
                        today
                    )
                )
                .OrderBy(
                    notification => notification.DueDate
                )
                .ThenBy(
                    notification => notification.PaymentId
                )
                .ToList();
        }

        public static bool ShouldNotify(
            MonthlyPayment payment,
            DateTime referenceDate)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (payment.IsPaid ||
                payment.PaymentDate.HasValue ||
                payment.DueDate == default)
            {
                return false;
            }

            int daysRemaining =
                (
                    payment.DueDate.Date -
                    referenceDate.Date
                ).Days;

            return daysRemaining <= ReminderDays;
        }

        private static PaymentNotification
            CreateNotification(
                MonthlyPayment payment,
                User user,
                DateTime referenceDate)
        {
            int daysRemaining =
                (
                    payment.DueDate.Date -
                    referenceDate.Date
                ).Days;

            DateTime notificationDate =
                payment.DueDate.Date.AddDays(
                    -ReminderDays
                );

            return new PaymentNotification
            {
                PaymentId = payment.Id,

                UserId = payment.UserId,

                CustomerName = user.Name,

                Username = user.Username,

                Amount = payment.Amount,

                BillingMonth = payment.BillingMonth,

                DueDate = payment.DueDate,

                NotificationDate = notificationDate,

                DaysRemaining = daysRemaining
            };
        }

        private void EnsurePaymentAdministrator(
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
    }
}
