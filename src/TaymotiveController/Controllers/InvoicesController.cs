
using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class InvoicesController
    {
        private readonly MonthlyPaymentsController
            monthlyPaymentsController;

        public InvoicesController(
            MonthlyPaymentsController
                monthlyPaymentsController)
        {
            this.monthlyPaymentsController =
                monthlyPaymentsController
                ?? throw new ArgumentNullException(
                    nameof(monthlyPaymentsController)
                );
        }

        public List<Invoice> GetInvoices(
            int administratorId)
        {
            List<MonthlyPayment> payments =
                monthlyPaymentsController.GetPayments(
                    administratorId
                );

            Dictionary<int, User> users =
                monthlyPaymentsController
                    .GetManagedUsers(administratorId)
                    .ToDictionary(user => user.Id);

            List<Invoice> invoices = new();

            foreach (MonthlyPayment payment in payments)
            {
                if (!CanGenerateInvoice(payment))
                {
                    continue;
                }

                users.TryGetValue(
                    payment.UserId,
                    out User? user
                );

                invoices.Add(
                    CreateInvoice(payment, user)
                );
            }

            return invoices
                .OrderByDescending(
                    invoice => invoice.PaymentDate
                )
                .ThenByDescending(
                    invoice => invoice.PaymentId
                )
                .ToList();
        }

        public Invoice? GetInvoiceByPaymentId(
            int administratorId,
            int paymentId)
        {
            MonthlyPayment? payment =
                monthlyPaymentsController.GetPaymentById(
                    administratorId,
                    paymentId
                );

            if (payment == null ||
                !CanGenerateInvoice(payment))
            {
                return null;
            }

            User? user =
                monthlyPaymentsController
                    .GetManagedUsers(administratorId)
                    .FirstOrDefault(
                        item => item.Id == payment.UserId
                    );

            return CreateInvoice(payment, user);
        }

        private static bool CanGenerateInvoice(
            MonthlyPayment payment)
        {
            return payment.Id > 0 &&
                   payment.UserId > 0 &&
                   payment.Amount > 0 &&
                   payment.IsPaid &&
                   payment.PaymentDate.HasValue;
        }

        private static Invoice CreateInvoice(
            MonthlyPayment payment,
            User? user)
        {
            return new Invoice
            {
                PaymentId = payment.Id,

                UserId = payment.UserId,

                CustomerName = user?.Name
                    ?? $"Usuario #{payment.UserId}",

                Username = user?.Username
                    ?? string.Empty,

                Amount = payment.Amount,

                BillingMonth = payment.BillingMonth,

                DueDate = payment.DueDate,

                PaymentDate =
                    payment.PaymentDate.GetValueOrDefault()
            };
        }
    }
}
