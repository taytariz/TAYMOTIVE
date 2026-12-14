
using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class PublicRegistrationControllerTest
    {
        private readonly Mock<IUserRepository> users;

        private readonly PublicRegistrationController controller;

        private const string TestPassword =
            "RegistroPrueba123";

        public PublicRegistrationControllerTest()
        {
            users = new Mock<IUserRepository>();

            controller = new PublicRegistrationController(
                new UsersController(users.Object));

            users.Setup(item => item.GetUsers())
                .Returns(new List<User>());

            users.Setup(item => item.AddUser(It.IsAny<User>()))
                .Returns(true);
        }

        private static RegistrationRequest CreateRequest()
        {
            return new RegistrationRequest
            {
                Name = "Usuario de prueba",
                Age = 25,
                Weight = 65,
                Height = 1.65,
                Goal = "Mejorar condicion fisica",
                Username = "usuario_nuevo",
                Password = TestPassword,
                ConfirmPassword = TestPassword
            };
        }

        [Fact]
        public void Constructor_NullController_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new PublicRegistrationController(null!));
        }

        [Fact]
        public void Register_ValidRequest_CreatesNormalUser()
        {
            RegistrationRequest request = CreateRequest();

            bool result = controller.Register(
                request, out string message);

            Assert.True(result);
            Assert.NotEmpty(message);

            users.Verify(item =>
                item.AddUser(
                    It.Is<User>(user =>
                        user.Username == request.Username &&
                        user.Role == "User" &&
                        user.IsActive &&
                        user.IsActivated)),
                Times.Once());
        }

        [Fact]
        public void Register_NormalizesInput()
        {
            RegistrationRequest request = CreateRequest();

            request.Name = " Usuario de prueba ";
            request.Username = " USUARIO_NUEVO ";
            request.Goal = " Ganar fuerza ";

            Assert.True(
                controller.Register(request, out _));

            users.Verify(item =>
                item.AddUser(
                    It.Is<User>(user =>
                        user.Name == "Usuario de prueba" &&
                        user.Username == "usuario_nuevo" &&
                        user.Goal == "Ganar fuerza")),
                Times.Once());
        }

        [Fact]
        public void Register_NullRequest_ReturnsFalse()
        {
            Assert.False(
                controller.Register(null!, out string message));

            Assert.NotEmpty(message);
        }

        [Theory]
        [InlineData("")]
        [InlineData("A")]
        [InlineData("  ")]
        public void Register_InvalidName_ReturnsFalse(
            string name)
        {
            RegistrationRequest request = CreateRequest();
            request.Name = name;

            Assert.False(
                controller.Register(request, out _));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(17)]
        [InlineData(101)]
        public void Register_InvalidAge_ReturnsFalse(int age)
        {
            RegistrationRequest request = CreateRequest();
            request.Age = age;

            Assert.False(
                controller.Register(request, out _));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(500)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Register_InvalidWeight_ReturnsFalse(
            double weight)
        {
            RegistrationRequest request = CreateRequest();
            request.Weight = weight;

            Assert.False(
                controller.Register(request, out _));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(3)]
        [InlineData(double.NaN)]
        public void Register_InvalidHeight_ReturnsFalse(
            double height)
        {
            RegistrationRequest request = CreateRequest();
            request.Height = height;

            Assert.False(
                controller.Register(request, out _));
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("usuario nuevo")]
        [InlineData("usuario@nuevo")]
        public void Register_InvalidUsername_ReturnsFalse(
            string username)
        {
            RegistrationRequest request = CreateRequest();
            request.Username = username;

            Assert.False(
                controller.Register(request, out _));
        }

        [Theory]
        [InlineData("admin")]
        [InlineData("ADMIN")]
        [InlineData("administrator")]
        [InlineData("administrador")]
        [InlineData("root")]
        [InlineData("paymentadmin")]
        [InlineData("trainer")]
        public void Register_ReservedUsername_ReturnsFalse(
            string username)
        {
            RegistrationRequest request = CreateRequest();
            request.Username = username;

            Assert.False(
                controller.Register(request, out _));

            users.Verify(item =>
                item.AddUser(It.IsAny<User>()),
                Times.Never());
        }

        [Theory]
        [InlineData("")]
        [InlineData("123")]
        [InlineData("        ")]
        public void Register_InvalidPassword_ReturnsFalse(
            string password)
        {
            RegistrationRequest request = CreateRequest();

            request.Password = password;
            request.ConfirmPassword = password;

            Assert.False(
                controller.Register(request, out _));
        }

        [Fact]
        public void Register_DifferentPasswords_ReturnsFalse()
        {
            RegistrationRequest request = CreateRequest();
            request.ConfirmPassword = "OtraClave123";

            Assert.False(
                controller.Register(request, out _));
        }

        [Fact]
        public void Register_EmptyGoal_ReturnsFalse()
        {
            RegistrationRequest request = CreateRequest();
            request.Goal = string.Empty;

            Assert.False(
                controller.Register(request, out _));
        }

        [Fact]
        public void Register_DuplicateUsername_ReturnsFalse()
        {
            users.Setup(item => item.GetUsers())
                .Returns(new List<User>
                {
                    new User
                    {
                        Username = "USUARIO_NUEVO",
                        Role = "Trainer"
                    }
                });

            Assert.False(
                controller.Register(CreateRequest(), out _));

            users.Verify(item =>
                item.AddUser(It.IsAny<User>()),
                Times.Never());
        }

        [Fact]
        public void Register_RepositoryFailure_ReturnsFalse()
        {
            users.Setup(item => item.AddUser(It.IsAny<User>()))
                .Returns(false);

            Assert.False(
                controller.Register(
                    CreateRequest(),
                    out string message));

            Assert.NotEmpty(message);
        }
    }
}
