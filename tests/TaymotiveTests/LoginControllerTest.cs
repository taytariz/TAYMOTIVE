using System;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveController.Security;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class LoginControllerTest
    {
        private const string TestPassword =
            "PruebaTaymotive2026!";

        private static User CreateUser()
        {
            return new User
            {
                Id = 1,
                Name = "Usuario de prueba",
                Username = "usuario01",
                Password = PasswordHelper.HashPassword(
                    TestPassword
                ),
                Role = "User",
                IsActive = true,
                IsActivated = true
            };
        }

        [Fact]
        public void ValidateUser_CorrectCredentials_ReturnsTrue()
        {
            // Arrange
            User user = CreateUser();

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                "usuario01",
                TestPassword
            );

            // Assert
            Assert.True(result);
            Assert.NotNull(controller.CurrentUser);
            Assert.Equal(user, controller.CurrentUser);
        }

        [Fact]
        public void ValidateUser_IncorrectPassword_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                "usuario01",
                "IncorrectPassword"
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);
        }

        [Fact]
        public void ValidateUser_UserNotFound_ReturnsFalse()
        {
            // Arrange
            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("unknown")
            ).Returns((User?)null);

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                "unknown",
                TestPassword
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);
        }

        [Theory]
        [InlineData("", "Password123!")]
        [InlineData("usuario01", "")]
        [InlineData(" ", "Password123!")]
        [InlineData("usuario01", " ")]
        public void ValidateUser_EmptyCredentials_ReturnsFalse(
            string username,
            string password)
        {
            // Arrange
            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                username,
                password
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);

            repository.Verify(
                item => item.GetUserByUsername(
                    It.IsAny<string>()
                ),
                Times.Never()
            );
        }

        [Fact]
        public void ValidateUser_InactiveAccount_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            user.IsActive = false;

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                "usuario01",
                TestPassword
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);
        }

        [Fact]
        public void ValidateUser_AccountWithoutPassword_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            user.Password = string.Empty;
            user.IsActivated = false;

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            // Act
            bool result = controller.ValidateUser(
                "usuario01",
                TestPassword
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);
        }

        [Fact]
        public void Logout_AuthenticatedUser_ClearsCurrentUser()
        {
            // Arrange
            User user = CreateUser();

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            Assert.True(controller.ValidateUser(
                "usuario01",
                TestPassword
            ));

            // Act
            controller.Logout();

            // Assert
            Assert.Null(controller.CurrentUser);
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            // Arrange
            IUserRepository repository = null!;

            // Act and Assert
            Assert.Throws<ArgumentNullException>(
                () => new LoginController(repository)
            );
        }

        [Fact]
        public void ValidateUser_FailedLogin_ClearsPreviousSession()
        {
            // Arrange
            User user = CreateUser();

            Mock<IUserRepository> repository =
                new Mock<IUserRepository>();

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            LoginController controller =
                new LoginController(repository.Object);

            Assert.True(controller.ValidateUser(
                "usuario01",
                TestPassword
            ));

            // Act
            bool result = controller.ValidateUser(
                "usuario01",
                "IncorrectPassword"
            );

            // Assert
            Assert.False(result);
            Assert.Null(controller.CurrentUser);
        }
    }
}