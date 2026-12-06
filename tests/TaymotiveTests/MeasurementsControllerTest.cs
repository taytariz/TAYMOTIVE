using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class MeasurementsControllerTest
    {
        private readonly Mock<IMeasurementRepository> repository;
        private readonly MeasurementsController controller;

        public MeasurementsControllerTest()
        {
            repository =
                new Mock<IMeasurementRepository>();

            controller =
                new MeasurementsController(
                    repository.Object);
        }

        private static Measurement CreateMeasurement()
        {
            return new Measurement(
                1,
                1,
                DateTime.Today,
                70,
                1.70
            );
        }

        [Fact]
        public void GetMeasurements_ReturnsMeasurements()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurements())
                .Returns(new List<Measurement>
                {
                    CreateMeasurement()
                });

            // Act
            List<Measurement> result =
                controller.GetMeasurements();

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
        }

        [Fact]
        public void GetMeasurements_EmptyRepository_ReturnsEmpty()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurements())
                .Returns(new List<Measurement>());

            // Act
            List<Measurement> result =
                controller.GetMeasurements();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetMeasurementsByUser_ReturnsOrderedMeasurements()
        {
            // Arrange
            Measurement oldMeasurement =
                new Measurement(
                    1, 1,
                    DateTime.Today.AddDays(-10),
                    75, 1.70);

            Measurement recentMeasurement =
                new Measurement(
                    2, 1,
                    DateTime.Today,
                    70, 1.70);

            repository
                .Setup(r => r.GetMeasurementsByUser(1))
                .Returns(new List<Measurement>
                {
                    oldMeasurement,
                    recentMeasurement
                });

            // Act
            List<Measurement> result =
                controller.GetMeasurementsByUser(1);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].Id);
            Assert.Equal(1, result[1].Id);
        }

        [Fact]
        public void GetMeasurementsByUser_NoMeasurements_ReturnsEmpty()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurementsByUser(1))
                .Returns(new List<Measurement>());

            // Act
            List<Measurement> result =
                controller.GetMeasurementsByUser(1);

            // Assert
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetMeasurementsByUser_InvalidId_ReturnsEmpty(
            int userId)
        {
            // Act
            List<Measurement> result =
                controller.GetMeasurementsByUser(userId);

            // Assert
            Assert.Empty(result);

            repository.Verify(
                r => r.GetMeasurementsByUser(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void GetMeasurementById_ExistingMeasurement_ReturnsMeasurement()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurementById(1))
                .Returns(CreateMeasurement());

            // Act
            Measurement? result =
                controller.GetMeasurementById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public void GetMeasurementById_UnknownMeasurement_ReturnsNull()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurementById(999))
                .Returns((Measurement?)null);

            // Act
            Measurement? result =
                controller.GetMeasurementById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void RegisterMeasurement_ValidData_ReturnsTrue()
        {
            // Arrange
            DateTime date = DateTime.Today;

            repository
                .Setup(r => r.AddMeasurement(
                    It.IsAny<Measurement>()))
                .Returns(true);

            // Act
            bool result =
                controller.RegisterMeasurement(
                    1, date, 70, 1.70);

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.AddMeasurement(
                    It.Is<Measurement>(m =>
                        m.UserId == 1 &&
                        m.MeasurementDate == date &&
                        m.Weight == 70 &&
                        m.Height == 1.70 &&
                        Math.Abs(
                            m.BMI - (70 / (1.70 * 1.70))
                        ) < 0.000001)),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0, 70, 1.70)]
        [InlineData(-1, 70, 1.70)]
        [InlineData(1, 0, 1.70)]
        [InlineData(1, -5, 1.70)]
        [InlineData(1, 70, 0)]
        [InlineData(1, 70, -1)]
        [InlineData(1, double.NaN, 1.70)]
        [InlineData(1, double.PositiveInfinity, 1.70)]
        [InlineData(1, 70, double.NaN)]
        [InlineData(1, 70, double.PositiveInfinity)]
        [InlineData(1, 70, double.Epsilon)]
        [InlineData(1, 70, double.MaxValue)]
        public void RegisterMeasurement_InvalidData_ReturnsFalse(
            int userId,
            double weight,
            double height)
        {
            // Act
            bool result =
                controller.RegisterMeasurement(
                    userId,
                    DateTime.Today,
                    weight,
                    height
                );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.AddMeasurement(
                    It.IsAny<Measurement>()),
                Times.Never
            );
        }

        [Fact]
        public void RegisterMeasurement_RepositoryFailure_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.AddMeasurement(
                    It.IsAny<Measurement>()))
                .Returns(false);

            // Act
            bool result =
                controller.RegisterMeasurement(
                    1, DateTime.Today, 70, 1.70);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void UpdateMeasurement_ValidData_RecalculatesBMI()
        {
            // Arrange
            Measurement measurement =
                CreateMeasurement();

            DateTime newDate =
                DateTime.Today.AddDays(1);

            repository
                .Setup(r => r.GetMeasurementById(1))
                .Returns(measurement);

            repository
                .Setup(r => r.UpdateMeasurement(measurement))
                .Returns(true);

            // Act
            bool result =
                controller.UpdateMeasurement(
                    1, 2, newDate, 80, 1.80);

            // Assert
            Assert.True(result);
            Assert.Equal(2, measurement.UserId);
            Assert.Equal(newDate, measurement.MeasurementDate);
            Assert.Equal(80.0, measurement.Weight);
            Assert.Equal(1.80, measurement.Height);

            Assert.Equal(
                80 / (1.80 * 1.80),
                measurement.BMI,
                6
            );

            repository.Verify(
                r => r.UpdateMeasurement(measurement),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0, 1, 70, 1.70)]
        [InlineData(-1, 1, 70, 1.70)]
        [InlineData(1, 0, 70, 1.70)]
        [InlineData(1, -1, 70, 1.70)]
        [InlineData(1, 1, 0, 1.70)]
        [InlineData(1, 1, -5, 1.70)]
        [InlineData(1, 1, 70, 0)]
        [InlineData(1, 1, 70, -1)]
        [InlineData(1, 1, double.NaN, 1.70)]
        [InlineData(1, 1, 70, double.PositiveInfinity)]
        public void UpdateMeasurement_InvalidData_ReturnsFalse(
            int id,
            int userId,
            double weight,
            double height)
        {
            // Act
            bool result =
                controller.UpdateMeasurement(
                    id,
                    userId,
                    DateTime.Today,
                    weight,
                    height
                );

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.UpdateMeasurement(
                    It.IsAny<Measurement>()),
                Times.Never
            );
        }

        [Fact]
        public void UpdateMeasurement_UnknownMeasurement_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.GetMeasurementById(999))
                .Returns((Measurement?)null);

            // Act
            bool result =
                controller.UpdateMeasurement(
                    999, 1, DateTime.Today, 70, 1.70);

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.UpdateMeasurement(
                    It.IsAny<Measurement>()),
                Times.Never
            );
        }

        [Fact]
        public void UpdateMeasurement_RepositoryFailure_ReturnsFalse()
        {
            // Arrange
            Measurement measurement =
                CreateMeasurement();

            repository
                .Setup(r => r.GetMeasurementById(1))
                .Returns(measurement);

            repository
                .Setup(r => r.UpdateMeasurement(measurement))
                .Returns(false);

            // Act
            bool result =
                controller.UpdateMeasurement(
                    1, 1, DateTime.Today, 80, 1.80);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void DeleteMeasurement_ExistingMeasurement_ReturnsTrue()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteMeasurement(1))
                .Returns(true);

            // Act
            bool result =
                controller.DeleteMeasurement(1);

            // Assert
            Assert.True(result);

            repository.Verify(
                r => r.DeleteMeasurement(1),
                Times.Once
            );
        }

        [Fact]
        public void DeleteMeasurement_UnknownMeasurement_ReturnsFalse()
        {
            // Arrange
            repository
                .Setup(r => r.DeleteMeasurement(999))
                .Returns(false);

            // Act
            bool result =
                controller.DeleteMeasurement(999);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteMeasurement_InvalidId_ReturnsFalse(
            int id)
        {
            // Act
            bool result =
                controller.DeleteMeasurement(id);

            // Assert
            Assert.False(result);

            repository.Verify(
                r => r.DeleteMeasurement(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new MeasurementsController(
                    (IMeasurementRepository)null!
                ));
        }
    }
}