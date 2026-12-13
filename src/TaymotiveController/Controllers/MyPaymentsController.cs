
using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class MyPaymentsController
    {
        private readonly IMonthlyPaymentRepository
            paymentRepository;

        private readonly IUserRepository
            userRepository;

        public MyPaymentsController(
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

        public List<MonthlyPayment> GetMyPayments(
            int userId)
        {
            EnsureAuthorizedUser(userId);

            return paymentRepository
                .GetPaymentsByUser(userId)
                .Where(payment =>
                    payment.UserId == userId
                )
                .OrderByDescending(
                    payment => payment.BillingMonth
                )
                .ThenByDescending(
                    payment => payment.Id
                )
                .ToList();
        }

        public Invoice? GetMyInvoice(
            int userId,
            int paymentId)
        {
            User user = EnsureAuthorizedUser(userId);

            if (paymentId <= 0)
            {
                return null;
            }

            MonthlyPayment? payment =
                paymentRepository.GetPaymentById(
                    paymentId
                );

            if (payment == null ||
                payment.UserId != userId ||
                !payment.IsPaid ||
                !payment.PaymentDate.HasValue)
            {
                return null;
            }

            return new Invoice
            {
                PaymentId = payment.Id,

                UserId = user.Id,

                CustomerName = user.Name,

                Username = user.Username,

                Amount = payment.Amount,

                BillingMonth = payment.BillingMonth,

                DueDate = payment.DueDate,

                PaymentDate = payment.PaymentDate.Value
            };
        }

        private User EnsureAuthorizedUser(int userId)
        {
            User? user = userId > 0
                ? userRepository.GetUserById(userId)
                : null;

            if (user == null ||
                !user.IsActive ||
                user.Role != "User" ||
                user.IsAdmin ||
                user.IsPaymentAdmin)
            {
                throw new UnauthorizedAccessException(
                    "Usuario no autorizado."
                );
            }

            return user;
        }
    }
}
