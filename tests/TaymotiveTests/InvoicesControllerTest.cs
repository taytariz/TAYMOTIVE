
using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class InvoicesControllerTest
    {
        private readonly Mock<IMonthlyPaymentRepository> payments;
        private readonly Mock<IUserRepository> users;
        private readonly InvoicesController controller;

        public InvoicesControllerTest()
        {
            payments = new Mock<IMonthlyPaymentRepository>();
            users = new Mock<IUserRepository>();

            var monthlyController =
                new MonthlyPaymentsController(
                    payments.Object,
                    users.Object);

            controller = new InvoicesController(
                monthlyController);

            users.Setup(item => item.GetUserById(1))
                .Returns(new User
                {
                    Id = 1,
                    Role = "PaymentAdmin",
                    IsActive = true
                });

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    new User
                    {
                        Id = 2,
                        Name = "Usuario de prueba",
                        Username = "usuario02",
                        Role = "User",
                        IsActive = true
                    }
                });

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>());
        }

        private static MonthlyPayment CreatePayment(
            int id,
            int userId = 2,
            bool paid = true)
        {
            var payment = new MonthlyPayment(
                id,
                userId,
                15000m,
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 15));

            payment.IsPaid = paid;

            payment.PaymentDate = paid
                ? new DateTime(2026, 12, 10)
                : null;

            return payment;
        }

        [Fact]
        public void Constructor_NullController_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new InvoicesController(null!));
        }

        [Fact]
        public void GetInvoices_ReturnsOnlyValidPaidPayments()
        {
            MonthlyPayment invalidAmount = CreatePayment(4);
            invalidAmount.Amount = 0;

            MonthlyPayment missingDate = CreatePayment(5);
            missingDate.PaymentDate = null;

            MonthlyPayment older = CreatePayment(7);
            older.PaymentDate = new DateTime(2026, 12, 5);

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1),
                    CreatePayment(2),
                    CreatePayment(3, 2, false),
                    invalidAmount,
                    missingDate,
                    CreatePayment(0),
                    CreatePayment(6, 0),
                    older
                });

            var result = controller.GetInvoices(1);

            Assert.Equal(
                new[] { 2, 1, 7 },
                result.Select(item => item.PaymentId));

            Assert.All(result, invoice =>
                Assert.Equal(15000m, invoice.Amount));
        }

        [Fact]
        public void GetInvoices_NoPayments_ReturnsEmpty()
        {
            Assert.Empty(controller.GetInvoices(1));
        }

        [Fact]
        public void GetInvoices_Unauthorized_ThrowsException()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetInvoices(99));
        }

        [Fact]
        public void GetInvoiceByPaymentId_ValidPayment_ReturnsInvoice()
        {
            MonthlyPayment payment = CreatePayment(5);

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Invoice? invoice =
                controller.GetInvoiceByPaymentId(1, 5);

            Assert.NotNull(invoice);

            Assert.Equal(5, invoice.PaymentId);
            Assert.Equal(2, invoice.UserId);
            Assert.Equal("Usuario de prueba", invoice.CustomerName);
            Assert.Equal("usuario02", invoice.Username);
            Assert.Equal(payment.Amount, invoice.Amount);
            Assert.Equal(payment.BillingMonth, invoice.BillingMonth);
            Assert.Equal(payment.DueDate, invoice.DueDate);
            Assert.True(payment.PaymentDate.HasValue);
            Assert.Equal<DateTime?>(payment.PaymentDate, invoice.PaymentDate);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        public void GetInvoiceByPaymentId_InvalidId_ReturnsNull(
            int paymentId)
        {
            Assert.Null(
                controller.GetInvoiceByPaymentId(
                    1, paymentId));
        }

        [Fact]
        public void GetInvoiceByPaymentId_UnpaidPayment_ReturnsNull()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5, 2, false));

            Assert.Null(
                controller.GetInvoiceByPaymentId(1, 5));
        }

        [Fact]
        public void GetInvoiceByPaymentId_MissingDate_ReturnsNull()
        {
            MonthlyPayment payment = CreatePayment(5);
            payment.PaymentDate = null;

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Assert.Null(
                controller.GetInvoiceByPaymentId(1, 5));
        }

        [Fact]
        public void GetInvoiceByPaymentId_UnknownUser_UsesFallback()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5, 99));

            Invoice? invoice =
                controller.GetInvoiceByPaymentId(1, 5);

            Assert.NotNull(invoice);

            Assert.Equal("Usuario #99", invoice.CustomerName);
            Assert.Empty(invoice.Username);
        }

        [Fact]
        public void GetInvoiceByPaymentId_Unauthorized_ThrowsException()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetInvoiceByPaymentId(99, 5));
        }
    }
}
