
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
    public class ReportsControllerTest
    {
        private readonly Mock<IUserRepository> users = new();
        private readonly Mock<ITrainerRepository> trainers = new();
        private readonly Mock<IMeasurementRepository> measurements = new();
        private readonly Mock<IVisitRepository> visits = new();
        private readonly Mock<IRoutineRepository> routines = new();

        private readonly ReportsController controller;

        private readonly DateTime start = new(2026, 12, 1);
        private readonly DateTime end = new(2026, 12, 31);

        public ReportsControllerTest()
        {
            users.Setup(x => x.GetUsers())
                .Returns(new List<User>
                {
                    CreateUser(1, "Ana"),
                    CreateUser(2, "Beatriz"),
                    CreateUser(3, "Carlos"),
                    CreateUser(4, "Administrador", "Admin"),
                    CreateUser(5, "Entrenador", "Trainer"),
                    CreateUser(6, "Inactivo", "User", false)
                });

            trainers.Setup(x => x.GetTrainers())
                .Returns(new List<Trainer>
                {
                    new Trainer { Id = 1 }
                });

            measurements.Setup(x => x.GetMeasurements())
                .Returns(new List<Measurement>
                {
                    new Measurement { Id = 1 },
                    new Measurement { Id = 2 }
                });

            routines.Setup(x => x.GetRoutines())
                .Returns(new List<Routine>
                {
                    new Routine { Id = 1 }
                });

            visits.Setup(x => x.GetVisits())
                .Returns(new List<Visit>
                {
                    new Visit(1, 1, start, "Yoga"),
                    new Visit(2, 1, end, "Yoga"),
                    new Visit(3, 2, start.AddDays(1), "Cardio"),
                    new Visit(4, 1, start.AddDays(-1), "Cardio"),
                    new Visit(5, 2, end.AddDays(1), "Yoga")
                });

            controller = new ReportsController(
                users.Object,
                trainers.Object,
                measurements.Object,
                visits.Object,
                routines.Object);
        }

        private static User CreateUser(
            int id,
            string name,
            string role = "User",
            bool active = true)
        {
            return new User
            {
                Id = id,
                Name = name,
                Role = role,
                IsActive = active
            };
        }

        [Fact]
        public void Constructor_NullDependencies_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ReportsController(
                    null!, trainers.Object,
                    measurements.Object,
                    visits.Object, routines.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new ReportsController(
                    users.Object, null!,
                    measurements.Object,
                    visits.Object, routines.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new ReportsController(
                    users.Object, trainers.Object,
                    null!, visits.Object, routines.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new ReportsController(
                    users.Object, trainers.Object,
                    measurements.Object,
                    null!, routines.Object));

            Assert.Throws<ArgumentNullException>(() =>
                new ReportsController(
                    users.Object, trainers.Object,
                    measurements.Object,
                    visits.Object, null!));
        }

        [Fact]
        public void GetGeneralReport_ReturnsRepositoryTotals()
        {
            var result = controller.GetGeneralReport();

            Assert.Equal(6, result.TotalUsers);
            Assert.Equal(1, result.TotalTrainers);
            Assert.Equal(1, result.TotalRoutines);
            Assert.Equal(2, result.TotalMeasurements);
            Assert.Equal(5, result.TotalVisits);
        }

        [Fact]
        public void GetTopVisitors_OrdersByVisitCount()
        {
            var result = controller.GetTopVisitors(start, end);

            Assert.Equal(
                new[] { 1, 2, 3 },
                result.Select(x => x.UserId));

            Assert.Equal(
                new[] { 2, 1, 0 },
                result.Select(x => x.TotalVisits));

            Assert.Equal("Ana", result[0].UserName);
        }

        [Fact]
        public void GetLeastVisitors_IncludesUsersWithoutVisits()
        {
            var result = controller.GetLeastVisitors(start, end);

            Assert.Equal(
                new[] { 3, 2, 1 },
                result.Select(x => x.UserId));

            Assert.Equal(
                new[] { 0, 1, 2 },
                result.Select(x => x.TotalVisits));
        }

        [Fact]
        public void GetTopVisitors_ReturnsMaximumTenUsers()
        {
            users.Setup(x => x.GetUsers())
                .Returns(Enumerable.Range(1, 15)
                    .Select(id => CreateUser(
                        id, $"Usuario {id:D2}"))
                    .ToList());

            var result = controller.GetTopVisitors(start, end);

            Assert.Equal(10, result.Count);
        }

        [Fact]
        public void GetLeastVisitors_ReturnsMaximumTenUsers()
        {
            users.Setup(x => x.GetUsers())
                .Returns(Enumerable.Range(1, 15)
                    .Select(id => CreateUser(
                        id, $"Usuario {id:D2}"))
                    .ToList());

            Assert.Equal(
                10,
                controller.GetLeastVisitors(start, end).Count);
        }

        [Fact]
        public void VisitReports_InvalidDateRange_ReturnsEmpty()
        {
            Assert.Empty(controller.GetTopVisitors(end, start));
            Assert.Empty(controller.GetLeastVisitors(end, start));
            Assert.Empty(controller.GetVisitsByClass(end, start));
        }

        [Fact]
        public void GetVisitsByClass_GroupsAndSorts()
        {
            var result = controller.GetVisitsByClass(start, end);

            Assert.Equal(2, result.Count);
            Assert.Equal("Yoga", result[0].ClassName);
            Assert.Equal(2, result[0].TotalVisits);
            Assert.Equal("Cardio", result[1].ClassName);
            Assert.Equal(1, result[1].TotalVisits);
        }

        [Fact]
        public void GetUserMeasurements_FiltersDatesAndSorts()
        {
            measurements.Setup(x => x.GetMeasurementsByUser(1))
                .Returns(new List<Measurement>
                {
                    new Measurement(3, 1, end, 65, 1.65),
                    new Measurement(1, 1, start, 70, 1.65),
                    new Measurement(2, 1, start.AddDays(10), 68, 1.65),
                    new Measurement(4, 1, start.AddDays(-1), 72, 1.65),
                    new Measurement(5, 1, end.AddDays(1), 64, 1.65)
                });

            var result = controller.GetUserMeasurements(
                1, start, end);

            Assert.Equal(
                new[] { 1, 2, 3 },
                result.Select(x => x.Id));
        }

        [Fact]
        public void GetUserMeasurements_InvalidArguments_ReturnsEmpty()
        {
            Assert.Empty(controller.GetUserMeasurements(
                0, start, end));

            Assert.Empty(controller.GetUserMeasurements(
                1, end, start));
        }

        [Fact]
        public void GetWeightChange_CalculatesDifference()
        {
            measurements.Setup(x => x.GetMeasurementsByUser(1))
                .Returns(new List<Measurement>
                {
                    new Measurement(2, 1, end, 65, 1.65),
                    new Measurement(1, 1, start, 70, 1.65)
                });

            Assert.Equal(
                -5d,
                controller.GetWeightChange(1, start, end));
        }

        [Fact]
        public void GetWeightChange_InsufficientMeasurements_ReturnsZero()
        {
            measurements.Setup(x => x.GetMeasurementsByUser(1))
                .Returns(new List<Measurement>
                {
                    new Measurement(1, 1, start, 70, 1.65)
                });

            Assert.Equal(
                0d,
                controller.GetWeightChange(1, start, end));
        }

        [Fact]
        public void GetLastFiveRoutines_ReturnsLatestFive()
        {
            routines.Setup(x => x.GetRoutinesByUser(1))
                .Returns(Enumerable.Range(1, 8)
                    .Select(id => new Routine
                    {
                        Id = id,
                        StartDate = start.AddDays(id)
                    })
                    .ToList());

            var result = controller.GetLastFiveRoutines(1);

            Assert.Equal(
                new[] { 8, 7, 6, 5, 4 },
                result.Select(x => x.Id));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetLastFiveRoutines_InvalidUser_ReturnsEmpty(
            int id)
        {
            Assert.Empty(controller.GetLastFiveRoutines(id));
        }
    }
}
