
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
    public class MonthlyPaymentsControllerTest
    {
        private readonly Mock<IMonthlyPaymentRepository> payments;
        private readonly Mock<IUserRepository> users;
        private readonly MonthlyPaymentsController controller;

        private static readonly DateTime Month =
            new DateTime(2026, 12, 1);

        private static readonly DateTime DueDate =
            new DateTime(2026, 12, 15);

        public MonthlyPaymentsControllerTest()
        {
            payments = new Mock<IMonthlyPaymentRepository>();
            users = new Mock<IUserRepository>();

            controller = new MonthlyPaymentsController(
                payments.Object,
                users.Object);

            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, "PaymentAdmin"));

            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2));

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>());

            payments.Setup(item =>
                item.GetPaymentsByUser(It.IsAny<int>()))
                .Returns(new List<MonthlyPayment>());

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>());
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
            int userId = 2)
        {
            return new MonthlyPayment(
                id,
                userId,
                15000m,
                Month,
                DueDate);
        }

        [Fact]
        public void Constructor_NullPayments_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new MonthlyPaymentsController(
                    null!,
                    users.Object));
        }

        [Fact]
        public void Constructor_NullUsers_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new MonthlyPaymentsController(
                    payments.Object,
                    null!));
        }

        [Fact]
        public void GetPayments_ReturnsOrderedPayments()
        {
            MonthlyPayment first = CreatePayment(1);
            MonthlyPayment second = CreatePayment(2);

            MonthlyPayment older = new MonthlyPayment(
                3,
                2,
                15000m,
                Month.AddMonths(-1),
                DueDate.AddMonths(-1));

            payments.Setup(item => item.GetPayments())
                .Returns(new List<MonthlyPayment>
                {
                    first,
                    older,
                    second
                });

            var result = controller.GetPayments(1);

            Assert.Equal(
                new[] { 2, 1, 3 },
                result.Select(item => item.Id));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(99)]
        public void GetPayments_Unauthorized_ThrowsException(
            int administratorId)
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetPayments(administratorId));
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("Trainer", true)]
        [InlineData("PaymentAdmin", false)]
        public void GetPayments_InvalidAdministrator_ThrowsException(
            string role,
            bool active)
        {
            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, role, active));

            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetPayments(1));
        }

        [Fact]
        public void GetPaymentById_ExistingPayment_ReturnsPayment()
        {
            MonthlyPayment payment = CreatePayment(5);

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Assert.Same(
                payment,
                controller.GetPaymentById(1, 5));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        public void GetPaymentById_InvalidPayment_ReturnsNull(
            int paymentId)
        {
            Assert.Null(
                controller.GetPaymentById(1, paymentId));
        }

        [Fact]
        public void GetManagedUsers_ExcludesOtherRoles()
        {
            User normalUser = CreateUser(2);
            normalUser.Password = "TestPassword123";

            User reservedUser = CreateUser(7);
            reservedUser.Username = "admin";

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    CreateUser(1, "PaymentAdmin"),
                    normalUser,
                    CreateUser(3, "Admin"),
                    CreateUser(4, "Trainer"),
                    CreateUser(5, "User", false),
                    reservedUser
                });

            var result = controller.GetManagedUsers(1);

            Assert.Equal(2, result.Count);

            Assert.All(result, user =>
                Assert.Equal("User", user.Role));

            Assert.All(result, user =>
                Assert.Empty(user.Password));

            Assert.Contains(result, user =>
                user.Id == 5 && !user.IsActive);
        }

        [Fact]
        public void RegisterMonthlyPayment_ValidData_ReturnsTrue()
        {
            payments.Setup(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()))
                .Returns(true);

            bool result = controller.RegisterMonthlyPayment(
                1,
                2,
                15000m,
                Month.AddDays(8),
                DueDate);

            Assert.True(result);

            payments.Verify(item =>
                item.AddPayment(
                    It.Is<MonthlyPayment>(payment =>
                        payment.UserId == 2 &&
                        payment.Amount == 15000m &&
                        payment.BillingMonth == Month &&
                        payment.DueDate == DueDate &&
                        !payment.IsPaid)),
                Times.Once());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        [InlineData(1)]
        public void RegisterMonthlyPayment_InvalidUser_ReturnsFalse(
            int userId)
        {
            Assert.False(
                controller.RegisterMonthlyPayment(
                    1,
                    userId,
                    15000m,
                    Month,
                    DueDate));

            payments.Verify(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()),
                Times.Never());
        }

        [Fact]
        public void RegisterMonthlyPayment_InactiveUser_ReturnsFalse()
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, "User", false));

            Assert.False(
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, Month, DueDate));
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("Trainer")]
        [InlineData("PaymentAdmin")]
        public void RegisterMonthlyPayment_OtherRole_ReturnsFalse(
            string role)
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, role));

            Assert.False(
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, Month, DueDate));
        }

        [Fact]
        public void RegisterMonthlyPayment_DuplicateMonth_ReturnsFalse()
        {
            payments.Setup(item => item.GetPaymentsByUser(2))
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1)
                });

            Assert.False(
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, Month, DueDate));

            payments.Verify(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()),
                Times.Never());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        [InlineData(100000000)]
        [InlineData(100.123)]
        public void RegisterMonthlyPayment_InvalidAmount_ThrowsException(
            double amount)
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterMonthlyPayment(
                    1,
                    2,
                    (decimal)amount,
                    Month,
                    DueDate));
        }

        [Fact]
        public void RegisterMonthlyPayment_MissingMonth_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, default, DueDate));
        }

        [Fact]
        public void RegisterMonthlyPayment_MissingDueDate_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, Month, default));
        }

        [Fact]
        public void RegisterMonthlyPayment_InvalidDueDate_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterMonthlyPayment(
                    1,
                    2,
                    15000m,
                    Month,
                    Month.AddDays(-1)));
        }

        [Fact]
        public void RegisterMonthlyPayment_RepositoryFailure_ReturnsFalse()
        {
            payments.Setup(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()))
                .Returns(false);

            Assert.False(
                controller.RegisterMonthlyPayment(
                    1, 2, 15000m, Month, DueDate));
        }

        [Fact]
        public void GenerateMonthlyPayments_CreatesAndSkipsPayments()
        {
            User first = CreateUser(2);
            User second = CreateUser(3);

            users.Setup(item => item.GetUserById(3))
                .Returns(second);

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    first,
                    second,
                    CreateUser(4, "User", false),
                    CreateUser(5, "Trainer"),
                    CreateUser(1, "PaymentAdmin")
                });

            payments.Setup(item => item.GetPaymentsByUser(3))
                .Returns(new List<MonthlyPayment>
                {
                    CreatePayment(1, 3)
                });

            payments.Setup(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()))
                .Returns(true);

            var result = controller.GenerateMonthlyPayments(
                1, 15000m, Month, DueDate);

            Assert.Equal(1, result.Created);
            Assert.Equal(1, result.Skipped);

            payments.Verify(item =>
                item.AddPayment(It.IsAny<MonthlyPayment>()),
                Times.Once());
        }

        [Fact]
        public void GenerateMonthlyPayments_NoUsers_ReturnsZero()
        {
            var result = controller.GenerateMonthlyPayments(
                1, 15000m, Month, DueDate);

            Assert.Equal(0, result.Created);
            Assert.Equal(0, result.Skipped);
        }

        [Fact]
        public void RegisterPayment_ValidPayment_ReturnsTrue()
        {
            DateTime date = DateTime.Today;

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5));

            payments.Setup(item =>
                item.RegisterPayment(5, date))
                .Returns(true);

            Assert.True(
                controller.RegisterPayment(
                    1, 5, date.AddHours(10)));

            payments.Verify(item =>
                item.RegisterPayment(5, date),
                Times.Once());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        public void RegisterPayment_InvalidId_ReturnsFalse(
            int paymentId)
        {
            Assert.False(
                controller.RegisterPayment(
                    1, paymentId, DateTime.Today));
        }

        [Fact]
        public void RegisterPayment_MissingDate_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterPayment(1, 5, default));
        }

        [Fact]
        public void RegisterPayment_FutureDate_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                controller.RegisterPayment(
                    1, 5, DateTime.Today.AddDays(1)));
        }

        [Fact]
        public void RegisterPayment_AlreadyPaid_ReturnsFalse()
        {
            MonthlyPayment payment = CreatePayment(5);

            payment.IsPaid = true;
            payment.PaymentDate = DateTime.Today;

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Assert.False(
                controller.RegisterPayment(
                    1, 5, DateTime.Today));
        }

        [Fact]
        public void RegisterPayment_ExistingPaymentDate_ReturnsFalse()
        {
            MonthlyPayment payment = CreatePayment(5);
            payment.PaymentDate = DateTime.Today;

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(payment);

            Assert.False(
                controller.RegisterPayment(
                    1, 5, DateTime.Today));
        }

        [Fact]
        public void RegisterPayment_UnknownOwner_ReturnsFalse()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5, 99));

            Assert.False(
                controller.RegisterPayment(
                    1, 5, DateTime.Today));
        }

        [Fact]
        public void RegisterPayment_TrainerOwner_ReturnsFalse()
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, "Trainer"));

            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5));

            Assert.False(
                controller.RegisterPayment(
                    1, 5, DateTime.Today));
        }

        [Fact]
        public void RegisterPayment_RepositoryFailure_ReturnsFalse()
        {
            payments.Setup(item => item.GetPaymentById(5))
                .Returns(CreatePayment(5));

            payments.Setup(item =>
                item.RegisterPayment(5, DateTime.Today))
                .Returns(false);

            Assert.False(
                controller.RegisterPayment(
                    1, 5, DateTime.Today));
        }
    }
}
