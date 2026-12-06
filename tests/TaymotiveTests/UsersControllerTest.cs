using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveController.Security;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class UsersControllerTest
    {
        private const string TestPassword =
            "PruebaTaymotive2026!";

        private readonly Mock<IUserRepository> repository;
        private readonly UsersController controller;

        public UsersControllerTest()
        {
            repository = new Mock<IUserRepository>();

            controller = new UsersController(
                repository.Object
            );
        }

        private static User CreateUser()
        {
            return new User
            {
                Id = 1,
                Name = "Usuario de prueba",
                Age = 25,
                Weight = 65,
                Height = 1.65,
                Username = "usuario01",
                Goal = "Mejorar condicion fisica",
                Role = "User",
                IsActive = true
            };
        }

        [Fact]
        public void GetUsers_ReturnsUsers()
        {
            // Arrange
            List<User> users = new List<User>
            {
                CreateUser()
            };

            repository.Setup(
                item => item.GetUsers()
            ).Returns(users);

            // Act
            List<User> result = controller.GetUsers();

            // Assert
            Assert.Single(result);
            Assert.Equal("usuario01", result[0].Username);
        }

        [Fact]
        public void GetTotalUsers_ReturnsCorrectCount()
        {
            // Arrange
            repository.Setup(
                item => item.GetUsers()
            ).Returns(new List<User>
            {
                CreateUser()
            });

            // Act
            int result = controller.GetTotalUsers();

            // Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public void GetUserById_ExistingUser_ReturnsUser()
        {
            // Arrange
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            // Act
            User? result = controller.GetUserById(1);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public void GetUserById_UnknownUser_ReturnsNull()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            // Act
            User? result = controller.GetUserById(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void RegisterUser_ValidData_ReturnsTrue()
        {
            // Arrange
            repository.Setup(
                item => item.AddUser(It.IsAny<User>())
            ).Returns(true);

            // Act
            bool result = controller.RegisterUser(
                "Usuario nuevo",
                25,
                65,
                1.65,
                "nuevo01",
                TestPassword,
                "Ganar fuerza"
            );

            // Assert
            Assert.True(result);

            repository.Verify(
                item => item.AddUser(
                    It.Is<User>(user =>
                        user.Username == "nuevo01" &&
                        user.Role == "User" &&
                        user.IsActive &&
                        user.IsActivated &&
                        user.Password != TestPassword)
                ),
                Times.Once()
            );
        }

        [Theory]
        [InlineData("", 25, 65, 1.65, "usuario", "Password123!")]
        [InlineData("Usuario", 0, 65, 1.65, "usuario", "Password123!")]
        [InlineData("Usuario", 25, 0, 1.65, "usuario", "Password123!")]
        [InlineData("Usuario", 25, 65, 0, "usuario", "Password123!")]
        [InlineData("Usuario", 25, 65, 1.65, "", "Password123!")]
        [InlineData("Usuario", 25, 65, 1.65, "usuario", "123")]
        [InlineData("Usuario", 25, 65, 1.65, "usuario", "")]
        public void RegisterUser_InvalidData_ReturnsFalse(
            string name,
            int age,
            double weight,
            double height,
            string username,
            string password)
        {
            // Act
            bool result = controller.RegisterUser(
                name,
                age,
                weight,
                height,
                username,
                password,
                "Objetivo"
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                item => item.AddUser(It.IsAny<User>()),
                Times.Never()
            );
        }

        [Fact]
        public void RegisterUser_DuplicateUsername_ReturnsFalse()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(CreateUser());

            // Act
            bool result = controller.RegisterUser(
                "Usuario nuevo",
                25,
                65,
                1.65,
                "usuario01",
                TestPassword,
                "Objetivo"
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateUser_ValidData_ReturnsTrue()
        {
            // Arrange
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            // Act
            bool result = controller.UpdateUser(
                1,
                "Nombre actualizado",
                26,
                64,
                1.65,
                "usuario01",
                "Nuevo objetivo"
            );

            // Assert
            Assert.True(result);
            Assert.Equal("Nombre actualizado", user.Name);
            Assert.Equal(26, user.Age);
            Assert.Equal("Nuevo objetivo", user.Goal);
        }

        [Fact]
        public void UpdateUser_UnknownUser_ReturnsFalse()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            // Act
            bool result = controller.UpdateUser(
                99,
                "Usuario",
                25,
                65,
                1.65,
                "usuario99",
                "Objetivo"
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateUser_DuplicateUsername_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            User anotherUser = new User
            {
                Id = 2,
                Username = "usuario02"
            };

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.GetUserByUsername("usuario02")
            ).Returns(anotherUser);

            // Act
            bool result = controller.UpdateUser(
                1,
                "Usuario",
                25,
                65,
                1.65,
                "usuario02",
                "Objetivo"
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void DeleteUser_ExistingUser_ReturnsTrue()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(CreateUser());

            repository.Setup(
                item => item.DeleteUser(1)
            ).Returns(true);

            // Act
            bool result = controller.DeleteUser(1);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void DeleteUser_Administrator_ReturnsFalse(
            string role)
        {
            // Arrange
            User user = CreateUser();
            user.Role = role;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            // Act
            bool result = controller.DeleteUser(1);

            // Assert
            Assert.False(result);

            repository.Verify(
                item => item.DeleteUser(It.IsAny<int>()),
                Times.Never()
            );
        }

        [Fact]
        public void DeleteUser_UnknownUser_ReturnsFalse()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            // Act
            bool result = controller.DeleteUser(99);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ResetUserPassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            // Act
            bool result = controller.ResetUserPassword(
                1,
                TestPassword
            );

            // Assert
            Assert.True(result);
            Assert.True(user.IsActivated);

            Assert.True(
                PasswordHelper.VerifyPassword(
                    TestPassword,
                    user.Password
                )
            );

            Assert.Empty(user.ActivationCodeHash);
            Assert.Null(user.ActivationCodeExpiration);
        }

        [Theory]
        [InlineData(0, "Password123!")]
        [InlineData(1, "123")]
        [InlineData(1, "")]
        public void ResetUserPassword_InvalidData_ReturnsFalse(
            int id,
            string password)
        {
            // Act
            bool result = controller.ResetUserPassword(
                id,
                password
            );

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void ResetUserPassword_Administrator_ReturnsFalse(
            string role)
        {
            // Arrange
            User user = CreateUser();
            user.Role = role;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            // Act
            bool result = controller.ResetUserPassword(
                1,
                TestPassword
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsUserActivated_ActivatedUser_ReturnsTrue()
        {
            // Arrange
            User user = CreateUser();
            user.IsActivated = true;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            // Act
            bool result = controller.IsUserActivated(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsUserActivated_InactiveRegistration_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            user.IsActivated = false;
            user.Password = string.Empty;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            // Act
            bool result = controller.IsUserActivated(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void GenerateActivationCode_ValidAdmin_ReturnsCode()
        {
            // Arrange
            User administrator = new User
            {
                Id = 2,
                Role = "Admin",
                IsActive = true
            };

            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(2)
            ).Returns(administrator);

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            // Act
            string? code = controller.GenerateActivationCode(
                2,
                1
            );

            // Assert
            Assert.NotNull(code);
            Assert.Equal(18, code.Length);

            Assert.True(
                PasswordHelper.VerifyPassword(
                    code,
                    user.ActivationCodeHash
                )
            );

            Assert.NotNull(user.ActivationCodeExpiration);

            Assert.True(
                user.ActivationCodeExpiration.Value >
                DateTime.UtcNow
            );
        }

        [Fact]
        public void GenerateActivationCode_RegularUser_ReturnsNull()
        {
            // Arrange
            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(CreateUser());

            // Act
            string? result = controller.GenerateActivationCode(
                1,
                2
            );

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void ActivateAccount_ValidCode_ReturnsTrue()
        {
            // Arrange
            User user = CreateUser();

            string activationCode = "ABC123456789ABC123";

            user.ActivationCodeHash =
                PasswordHelper.HashPassword(activationCode);

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(24);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            // Act
            bool result = controller.ActivateAccount(
                "usuario01",
                activationCode,
                TestPassword
            );

            // Assert
            Assert.True(result);
            Assert.True(user.IsActivated);
            Assert.Empty(user.ActivationCodeHash);
            Assert.Null(user.ActivationCodeExpiration);
        }

        [Fact]
        public void ActivateAccount_ExpiredCode_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            user.ActivationCodeHash =
                PasswordHelper.HashPassword("ABC123");

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(-1);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            // Act
            bool result = controller.ActivateAccount(
                "usuario01",
                "ABC123",
                TestPassword
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ActivateAccount_IncorrectCode_ReturnsFalse()
        {
            // Arrange
            User user = CreateUser();

            user.ActivationCodeHash =
                PasswordHelper.HashPassword("ABC123");

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(24);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            // Act
            bool result = controller.ActivateAccount(
                "usuario01",
                "IncorrectCode",
                TestPassword
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            // Arrange
            IUserRepository invalidRepository = null!;

            // Act and Assert
            Assert.Throws<ArgumentNullException>(
                () => new UsersController(invalidRepository)
            );
        }
    }
}