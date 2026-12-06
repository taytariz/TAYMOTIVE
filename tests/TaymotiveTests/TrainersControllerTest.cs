using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class TrainersControllerTest
    {
        private readonly Mock<ITrainerRepository> repository;
        private readonly TrainersController controller;

        public TrainersControllerTest()
        {
            repository =
                new Mock<ITrainerRepository>();

            controller =
                new TrainersController(repository.Object);
        }

        private static Trainer CreateTrainer()
        {
            return new Trainer
            {
                Id = 1,
                Name = "Entrenador de prueba",
                Age = 30,
                Weight = 75,
                Height = 1.75,
                Specialty = "Entrenamiento funcional",
                IsPersonalTrainer = true
            };
        }

        [Fact]
        public void GetTrainers_ReturnsTrainers()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainers())
                .Returns(new List<Trainer>
                {
                    CreateTrainer()
                });

            // Act
            List<Trainer> result =
                controller.GetTrainers();

            // Assert
            Assert.Single(result);

            Assert.Equal(
                "Entrenador de prueba",
                result[0].Name
            );
        }

        [Fact]
        public void GetTrainers_EmptyRepository_ReturnsEmpty()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainers())
                .Returns(new List<Trainer>());

            // Act
            List<Trainer> result =
                controller.GetTrainers();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetTotalTrainers_ReturnsCorrectCount()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainers())
                .Returns(new List<Trainer>
                {
                    CreateTrainer(),
                    CreateTrainer()
                });

            // Act
            int result =
                controller.GetTotalTrainers();

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void GetTotalTrainers_EmptyRepository_ReturnsZero()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainers())
                .Returns(new List<Trainer>());

            // Act
            int result =
                controller.GetTotalTrainers();

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void GetTrainerById_ExistingTrainer_ReturnsTrainer()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainerById(1))
                .Returns(CreateTrainer());

            // Act
            Trainer? result =
                controller.GetTrainerById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public void GetTrainerById_UnknownTrainer_ReturnsNull()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainerById(999))
                .Returns((Trainer?)null);

            // Act
            Trainer? result =
                controller.GetTrainerById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void RegisterTrainer_ValidData_ReturnsTrue()
        {
            // Arrange
            repository
                .Setup(r => r.AddTrainer(
                    It.IsAny<Trainer>()))
                .Returns(true);

            // Act
            bool result = controller.RegisterTrainer(
                "Entrenador de prueba",
                30,
                75,
                1.75,
                "Entrenamiento funcional",
                true
            );

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.AddTrainer(
                    It.Is<Trainer>(trainer =>
                        trainer.Name == "Entrenador de prueba" &&
                        trainer.Age == 30 &&
                        trainer.Weight == 75 &&
                        trainer.Height == 1.75 &&
                        trainer.Specialty == "Entrenamiento funcional" &&
                        trainer.IsPersonalTrainer)),
                Times.Once
            );
        }

        [Fact]
        public void RegisterTrainer_TrimsText()
        {
            // Arrange
            repository
                .Setup(r => r.AddTrainer(
                    It.IsAny<Trainer>()))
                .Returns(true);

            // Act
            bool result = controller.RegisterTrainer(
                "  Entrenador  ",
                30,
                75,
                1.75,
                "  Yoga  ",
                false
            );

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.AddTrainer(
                    It.Is<Trainer>(trainer =>
                        trainer.Name == "Entrenador" &&
                        trainer.Specialty == "Yoga" &&
                        !trainer.IsPersonalTrainer)),
                Times.Once
            );
        }

        [Theory]
        [InlineData("", 30, 75, 1.75, "Yoga")]
        [InlineData(" ", 30, 75, 1.75, "Yoga")]
        [InlineData("Entrenador", 0, 75, 1.75, "Yoga")]
        [InlineData("Entrenador", -1, 75, 1.75, "Yoga")]
        [InlineData("Entrenador", 30, 0, 1.75, "Yoga")]
        [InlineData("Entrenador", 30, -5, 1.75, "Yoga")]
        [InlineData("Entrenador", 30, 75, 0, "Yoga")]
        [InlineData("Entrenador", 30, 75, -1, "Yoga")]
        [InlineData("Entrenador", 30, 75, 1.75, "")]
        [InlineData("Entrenador", 30, 75, 1.75, " ")]
        [InlineData("Entrenador", 30, double.NaN, 1.75, "Yoga")]
        [InlineData("Entrenador", 30, double.PositiveInfinity, 1.75, "Yoga")]
        [InlineData("Entrenador", 30, 75, double.NaN, "Yoga")]
        [InlineData("Entrenador", 30, 75, double.PositiveInfinity, "Yoga")]
        public void RegisterTrainer_InvalidData_ReturnsFalse(
            string name,
            int age,
            double weight,
            double height,
            string specialty)
        {
            // Act
            bool result = controller.RegisterTrainer(
                name,
                age,
                weight,
                height,
                specialty,
                true
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.AddTrainer(
                    It.IsAny<Trainer>()),
                Times.Never
            );
        }

        [Fact]
        public void RegisterTrainer_RepositoryFailure_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.AddTrainer(
                    It.IsAny<Trainer>()))
                .Returns(false);

            // Act
            bool result = controller.RegisterTrainer(
                "Entrenador",
                30,
                75,
                1.75,
                "Yoga",
                true
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateTrainer_ValidData_ReturnsTrue()
        {
            // Arrange
            Trainer trainer = CreateTrainer();

            trainer.AssignedRoutines.Add(
                new Routine { Id = 1 }
            );

            repository
                .Setup(r => r.GetTrainerById(1))
                .Returns(trainer);

            repository
                .Setup(r => r.UpdateTrainer(trainer))
                .Returns(true);

            // Act
            bool result = controller.UpdateTrainer(
                1,
                "Entrenador actualizado",
                35,
                80,
                1.80,
                "Fuerza",
                false
            );

            // Assert
            Assert.True(result);

            Assert.Equal(
                "Entrenador actualizado",
                trainer.Name
            );

            Assert.Equal(35, trainer.Age);
            Assert.Equal(80.0, trainer.Weight);
            Assert.Equal(1.80, trainer.Height);
            Assert.Equal("Fuerza", trainer.Specialty);
            Assert.False(trainer.IsPersonalTrainer);

            Assert.Single(trainer.AssignedRoutines);

            repository.Verify(
                r => r.UpdateTrainer(trainer),
                Times.Once
            );
        }

        [Fact]
        public void UpdateTrainer_UnknownTrainer_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.GetTrainerById(999))
                .Returns((Trainer?)null);

            // Act
            bool result = controller.UpdateTrainer(
                999,
                "Entrenador",
                30,
                75,
                1.75,
                "Yoga",
                true
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.UpdateTrainer(
                    It.IsAny<Trainer>()),
                Times.Never
            );
        }

        [Theory]
        [InlineData(0, "Entrenador", 30, 75, 1.75, "Yoga")]
        [InlineData(-1, "Entrenador", 30, 75, 1.75, "Yoga")]
        [InlineData(1, "", 30, 75, 1.75, "Yoga")]
        [InlineData(1, "Entrenador", 0, 75, 1.75, "Yoga")]
        [InlineData(1, "Entrenador", 30, 0, 1.75, "Yoga")]
        [InlineData(1, "Entrenador", 30, 75, 0, "Yoga")]
        [InlineData(1, "Entrenador", 30, 75, 1.75, "")]
        public void UpdateTrainer_InvalidData_ReturnsFalse(
            int id,
            string name,
            int age,
            double weight,
            double height,
            string specialty)
        {
            // Act
            bool result = controller.UpdateTrainer(
                id,
                name,
                age,
                weight,
                height,
                specialty,
                true
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.UpdateTrainer(
                    It.IsAny<Trainer>()),
                Times.Never
            );
        }

        [Fact]
        public void UpdateTrainer_RepositoryFailure_ReturnsFalse()
        {
            // Arrange
            Trainer trainer = CreateTrainer();

            repository
                .Setup(r => r.GetTrainerById(1))
                .Returns(trainer);

            repository
                .Setup(r => r.UpdateTrainer(trainer))
                .Returns(false);

            // Act
            bool result = controller.UpdateTrainer(
                1,
                "Entrenador actualizado",
                35,
                80,
                1.80,
                "Fuerza",
                true
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void DeleteTrainer_ExistingTrainer_ReturnsTrue()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteTrainer(1))
                .Returns(true);

            // Act
            bool result =
                controller.DeleteTrainer(1);

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.DeleteTrainer(1),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteTrainer_InvalidId_ReturnsFalse(
            int id)
        {
            // Act
            bool result =
                controller.DeleteTrainer(id);

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.DeleteTrainer(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void DeleteTrainer_UnknownTrainer_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteTrainer(999))
                .Returns(false);

            // Act
            bool result =
                controller.DeleteTrainer(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new TrainersController(
                    (ITrainerRepository)null!
                ));
        }
    }
}