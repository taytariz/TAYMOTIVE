using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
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
                repository.Object);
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
            List<User> users = new List<User>
            {
                CreateUser()
            };

            repository.Setup(
                item => item.GetUsers()
            ).Returns(users);

            List<User> result = controller.GetUsers();

            Assert.Single(result);
            Assert.Equal("usuario01", result[0].Username);
        }

        [Fact]
        public void GetTotalUsers_ReturnsCorrectCount()
        {
            repository.Setup(
                item => item.GetUsers()
            ).Returns(new List<User>
            {
                CreateUser()
            });

            int result = controller.GetTotalUsers();

            Assert.Equal(1, result);
        }

        [Fact]
        public void GetUserById_ExistingUser_ReturnsUser()
        {
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            User? result = controller.GetUserById(1);

            Assert.Equal(user, result);
        }

        [Fact]
        public void GetUserById_UnknownUser_ReturnsNull()
        {
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            User? result = controller.GetUserById(99);

            Assert.Null(result);
        }

        [Fact]
        public void RegisterUser_ValidData_ReturnsTrue()
        {
            repository.Setup(
                item => item.AddUser(It.IsAny<User>())
            ).Returns(true);

            bool result = controller.RegisterUser(
                "Usuario nuevo",
                25,
                65,
                1.65,
                "nuevo01",
                TestPassword,
                "Ganar fuerza"
            );

            Assert.True(result);

            repository.Verify(
                item => item.AddUser(
                    It.Is<User>(user =>
                        user.Username == "nuevo01" &&
                        user.Role == "User" &&
                        user.IsActive &&
                        user.IsActivated &&
                        user.Password == TestPassword)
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
            bool result = controller.RegisterUser(
                name,
                age,
                weight,
                height,
                username,
                password,
                "Objetivo"
            );

            Assert.False(result);

            repository.Verify(
                item => item.AddUser(It.IsAny<User>()),
                Times.Never()
            );
        }

        [Fact]
        public void RegisterUser_DuplicateUsername_ReturnsFalse()
        {
            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(CreateUser());

            bool result = controller.RegisterUser(
                "Usuario nuevo",
                25,
                65,
                1.65,
                "usuario01",
                TestPassword,
                "Objetivo"
            );

            Assert.False(result);
        }

        [Fact]
        public void UpdateUser_ValidData_ReturnsTrue()
        {
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            bool result = controller.UpdateUser(
                1,
                "Nombre actualizado",
                26,
                64,
                1.65,
                "usuario01",
                "Nuevo objetivo"
            );

            Assert.True(result);
            Assert.Equal("Nombre actualizado", user.Name);
            Assert.Equal(26, user.Age);
            Assert.Equal("Nuevo objetivo", user.Goal);
        }

        [Fact]
        public void UpdateUser_UnknownUser_ReturnsFalse()
        {
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            bool result = controller.UpdateUser(
                99,
                "Usuario",
                25,
                65,
                1.65,
                "usuario99",
                "Objetivo"
            );

            Assert.False(result);
        }

        [Fact]
        public void UpdateUser_DuplicateUsername_ReturnsFalse()
        {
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

            bool result = controller.UpdateUser(
                1,
                "Usuario",
                25,
                65,
                1.65,
                "usuario02",
                "Objetivo"
            );

            Assert.False(result);
        }

        [Fact]
        public void DeleteUser_ExistingUser_ReturnsTrue()
        {
            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(CreateUser());

            repository.Setup(
                item => item.DeleteUser(1)
            ).Returns(true);

            bool result = controller.DeleteUser(1);

            Assert.True(result);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void DeleteUser_Administrator_ReturnsFalse(
            string role)
        {
            User user = CreateUser();
            user.Role = role;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            bool result = controller.DeleteUser(1);

            Assert.False(result);

            repository.Verify(
                item => item.DeleteUser(It.IsAny<int>()),
                Times.Never()
            );
        }

        [Fact]
        public void DeleteUser_UnknownUser_ReturnsFalse()
        {
            repository.Setup(
                item => item.GetUserById(99)
            ).Returns((User?)null);

            bool result = controller.DeleteUser(99);

            Assert.False(result);
        }

        [Fact]
        public void ResetUserPassword_ValidPassword_ReturnsTrue()
        {
            User user = CreateUser();

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            bool result = controller.ResetUserPassword(
                1,
                TestPassword
            );

            Assert.True(result);
            Assert.True(user.IsActivated);
            Assert.Equal(TestPassword, user.Password);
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
            bool result = controller.ResetUserPassword(
                id,
                password
            );

            Assert.False(result);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void ResetUserPassword_Administrator_ReturnsFalse(
            string role)
        {
            User user = CreateUser();
            user.Role = role;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            bool result = controller.ResetUserPassword(
                1,
                TestPassword
            );

            Assert.False(result);
        }

        [Fact]
        public void IsUserActivated_ActivatedUser_ReturnsTrue()
        {
            User user = CreateUser();
            user.IsActivated = true;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            bool result = controller.IsUserActivated(1);

            Assert.True(result);
        }

        [Fact]
        public void IsUserActivated_InactiveRegistration_ReturnsFalse()
        {
            User user = CreateUser();

            user.IsActivated = false;
            user.Password = string.Empty;

            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(user);

            bool result = controller.IsUserActivated(1);

            Assert.False(result);
        }

        [Fact]
        public void GenerateActivationCode_ValidAdmin_ReturnsCode()
        {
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

            string? code = controller.GenerateActivationCode(
                2,
                1
            );

            Assert.NotNull(code);
            Assert.Equal(18, code.Length);
            Assert.Equal(code, user.ActivationCodeHash);
            Assert.NotNull(user.ActivationCodeExpiration);

            Assert.True(
                user.ActivationCodeExpiration.Value >
                DateTime.UtcNow
            );
        }

        [Fact]
        public void GenerateActivationCode_RegularUser_ReturnsNull()
        {
            repository.Setup(
                item => item.GetUserById(1)
            ).Returns(CreateUser());

            string? result = controller.GenerateActivationCode(
                1,
                2
            );

            Assert.Null(result);
        }

        [Fact]
        public void ActivateAccount_ValidCode_ReturnsTrue()
        {
            User user = CreateUser();

            string activationCode = "ABC123456789ABC123";

            user.ActivationCodeHash = activationCode;

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(24);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            repository.Setup(
                item => item.UpdateUser(It.IsAny<User>())
            ).Returns(true);

            bool result = controller.ActivateAccount(
                "usuario01",
                activationCode,
                TestPassword
            );

            Assert.True(result);
            Assert.True(user.IsActivated);
            Assert.Equal(TestPassword, user.Password);
            Assert.Empty(user.ActivationCodeHash);
            Assert.Null(user.ActivationCodeExpiration);
        }

        [Fact]
        public void ActivateAccount_ExpiredCode_ReturnsFalse()
        {
            User user = CreateUser();

            user.ActivationCodeHash = "ABC123";

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(-1);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            bool result = controller.ActivateAccount(
                "usuario01",
                "ABC123",
                TestPassword
            );

            Assert.False(result);
        }

        [Fact]
        public void ActivateAccount_IncorrectCode_ReturnsFalse()
        {
            User user = CreateUser();

            user.ActivationCodeHash = "ABC123";

            user.ActivationCodeExpiration =
                DateTime.UtcNow.AddHours(24);

            repository.Setup(
                item => item.GetUserByUsername("usuario01")
            ).Returns(user);

            bool result = controller.ActivateAccount(
                "usuario01",
                "IncorrectCode",
                TestPassword
            );

            Assert.False(result);
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            IUserRepository invalidRepository = null!;

            Assert.Throws<ArgumentNullException>(
                () => new UsersController(invalidRepository)
            );
        }
    }
}