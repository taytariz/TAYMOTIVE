using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class RoutinesControllerTest
    {
        private readonly Mock<IRoutineRepository> repository;
        private readonly Mock<IUserRepository> userRepository;
        private readonly RoutinesController controller;

        public RoutinesControllerTest()
        {
            repository = new Mock<IRoutineRepository>();

            userRepository = new Mock<IUserRepository>();

            controller = new RoutinesController(
                repository.Object,
                userRepository.Object
            );
        }

        private static Routine CreateRoutine()
        {
            return new Routine
            {
                Id = 1,
                Name = "Rutina de fuerza",
                Description = "Entrenamiento de piernas",
                Duration = 60,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                TrainerId = 1,
                Sets = 3,
                Repetitions = 12
            };
        }

        [Fact]
        public void GetUsers_ReturnsUsers()
        {
            // Arrange
            userRepository
                .Setup(r => r.GetUsers())
                .Returns(new List<User>
                {
                    new User { Id = 1 }
                });

            // Act
            List<User> result = controller.GetUsers();

            // Assert
            Assert.Single(result);
        }

        [Fact]
        public void GetRoutines_ReturnsRoutines()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutines())
                .Returns(new List<Routine>
                {
                    CreateRoutine()
                });

            // Act
            List<Routine> result =
                controller.GetRoutines();

            // Assert
            Assert.Single(result);

            Assert.Equal(
                "Rutina de fuerza",
                result[0].Name
            );
        }

        [Fact]
        public void GetTotalRoutines_ReturnsCorrectCount()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutines())
                .Returns(new List<Routine>
                {
                    CreateRoutine(),
                    CreateRoutine()
                });

            // Act
            int result =
                controller.GetTotalRoutines();

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void GetRoutinesByUser_ReturnsRoutines()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutinesByUser(1))
                .Returns(new List<Routine>
                {
                    CreateRoutine()
                });

            // Act
            List<Routine> result =
                controller.GetRoutinesByUser(1);

            // Assert
            Assert.Single(result);
        }

        [Fact]
        public void GetRoutineById_ExistingRoutine_ReturnsRoutine()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutineById(1))
                .Returns(CreateRoutine());

            // Act
            Routine? result =
                controller.GetRoutineById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public void GetRoutineById_UnknownRoutine_ReturnsNull()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutineById(999))
                .Returns((Routine?)null);

            // Act
            Routine? result =
                controller.GetRoutineById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void RegisterRoutine_ValidData_ReturnsTrue()
        {
            // Arrange
            userRepository
                .Setup(r => r.GetUserById(1))
                .Returns(new User { Id = 1 });

            repository
                .Setup(r => r.AddRoutine(
                    1,
                    It.IsAny<Routine>()))
                .Returns(true);

            // Act
            bool result = controller.RegisterRoutine(
                1,
                "Rutina de fuerza",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                3,
                12
            );

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.AddRoutine(
                    1,
                    It.Is<Routine>(routine =>
                        routine.Name == "Rutina de fuerza" &&
                        routine.Sets == 3 &&
                        routine.Repetitions == 12)),
                Times.Once
            );
        }

        [Fact]
        public void RegisterRoutine_OriginalOverload_ReturnsTrue()
        {
            // Arrange
            userRepository
                .Setup(r => r.GetUserById(1))
                .Returns(new User { Id = 1 });

            repository
                .Setup(r => r.AddRoutine(
                    1,
                    It.IsAny<Routine>()))
                .Returns(true);

            // Act
            bool result = controller.RegisterRoutine(
                1,
                "Rutina original",
                "Entrenamiento",
                45,
                DateTime.Today,
                DateTime.Today.AddDays(15)
            );

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.AddRoutine(
                    1,
                    It.Is<Routine>(routine =>
                        routine.Sets == 0 &&
                        routine.Repetitions == 0)),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0, "Rutina", 60, 3, 12)]
        [InlineData(1, "", 60, 3, 12)]
        [InlineData(1, " ", 60, 3, 12)]
        [InlineData(1, "Rutina", 0, 3, 12)]
        [InlineData(1, "Rutina", -10, 3, 12)]
        [InlineData(1, "Rutina", 60, -1, 12)]
        [InlineData(1, "Rutina", 60, 3, -1)]
        [InlineData(1, "Rutina", 60, 0, 12)]
        [InlineData(1, "Rutina", 60, 3, 0)]
        public void RegisterRoutine_InvalidData_ReturnsFalse(
            int userId,
            string name,
            int duration,
            int sets,
            int repetitions)
        {
            // Act
            bool result = controller.RegisterRoutine(
                userId,
                name,
                "Entrenamiento",
                duration,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                sets,
                repetitions
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.AddRoutine(
                    It.IsAny<int>(),
                    It.IsAny<Routine>()),
                Times.Never
            );
        }

        [Fact]
        public void RegisterRoutine_InvalidDates_ReturnsFalse()
        {
            // Act
            bool result = controller.RegisterRoutine(
                1,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(-1),
                3,
                12
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void RegisterRoutine_UnknownUser_ReturnsFalse()
        {
            // Arrange
            userRepository
                .Setup(r => r.GetUserById(999))
                .Returns((User?)null);

            // Act
            bool result = controller.RegisterRoutine(
                999,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                3,
                12
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void RegisterRoutine_RepositoryFailure_ReturnsFalse()
        {
            // Arrange
            userRepository
                .Setup(r => r.GetUserById(1))
                .Returns(new User { Id = 1 });

            repository
                .Setup(r => r.AddRoutine(
                    1,
                    It.IsAny<Routine>()))
                .Returns(false);

            // Act
            bool result = controller.RegisterRoutine(
                1,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                3,
                12
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateRoutine_ValidData_ReturnsTrue()
        {
            // Arrange
            Routine routine = CreateRoutine();

            repository
                .Setup(r => r.GetRoutineById(1))
                .Returns(routine);

            repository
                .Setup(r => r.UpdateRoutine(routine))
                .Returns(true);

            // Act
            bool result = controller.UpdateRoutine(
                1,
                "Rutina actualizada",
                "Nuevo entrenamiento",
                90,
                DateTime.Today,
                DateTime.Today.AddDays(45),
                4,
                15
            );

            // Assert
            Assert.True(result);

            Assert.Equal(
                "Rutina actualizada",
                routine.Name
            );

            Assert.Equal(90, routine.Duration);
            Assert.Equal(4, routine.Sets);
            Assert.Equal(15, routine.Repetitions);
            Assert.Equal(1, routine.TrainerId);
        }

        [Fact]
        public void UpdateRoutine_OriginalOverload_PreservesExercise()
        {
            // Arrange
            Routine routine = CreateRoutine();

            repository
                .Setup(r => r.GetRoutineById(1))
                .Returns(routine);

            repository
                .Setup(r => r.UpdateRoutine(routine))
                .Returns(true);

            // Act
            bool result = controller.UpdateRoutine(
                1,
                "Rutina actualizada",
                "Nuevo entrenamiento",
                45,
                DateTime.Today,
                DateTime.Today.AddDays(20)
            );

            // Assert
            Assert.True(result);
            Assert.Equal(3, routine.Sets);
            Assert.Equal(12, routine.Repetitions);
            Assert.Equal(1, routine.TrainerId);
        }

        [Fact]
        public void UpdateRoutine_UnknownRoutine_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutineById(999))
                .Returns((Routine?)null);

            // Act
            bool result = controller.UpdateRoutine(
                999,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                3,
                12
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateRoutine_OriginalUnknownRoutine_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.GetRoutineById(999))
                .Returns((Routine?)null);

            // Act
            bool result = controller.UpdateRoutine(
                999,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30)
            );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateRoutine_InvalidName_ReturnsFalse()
        {
            // Act
            bool result = controller.UpdateRoutine(
                1,
                "",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30)
            );

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(-1, 12)]
        [InlineData(3, -1)]
        [InlineData(0, 12)]
        [InlineData(3, 0)]
        public void UpdateRoutine_InvalidExercise_ReturnsFalse(
            int sets,
            int repetitions)
        {
            // Act
            bool result = controller.UpdateRoutine(
                1,
                "Rutina",
                "Entrenamiento",
                60,
                DateTime.Today,
                DateTime.Today.AddDays(30),
                sets,
                repetitions
            );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.UpdateRoutine(
                    It.IsAny<Routine>()),
                Times.Never
            );
        }

        [Fact]
        public void DeleteRoutine_ExistingRoutine_ReturnsTrue()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteRoutine(1))
                .Returns(true);

            // Act
            bool result = controller.DeleteRoutine(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void DeleteRoutine_InvalidId_ReturnsFalse()
        {
            // Act
            bool result = controller.DeleteRoutine(0);

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.DeleteRoutine(It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void DeleteRoutine_RepositoryRejectsDeletion_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteRoutine(1))
                .Returns(false);

            // Act
            bool result = controller.DeleteRoutine(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void AssignTrainerToRoutine_ValidIds_ReturnsTrue()
        {
            // Arrange
            repository
                .Setup(r => r.AssignTrainerToRoutine(1, 2))
                .Returns(true);

            // Act
            bool result =
                controller.AssignTrainerToRoutine(1, 2);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 0)]
        [InlineData(-1, 1)]
        [InlineData(1, -1)]
        public void AssignTrainerToRoutine_InvalidIds_ReturnsFalse(
            int routineId,
            int trainerId)
        {
            // Act
            bool result =
                controller.AssignTrainerToRoutine(
                    routineId,
                    trainerId
                );

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void GetRoutinesByTrainer_ValidId_ReturnsOrderedRoutines()
        {
            // Arrange
            Routine first = CreateRoutine();

            first.Id = 1;
            first.EndDate = DateTime.Today.AddDays(10);

            Routine second = CreateRoutine();

            second.Id = 2;
            second.EndDate = DateTime.Today.AddDays(3);

            repository
                .Setup(r => r.GetRoutinesByTrainer(1))
                .Returns(new List<Routine>
                {
                    first,
                    second
                });

            // Act
            List<Routine> result =
                controller.GetRoutinesByTrainer(1);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].Id);
            Assert.Equal(1, result[1].Id);
        }

        [Fact]
        public void GetRoutinesByTrainer_InvalidId_ReturnsEmpty()
        {
            // Act
            List<Routine> result =
                controller.GetRoutinesByTrainer(0);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetExpiringRoutinesByTrainer_ReturnsCorrectRoutines()
        {
            // Arrange
            Routine expiring = CreateRoutine();

            expiring.Id = 1;
            expiring.EndDate =
                DateTime.Today.AddDays(3);

            Routine expired = CreateRoutine();

            expired.Id = 2;
            expired.EndDate =
                DateTime.Today.AddDays(-1);

            Routine future = CreateRoutine();

            future.Id = 3;
            future.EndDate =
                DateTime.Today.AddDays(15);

            Routine limit = CreateRoutine();

            limit.Id = 4;
            limit.EndDate =
                DateTime.Today.AddDays(7);

            repository
                .Setup(r => r.GetRoutinesByTrainer(1))
                .Returns(new List<Routine>
                {
                    future,
                    limit,
                    expired,
                    expiring
                });

            // Act
            List<Routine> result =
                controller.GetExpiringRoutinesByTrainer(
                    1,
                    7
                );

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(4, result[1].Id);
        }

        [Theory]
        [InlineData(0, 7)]
        [InlineData(1, -1)]
        public void GetExpiringRoutinesByTrainer_InvalidData_ReturnsEmpty(
            int trainerId,
            int days)
        {
            // Act
            List<Routine> result =
                controller.GetExpiringRoutinesByTrainer(
                    trainerId,
                    days
                );

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void Constructor_NullRoutineRepository_ThrowsException()
        {
            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new RoutinesController(
                    null!,
                    userRepository.Object
                ));
        }

        [Fact]
        public void Constructor_NullUserRepository_ThrowsException()
        {
            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new RoutinesController(
                    repository.Object,
                    null!
                ));
        }
    }
}