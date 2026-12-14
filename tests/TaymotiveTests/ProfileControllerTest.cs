
using System;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class ProfileControllerTest
    {
        private readonly Mock<IUserRepository> users;
        private readonly ProfileController controller;

        private const string CurrentPassword =
            "PruebaActual123";

        private const string NewPassword =
            "PruebaNueva123";

        public ProfileControllerTest()
        {
            users = new Mock<IUserRepository>();

            controller = new ProfileController(
                users.Object);

            users.Setup(item => item.GetUserById(1))
                .Returns(CreateUser());

            users.Setup(item => item.UpdateUser(It.IsAny<User>()))
                .Returns(true);
        }

        private static User CreateUser()
        {
            return new User
            {
                Id = 1,
                Name = "Usuario de prueba",
                Username = "usuario01",
                Password = CurrentPassword,
                Role = "User",
                IsActive = true,
                IsActivated = true
            };
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ProfileController((IUserRepository)null!));
        }

        [Fact]
        public void GetUserProfile_ExistingUser_ReturnsUser()
        {
            User? result = controller.GetUserProfile(1);

            Assert.NotNull(result);
            Assert.Equal("usuario01", result.Username);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(99)]
        public void GetUserProfile_InvalidId_ReturnsNull(
            int userId)
        {
            Assert.Null(
                controller.GetUserProfile(userId));
        }

        [Fact]
        public void ChangePassword_ValidData_ReturnsTrue()
        {
            Assert.True(
                controller.ChangePassword(
                    CreateUser(),
                    CurrentPassword,
                    NewPassword));

            users.Verify(item =>
                item.UpdateUser(
                    It.Is<User>(user =>
                        user.Id == 1 &&
                        user.Password == NewPassword)),
                Times.Once());
        }

        [Fact]
        public void ChangePassword_NullUser_ReturnsFalse()
        {
            Assert.False(
                controller.ChangePassword(
                    null!,
                    CurrentPassword,
                    NewPassword));
        }

        [Fact]
        public void ChangePassword_InvalidId_ReturnsFalse()
        {
            User user = CreateUser();
            user.Id = 0;

            Assert.False(
                controller.ChangePassword(
                    user,
                    CurrentPassword,
                    NewPassword));
        }

        [Theory]
        [InlineData("", "NuevaClave123")]
        [InlineData("PruebaActual123", "")]
        [InlineData("PruebaActual123", "123")]
        [InlineData("Incorrecta123", "NuevaClave123")]
        [InlineData("PruebaActual123", "PruebaActual123")]
        public void ChangePassword_InvalidPasswords_ReturnsFalse(
            string currentPassword,
            string newPassword)
        {
            Assert.False(
                controller.ChangePassword(
                    CreateUser(),
                    currentPassword,
                    newPassword));

            users.Verify(item =>
                item.UpdateUser(It.IsAny<User>()),
                Times.Never());
        }

        [Fact]
        public void ChangePassword_UnknownUser_ReturnsFalse()
        {
            User user = CreateUser();
            user.Id = 99;

            Assert.False(
                controller.ChangePassword(
                    user,
                    CurrentPassword,
                    NewPassword));
        }

        [Fact]
        public void ChangePassword_InactiveUser_ReturnsFalse()
        {
            User user = CreateUser();
            user.IsActive = false;

            users.Setup(item => item.GetUserById(1))
                .Returns(user);

            Assert.False(
                controller.ChangePassword(
                    CreateUser(),
                    CurrentPassword,
                    NewPassword));
        }

        [Fact]
        public void ChangePassword_MissingStoredPassword_ReturnsFalse()
        {
            User user = CreateUser();
            user.Password = string.Empty;

            users.Setup(item => item.GetUserById(1))
                .Returns(user);

            Assert.False(
                controller.ChangePassword(
                    CreateUser(),
                    CurrentPassword,
                    NewPassword));
        }

        [Fact]
        public void ChangePassword_DifferentUsername_ReturnsFalse()
        {
            User user = CreateUser();
            user.Username = "otro_usuario";

            Assert.False(
                controller.ChangePassword(
                    user,
                    CurrentPassword,
                    NewPassword));
        }

        [Fact]
        public void ChangePassword_RepositoryFailure_ReturnsFalse()
        {
            users.Setup(item => item.UpdateUser(It.IsAny<User>()))
                .Returns(false);

            Assert.False(
                controller.ChangePassword(
                    CreateUser(),
                    CurrentPassword,
                    NewPassword));
        }
    }
}
