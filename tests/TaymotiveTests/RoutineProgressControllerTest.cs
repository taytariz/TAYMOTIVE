using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class RoutineProgressControllerTest
    {
        private readonly Mock<IRoutineProgressRepository> repository;

        private readonly RoutineProgressController controller;

        public RoutineProgressControllerTest()
        {
            repository =
                new Mock<IRoutineProgressRepository>();

            controller =
                new RoutineProgressController(
                    repository.Object);
        }

        private static RoutineProgress CreateProgress()
        {
            return new RoutineProgress(
                1,
                1,
                1,
                "Sentadillas",
                30,
                DateTime.Today
            );
        }

        [Fact]
        public void GetProgress_ReturnsRecords()
        {
            repository
                .Setup(r => r.GetProgress())
                .Returns(new List<RoutineProgress>
                {
                    CreateProgress()
                });

            var result = controller.GetProgress();

            Assert.Single(result);

            Assert.Equal(
                "Sentadillas",
                result[0].ExerciseName);
        }

        [Fact]
        public void GetProgress_EmptyRepository_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetProgress())
                .Returns(new List<RoutineProgress>());

            Assert.Empty(controller.GetProgress());
        }

        [Fact]
        public void GetProgressByUser_ReturnsOrderedRecords()
        {
            DateTime today = DateTime.Today;

            repository
                .Setup(r => r.GetProgressByUser(1))
                .Returns(new List<RoutineProgress>
                {
                    new RoutineProgress(
                        1, 1, 1,
                        "Sentadillas", 20,
                        today.AddDays(-2)),

                    new RoutineProgress(
                        2, 1, 1,
                        "Sentadillas", 30,
                        today),

                    new RoutineProgress(
                        3, 1, 1,
                        "Sentadillas", 35,
                        today)
                });

            var result =
                controller.GetProgressByUser(1);

            Assert.Equal(3, result.Count);
            Assert.Equal(3, result[0].Id);
            Assert.Equal(2, result[1].Id);
            Assert.Equal(1, result[2].Id);
        }

        [Fact]
        public void GetProgressByUser_NoRecords_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetProgressByUser(1))
                .Returns(new List<RoutineProgress>());

            Assert.Empty(
                controller.GetProgressByUser(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetProgressByUser_InvalidId_ReturnsEmpty(
            int userId)
        {
            Assert.Empty(
                controller.GetProgressByUser(userId));

            repository.Verify(
                r => r.GetProgressByUser(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetProgressByRoutine_ReturnsOrderedRecords()
        {
            DateTime today = DateTime.Today;

            repository
                .Setup(r => r.GetProgressByRoutine(1, 1))
                .Returns(new List<RoutineProgress>
                {
                    new RoutineProgress(
                        3, 1, 1,
                        "Sentadillas", 40,
                        today),

                    new RoutineProgress(
                        2, 1, 1,
                        "Sentadillas", 30,
                        today.AddDays(-1)),

                    new RoutineProgress(
                        1, 1, 1,
                        "Sentadillas", 20,
                        today.AddDays(-1))
                });

            var result =
                controller.GetProgressByRoutine(1, 1);

            Assert.Equal(3, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(2, result[1].Id);
            Assert.Equal(3, result[2].Id);
        }

        [Fact]
        public void GetProgressByRoutine_NoRecords_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetProgressByRoutine(1, 1))
                .Returns(new List<RoutineProgress>());

            Assert.Empty(
                controller.GetProgressByRoutine(1, 1));
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-1, 1)]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        public void GetProgressByRoutine_InvalidIds_ReturnsEmpty(
            int userId,
            int routineId)
        {
            Assert.Empty(
                controller.GetProgressByRoutine(
                    userId, routineId));

            repository.Verify(
                r => r.GetProgressByRoutine(
                    It.IsAny<int>(),
                    It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void AddProgress_ValidData_SavesRecord()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ExerciseName =
                "  Sentadillas  ";

            repository
                .Setup(r => r.AddProgress(progress))
                .Returns(true);

            controller.AddProgress(progress);

            Assert.Equal(
                "Sentadillas",
                progress.ExerciseName);

            repository.Verify(
                r => r.AddProgress(progress),
                Times.Once);
        }

        [Fact]
        public void AddProgress_ZeroWeight_IsAllowed()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.Weight = 0;

            repository
                .Setup(r => r.AddProgress(progress))
                .Returns(true);

            controller.AddProgress(progress);

            repository.Verify(
                r => r.AddProgress(progress),
                Times.Once);
        }

        [Fact]
        public void AddProgress_PastDate_IsAllowed()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ProgressDate =
                DateTime.Today.AddDays(-5);

            repository
                .Setup(r => r.AddProgress(progress))
                .Returns(true);

            controller.AddProgress(progress);

            repository.Verify(
                r => r.AddProgress(progress),
                Times.Once);
        }

        [Fact]
        public void AddProgress_NullRecord_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                controller.AddProgress(null!));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void AddProgress_InvalidUser_Throws(
            int userId)
        {
            RoutineProgress progress =
                CreateProgress();

            progress.UserId = userId;

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void AddProgress_InvalidRoutine_Throws(
            int routineId)
        {
            RoutineProgress progress =
                CreateProgress();

            progress.RoutineId = routineId;

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void AddProgress_InvalidExercise_Throws(
            string? exerciseName)
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ExerciseName = exerciseName!;

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Fact]
        public void AddProgress_LongExerciseName_Throws()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ExerciseName =
                new string('A', 151);

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));
        }

        [Fact]
        public void AddProgress_MaximumExerciseLength_IsAllowed()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ExerciseName =
                new string('A', 150);

            repository
                .Setup(r => r.AddProgress(progress))
                .Returns(true);

            controller.AddProgress(progress);

            repository.Verify(
                r => r.AddProgress(progress),
                Times.Once);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void AddProgress_InvalidWeight_Throws(
            double weight)
        {
            RoutineProgress progress =
                CreateProgress();

            progress.Weight = weight;

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Fact]
        public void AddProgress_FutureDate_Throws()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ProgressDate =
                DateTime.Today.AddDays(1);

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));

            repository.Verify(
                r => r.AddProgress(
                    It.IsAny<RoutineProgress>()),
                Times.Never);
        }

        [Fact]
        public void AddProgress_DefaultDate_Throws()
        {
            RoutineProgress progress =
                CreateProgress();

            progress.ProgressDate = default;

            Assert.Throws<ArgumentException>(() =>
                controller.AddProgress(progress));
        }

        [Fact]
        public void AddProgress_RepositoryFailure_Throws()
        {
            RoutineProgress progress =
                CreateProgress();

            repository
                .Setup(r => r.AddProgress(progress))
                .Returns(false);

            Assert.Throws<InvalidOperationException>(() =>
                controller.AddProgress(progress));
        }

        [Fact]
        public void DeleteProgress_ExistingRecord_ReturnsTrue()
        {
            repository
                .Setup(r => r.DeleteProgress(1, 1))
                .Returns(true);

            Assert.True(
                controller.DeleteProgress(1, 1));

            repository.Verify(
                r => r.DeleteProgress(1, 1),
                Times.Once);
        }

        [Fact]
        public void DeleteProgress_UnknownRecord_ReturnsFalse()
        {
            repository
                .Setup(r => r.DeleteProgress(999, 1))
                .Returns(false);

            Assert.False(
                controller.DeleteProgress(999, 1));
        }

        [Fact]
        public void DeleteProgress_DifferentUser_ReturnsFalse()
        {
            repository
                .Setup(r => r.DeleteProgress(1, 2))
                .Returns(false);

            Assert.False(
                controller.DeleteProgress(1, 2));

            repository.Verify(
                r => r.DeleteProgress(1, 2),
                Times.Once);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-1, 1)]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        public void DeleteProgress_InvalidIds_ReturnsFalse(
            int progressId,
            int userId)
        {
            Assert.False(
                controller.DeleteProgress(
                    progressId,
                    userId));

            repository.Verify(
                r => r.DeleteProgress(
                    It.IsAny<int>(),
                    It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void Constructor_NullRepository_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new RoutineProgressController(
                    (IRoutineProgressRepository)null!));
        }
    }
}