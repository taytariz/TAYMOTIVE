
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
    public class PaymentNotificationsControllerTest
    {
        private readonly Mock<IMonthlyPaymentRepository> payments;
        private readonly Mock<IUserRepository> users;

        private readonly PaymentNotificationsController controller;

        public PaymentNotificationsControllerTest()
        {
            payments = new Mock<IMonthlyPaymentRepository>();
            users = new Mock<IUserRepository>();

            controller = new PaymentNotificationsController(
                payments.Object,
                users.Object);

            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, "PaymentAdmin"));

            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2));

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    CreateUser(1, "PaymentAdmin"),
                    CreateUser(2),
                    CreateUser(3, "Trainer"),
                    CreateUser(4, "Admin")
                });

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>());

            payments.Setup(item =>
                item.GetPaymentsByUser(It.IsAny<int>()))
                .Returns(new List<MonthlyPayment>());
        }

        private static User CreateUser(
            int id,
            string role = "User",
            bool active = true)
        {
            return new User
            {
                Id = id,
                Name = $"Usuario {id}",
                Username = $"usuario{id}",
                Role = role,
                IsActive = active
            };
        }

        private static MonthlyPayment CreatePayment(
            int id,
            int daysRemaining,
            int userId = 2)
        {
            return new MonthlyPayment(
                id,
                userId,
                15000m,
                DateTime.Today,
                DateTime.Today.AddDays(daysRemaining));
        }

        [Fact]
        public void Constructor_NullPayments_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new PaymentNotificationsController(
                    null!, users.Object));
        }

        [Fact]
        public void Constructor_NullUsers_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new PaymentNotificationsController(
                    payments.Object, null!));
        }

        [Theory]
        [InlineData(-10, true)]
        [InlineData(-1, true)]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(5, true)]
        [InlineData(6, false)]
        [InlineData(30, false)]
        public void ShouldNotify_ValidDates_ReturnsExpectedResult(
            int daysRemaining,
            bool expected)
        {
            MonthlyPayment payment =
                CreatePayment(1, daysRemaining);

            bool result =
                PaymentNotificationsController.ShouldNotify(
                    payment,
                    DateTime.Today);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void ShouldNotify_PaidPayment_ReturnsFalse()
        {
            MonthlyPayment payment = CreatePayment(1, 2);
            payment.IsPaid = true;

            Assert.False(
                PaymentNotificationsController.ShouldNotify(
                    payment, DateTime.Today));
        }

        [Fact]
        public void ShouldNotify_ExistingPaymentDate_ReturnsFalse()
        {
            MonthlyPayment payment = CreatePayment(1, 2);
            payment.PaymentDate = DateTime.Today;

            Assert.False(
                PaymentNotificationsController.ShouldNotify(
                    payment, DateTime.Today));
        }

        [Fact]
        public void ShouldNotify_MissingDueDate_ReturnsFalse()
        {
            MonthlyPayment payment = CreatePayment(1, 2);
            payment.DueDate = default;

            Assert.False(
                PaymentNotificationsController.ShouldNotify(
                    payment, DateTime.Today));
        }

        [Fact]
        public void ShouldNotify_NullPayment_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                PaymentNotificationsController.ShouldNotify(
                    null!, DateTime.Today));
        }

        [Fact]
        public void GetAdministratorNotifications_FiltersAndOrders()
        {
            MonthlyPayment paid = CreatePayment(4, 1);
            paid.IsPaid = true;

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1, 5),
                    CreatePayment(2, -2),
                    CreatePayment(3, 10),
                    paid,
                    CreatePayment(5, 1, 99),
                    CreatePayment(6, 1, 3),
                    CreatePayment(7, 1, 4),
                    CreatePayment(8, -2)
                });

            var result =
                controller.GetAdministratorNotifications(1);

            Assert.Equal(
                new[] { 2, 8, 1 },
                result.Select(item => item.PaymentId));

            Assert.Equal(-2, result[0].DaysRemaining);
            Assert.Equal("Usuario 2", result[0].CustomerName);
            Assert.Equal("usuario2", result[0].Username);
            Assert.Equal(15000m, result[0].Amount);

            Assert.Equal(
                result[0].DueDate.AddDays(-5),
                result[0].NotificationDate);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(99)]
        public void GetAdministratorNotifications_Unauthorized_Throws(
            int administratorId)
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetAdministratorNotifications(
                    administratorId));
        }

        [Fact]
        public void GetAdministratorNotifications_InactiveAdmin_Throws()
        {
            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, "PaymentAdmin", false));

            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetAdministratorNotifications(1));
        }

        [Fact]
        public void GetUserNotifications_ReturnsOnlyOwnNotifications()
        {
            MonthlyPayment paid = CreatePayment(4, 0);
            paid.IsPaid = true;

            payments.Setup(item => item.GetPaymentsByUser(2))
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1, 5),
                    CreatePayment(2, -1),
                    CreatePayment(3, 8),
                    paid,
                    CreatePayment(5, 0, 99),
                    CreatePayment(6, -1)
                });

            var result = controller.GetUserNotifications(2);

            Assert.Equal(
                new[] { 2, 6, 1 },
                result.Select(item => item.PaymentId));

            Assert.All(result, item =>
                Assert.Equal(2, item.UserId));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1)]
        [InlineData(99)]
        public void GetUserNotifications_Unauthorized_Throws(
            int userId)
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetUserNotifications(userId));
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("Trainer", true)]
        [InlineData("User", false)]
        public void GetUserNotifications_InvalidAccount_Throws(
            string role,
            bool active)
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, role, active));

            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetUserNotifications(2));
        }

        [Fact]
        public void GetUserNotifications_NoPayments_ReturnsEmpty()
        {
            Assert.Empty(
                controller.GetUserNotifications(2));
        }

        [Fact]
        public void GetAdministratorNotifications_NoPayments_ReturnsEmpty()
        {
            Assert.Empty(
                controller.GetAdministratorNotifications(1));
        }
    }
}
