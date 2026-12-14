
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
    public class UserStatusControllerTest
    {
        private readonly Mock<IUserRepository> users;
        private readonly UserStatusController controller;

        public UserStatusControllerTest()
        {
            users = new Mock<IUserRepository>();

            controller = new UserStatusController(
                users.Object);

            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, "PaymentAdmin"));

            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2));

            users.Setup(item => item.UpdateUser(It.IsAny<User>()))
                .Returns(true);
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
                IsActive = active,
                Password = "Prueba123"
            };
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new UserStatusController(null!));
        }

        [Fact]
        public void GetManagedUsers_ReturnsOnlyNormalUsers()
        {
            User reserved = CreateUser(7);
            reserved.Username = "admin";

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    CreateUser(3, "User", false),
                    CreateUser(2),
                    CreateUser(1, "PaymentAdmin"),
                    CreateUser(4, "Admin"),
                    CreateUser(5, "Trainer"),
                    reserved
                });

            var result = controller.GetManagedUsers(1);

            Assert.Equal(
                new[] { 2, 3 },
                result.Select(item => item.Id));

            Assert.All(result, item =>
                Assert.Empty(item.Password));

            Assert.False(result[1].IsActive);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(99)]
        public void GetManagedUsers_Unauthorized_ThrowsException(
            int administratorId)
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                controller.GetManagedUsers(administratorId));
        }

        [Fact]
        public void SetUserActive_DeactivatesUser()
        {
            Assert.True(
                controller.SetUserActive(1, 2, false));

            users.Verify(item =>
                item.UpdateUser(
                    It.Is<User>(user =>
                        user.Id == 2 && !user.IsActive)),
                Times.Once());
        }

        [Fact]
        public void SetUserActive_ActivatesUser()
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, "User", false));

            Assert.True(
                controller.SetUserActive(1, 2, true));

            users.Verify(item =>
                item.UpdateUser(
                    It.Is<User>(user =>
                        user.Id == 2 && user.IsActive)),
                Times.Once());
        }

        [Fact]
        public void SetUserActive_SameStatus_DoesNotUpdate()
        {
            Assert.True(
                controller.SetUserActive(1, 2, true));

            users.Verify(item =>
                item.UpdateUser(It.IsAny<User>()),
                Times.Never());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1)]
        [InlineData(99)]
        public void SetUserActive_InvalidTarget_ReturnsFalse(
            int userId)
        {
            Assert.False(
                controller.SetUserActive(1, userId, false));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(99)]
        public void SetUserActive_Unauthorized_ReturnsFalse(
            int administratorId)
        {
            Assert.False(
                controller.SetUserActive(
                    administratorId, 2, false));
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        [InlineData("Trainer")]
        public void SetUserActive_ProtectedRole_ReturnsFalse(
            string role)
        {
            users.Setup(item => item.GetUserById(2))
                .Returns(CreateUser(2, role));

            Assert.False(
                controller.SetUserActive(1, 2, false));

            users.Verify(item =>
                item.UpdateUser(It.IsAny<User>()),
                Times.Never());
        }

        [Fact]
        public void SetUserActive_InactiveAdministrator_ReturnsFalse()
        {
            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser(1, "PaymentAdmin", false));

            Assert.False(
                controller.SetUserActive(1, 2, false));
        }

        [Fact]
        public void SetUserActive_RepositoryFailure_ReturnsFalse()
        {
            users.Setup(item => item.UpdateUser(It.IsAny<User>()))
                .Returns(false);

            Assert.False(
                controller.SetUserActive(1, 2, false));
        }
    }
}
