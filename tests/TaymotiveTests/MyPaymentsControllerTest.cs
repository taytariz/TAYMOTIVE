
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
    public class MyPaymentsControllerTest
    {
        private readonly Mock<IMonthlyPaymentRepository> payments;
        private readonly Mock<IUserRepository> users;
        private readonly MyPaymentsController controller;

        public MyPaymentsControllerTest()
        {
            payments = new Mock<IMonthlyPaymentRepository>();
            users = new Mock<IUserRepository>();

            controller = new MyPaymentsController(
                payments.Object,
                users.Object);

            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser());

            payments.Setup(item => item.GetPaymentsByUser(2))
                .Returns(new List<MonthlyPayment>());
        }

        private static User CreateUser(
            string role = "User",
            bool active = true)
        {
            return new User
            {
                Id = 2,
                Name = "Usuario de prueba",
                Username = "usuario02",
                Role = role,
                IsActive = active
            };
        }

        private static MonthlyPayment CreatePayment(
            int id,
            int userId = 2,
            bool paid = false,
            int month = 12)
        {
            var payment = new MonthlyPayment(
                id,
                userId,
                15000m,
                new DateTime(2026, month, 1),
                new DateTime(2026, month, 15));

            payment.IsPaid = paid;

            payment.PaymentDate = paid
                ? new DateTime(2026, month, 10)
                : null;

            return payment;
        }

        [Fact]
        public void Constructor_NullPayments_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new MyPaymentsController(null!, users.Object));
        }

        [Fact]
        public void Constructor_NullUsers_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new MyPaymentsController(payments.Object, null!));
        }

        [Fact]
        public void GetMyPayments_ReturnsOnlyOwnPayments()
        {
            payments.Setup(item => item.GetPaymentsByUser(2))
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1),
                    CreatePayment(2),
                    CreatePayment(3, 99),
                    CreatePayment(4, 2, false, 11)
                });

            var result = controller.GetMyPayments(2);

            Assert.Equal(
                new[] { 2, 1, 4 },
                result.Select(item => item.Id));

            Assert.All(result, item =>
                Assert.Equal(2, item.UserId));
        }

        [Fact]
        public void GetMyPayments_NoPayments_ReturnsEmpty()
        {
            Assert.Empty(controller.GetMyPayments(2));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        public void GetMyPayments_InvalidUser_ThrowsException(
            int userId)
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetMyPayments(userId));
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("PaymentAdmin", true)]
        [InlineData("Trainer", true)]
        [InlineData("User", false)]
        public void GetMyPayments_InvalidAccount_ThrowsException(
            string role,
            bool active)
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(role, active));

            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetMyPayments(2));
        }

        [Fact]
        public void GetMyInvoice_ValidPaidPayment_ReturnsInvoice()
        {
            MonthlyPayment payment =
                CreatePayment(5, 2, true);

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Invoice? invoice =
                controller.GetMyInvoice(2, 5);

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
        public void GetMyInvoice_InvalidPayment_ReturnsNull(
            int paymentId)
        {
            Assert.Null(
                controller.GetMyInvoice(2, paymentId));
        }

        [Fact]
        public void GetMyInvoice_OtherUserPayment_ReturnsNull()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5, 99, true));

            Assert.Null(controller.GetMyInvoice(2, 5));
        }

        [Fact]
        public void GetMyInvoice_UnpaidPayment_ReturnsNull()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5));

            Assert.Null(controller.GetMyInvoice(2, 5));
        }

        [Fact]
        public void GetMyInvoice_MissingPaymentDate_ReturnsNull()
        {
            MonthlyPayment payment =
                CreatePayment(5, 2, true);

            payment.PaymentDate = null;

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Assert.Null(controller.GetMyInvoice(2, 5));
        }

        [Fact]
        public void GetMyInvoice_Unauthorized_ThrowsException()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetMyInvoice(99, 5));
        }
    }
}
