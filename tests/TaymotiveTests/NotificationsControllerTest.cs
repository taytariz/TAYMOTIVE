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
    public class NotificationsControllerTest
    {
        private readonly Mock<IRoutineRepository> routineRepository;
        private readonly Mock<IUserRepository> userRepository;
        private readonly Mock<IVisitRepository> visitRepository;
        private readonly Mock<IBadgeRepository> badgeRepository;
        private readonly Mock<IMeasurementRepository> measurementRepository;

        private readonly RoutinesController routinesController;
        private readonly VisitsController visitsController;
        private readonly BadgesController badgesController;
        private readonly MeasurementsController measurementsController;

        private readonly NotificationsController controller;

        private readonly List<User> users = new();
        private readonly List<Routine> routines = new();
        private readonly List<Visit> visits = new();
        private readonly List<Badge> badges = new();
        private readonly List<Measurement> measurements = new();

        private readonly DateTime today = DateTime.Today;

        public NotificationsControllerTest()
        {
            routineRepository = new Mock<IRoutineRepository>();
            userRepository = new Mock<IUserRepository>();
            visitRepository = new Mock<IVisitRepository>();
            badgeRepository = new Mock<IBadgeRepository>();

            measurementRepository =
                new Mock<IMeasurementRepository>();

            ConfigureRepositories();

            routinesController = new RoutinesController(
                routineRepository.Object,
                userRepository.Object);

            visitsController =
                new VisitsController(visitRepository.Object);

            badgesController =
                new BadgesController(badgeRepository.Object);

            measurementsController =
                new MeasurementsController(
                    measurementRepository.Object);

            controller = new NotificationsController(
                routinesController,
                visitsController,
                badgesController,
                measurementsController);

            users.Add(new User
            {
                Id = 1,
                Name = "Usuario de prueba",
                Role = "User",
                IsActive = true,
                Routines = new List<Routine>()
            });
        }

        private void ConfigureRepositories()
        {
            userRepository
                .Setup(r => r.GetUsers())
                .Returns(() => users.ToList());

            userRepository
                .Setup(r => r.GetUserById(It.IsAny<int>()))
                .Returns((int id) =>
                    users.FirstOrDefault(u => u.Id == id));

            routineRepository
                .Setup(r => r.GetRoutinesByUser(It.IsAny<int>()))
                .Returns((int userId) =>
                    users.FirstOrDefault(u => u.Id == userId)
                        ?.Routines.ToList()
                    ?? new List<Routine>());

            routineRepository
                .Setup(r => r.GetRoutinesByTrainer(It.IsAny<int>()))
                .Returns((int trainerId) =>
                    routines.Where(
                        r => r.TrainerId == trainerId)
                    .ToList());

            visitRepository
                .Setup(r => r.GetVisitsByUser(It.IsAny<int>()))
                .Returns((int userId) =>
                    visits.Where(v => v.UserId == userId)
                        .ToList());

            badgeRepository
                .Setup(r => r.GetBadgesByUser(It.IsAny<int>()))
                .Returns((int userId) =>
                    badges.Where(b => b.UserId == userId)
                        .ToList());

            measurementRepository
                .Setup(r => r.GetMeasurements())
                .Returns(() => measurements.ToList());
        }

        private Routine AddRoutine(
            int userId = 1,
            int trainerId = 1,
            int daysUntilEnd = 10,
            string name = "Rutina de prueba")
        {
            Routine routine = new Routine
            {
                Id = routines.Count + 1,
                Name = name,
                Description = "Entrenamiento",
                Duration = 60,
                StartDate = today.AddDays(-10),
                EndDate = today.AddDays(daysUntilEnd),
                TrainerId = trainerId
            };

            routines.Add(routine);

            User? user = users.FirstOrDefault(
                u => u.Id == userId);

            if (user != null)
            {
                user.Routines.Add(routine);
            }

            return routine;
        }

        private void AddBadge(
            string name,
            string type,
            int userId = 1)
        {
            badges.Add(new Badge(
                badges.Count + 1,
                userId,
                name,
                "Insignia de prueba",
                type,
                today));
        }

        private void AddMeasurement(
            int daysAgo,
            int userId = 1)
        {
            measurements.Add(new Measurement(
                measurements.Count + 1,
                userId,
                today.AddDays(-daysAgo),
                70,
                1.70));
        }

        private void AddWeeklyVisits(
            int count,
            int userId = 1)
        {
            for (int i = 0; i < count; i++)
            {
                visits.Add(new Visit(
                    visits.Count + 1,
                    userId,
                    today.AddMinutes(i),
                    "Clase " + i));
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetUserTimeline_InvalidId_ReturnsEmpty(
            int userId)
        {
            Assert.Empty(
                controller.GetUserTimeline(userId));

            routineRepository.Verify(
                r => r.GetRoutinesByUser(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetUserTimeline_NoData_ReturnsEmpty()
        {
            Assert.Empty(controller.GetUserTimeline(1));
        }

        [Fact]
        public void GetUserTimeline_Routine_CreatesNotification()
        {
            Routine routine = AddRoutine();

            Notification notification = Assert.Single(
                controller.GetUserTimeline(1));

            Assert.Equal("Rutina", notification.Type);
            Assert.Equal(1, notification.UserId);

            Assert.Equal(
                "Nueva rutina asignada: " + routine.Name,
                notification.Message);

            Assert.Equal(
                routine.StartDate,
                notification.Date);
        }

        [Fact]
        public void GetUserTimeline_PositiveBadge_CreatesNotification()
        {
            AddBadge("Constancia", "Positiva");

            Notification notification = Assert.Single(
                controller.GetUserTimeline(1));

            Assert.Equal("Positiva", notification.Type);

            Assert.Equal(
                "Has ganado la insignia: Constancia",
                notification.Message);
        }

        [Theory]
        [InlineData("Negativa")]
        [InlineData("negativa")]
        [InlineData("NEGATIVA")]
        public void GetUserTimeline_NegativeBadge_CreatesWarning(
            string type)
        {
            AddBadge("Baja asistencia", type);

            Notification notification = Assert.Single(
                controller.GetUserTimeline(1));

            Assert.Equal(
                "Aviso de mejora: Baja asistencia",
                notification.Message);
        }

        [Fact]
        public void GetUserTimeline_OtherUserBadge_IsIgnored()
        {
            AddBadge("Constancia", "Positiva", 2);

            Assert.Empty(controller.GetUserTimeline(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(4)]
        public void GetUserTimeline_FewerThanFiveVisits_NoRestWarning(
            int count)
        {
            AddWeeklyVisits(count);

            Assert.DoesNotContain(
                controller.GetUserTimeline(1),
                n => n.Type == "Descanso");
        }

        [Theory]
        [InlineData(5)]
        [InlineData(6)]
        [InlineData(10)]
        public void GetUserTimeline_FiveOrMoreVisits_CreatesRestWarning(
            int count)
        {
            AddWeeklyVisits(count);

            Notification notification = Assert.Single(
                controller.GetUserTimeline(1),
                n => n.Type == "Descanso");

            Assert.Equal(
                visits[4].VisitDate,
                notification.Date);

            Assert.Contains(
                "Descanso recomendado",
                notification.Message);
        }

        [Fact]
        public void GetUserTimeline_PreviousWeekVisits_AreIgnored()
        {
            int daysSinceMonday =
                ((int)today.DayOfWeek + 6) % 7;

            DateTime previousWeek =
                today.AddDays(-daysSinceMonday - 1);

            for (int i = 0; i < 5; i++)
            {
                visits.Add(new Visit(
                    i + 1,
                    1,
                    previousWeek,
                    "Clase " + i));
            }

            Assert.Empty(controller.GetUserTimeline(1));
        }

        [Fact]
        public void GetUserTimeline_FutureVisits_AreIgnored()
        {
            for (int i = 0; i < 5; i++)
            {
                visits.Add(new Visit(
                    i + 1,
                    1,
                    today.AddDays(1),
                    "Clase " + i));
            }

            Assert.Empty(controller.GetUserTimeline(1));
        }

        [Fact]
        public void GetUserTimeline_OtherUserVisits_AreIgnored()
        {
            AddWeeklyVisits(5, 2);

            Assert.Empty(controller.GetUserTimeline(1));
        }

        [Fact]
        public void GetUserTimeline_SortsByDateDescending()
        {
            AddRoutine();
            AddBadge("Constancia", "Positiva");
            AddWeeklyVisits(5);

            var result = controller.GetUserTimeline(1);

            Assert.Equal(3, result.Count);

            Assert.Equal(
                result.Select(n => n.Date)
                    .OrderByDescending(d => d),
                result.Select(n => n.Date));
        }

        [Fact]
        public void GetUserTimeline_EqualDates_SortsByMessage()
        {
            AddBadge("Zeta", "Positiva");
            AddBadge("Alfa", "Positiva");

            var result = controller.GetUserTimeline(1);

            Assert.Equal(2, result.Count);

            Assert.Contains("Alfa", result[0].Message);
            Assert.Contains("Zeta", result[1].Message);
        }

        [Fact]
        public void GetUserNotifications_ReturnsMessages()
        {
            AddRoutine();
            AddBadge("Constancia", "Positiva");

            var result = controller.GetUserNotifications(1);

            Assert.Equal(
                controller.GetUserTimeline(1)
                    .Select(n => n.Message),
                result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetTrainerTimeline_InvalidId_ReturnsEmpty(
            int trainerId)
        {
            Assert.Empty(
                controller.GetTrainerTimeline(trainerId));

            routineRepository.Verify(
                r => r.GetRoutinesByTrainer(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetTrainerTimeline_NoAssignments_ReturnsEmpty()
        {
            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(3)]
        [InlineData(7)]
        public void GetTrainerTimeline_ExpiringRoutine_CreatesWarning(
            int days)
        {
            Routine routine = AddRoutine(
                daysUntilEnd: days);

            AddMeasurement(0);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1),
                n => n.Type == "Vencimiento");

            Assert.Equal(
                routine.EndDate,
                notification.Date);

            Assert.Equal(1, notification.UserId);

            Assert.Contains(
                "Usuario de prueba",
                notification.Message);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(8)]
        [InlineData(30)]
        public void GetTrainerTimeline_OutsideNoticePeriod_NoWarning(
            int days)
        {
            AddRoutine(daysUntilEnd: days);

            AddMeasurement(0);

            Assert.DoesNotContain(
                controller.GetTrainerTimeline(1),
                n => n.Type == "Vencimiento");
        }

        [Fact]
        public void GetTrainerTimeline_OtherTrainerRoutine_IsIgnored()
        {
            AddRoutine(
                trainerId: 2,
                daysUntilEnd: 3);

            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Fact]
        public void GetTrainerTimeline_UnknownOwner_UsesDefaultName()
        {
            AddRoutine(
                userId: 999,
                daysUntilEnd: 3);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Contains(
                "Usuario no identificado",
                notification.Message);
        }

        [Fact]
        public void GetTrainerTimeline_NoMeasurements_CreatesFirstNotice()
        {
            AddRoutine();

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Equal("Medición", notification.Type);

            Assert.Contains(
                "primera medición",
                notification.Message);

            Assert.Equal(today, notification.Date);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(15)]
        [InlineData(22)]
        public void GetTrainerTimeline_RecentMeasurement_NoWarning(
            int daysAgo)
        {
            AddRoutine();
            AddMeasurement(daysAgo);

            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Theory]
        [InlineData(23)]
        [InlineData(25)]
        [InlineData(30)]
        public void GetTrainerTimeline_UpcomingMeasurement_CreatesWarning(
            int daysAgo)
        {
            AddRoutine();
            AddMeasurement(daysAgo);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Equal("Medición", notification.Type);

            Assert.Contains(
                "La próxima medición",
                notification.Message);

            Assert.Equal(
                today.AddDays(30 - daysAgo),
                notification.Date);
        }

        [Theory]
        [InlineData(31)]
        [InlineData(45)]
        [InlineData(60)]
        public void GetTrainerTimeline_OverdueMeasurement_CreatesWarning(
            int daysAgo)
        {
            AddRoutine();
            AddMeasurement(daysAgo);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Contains(
                "está pendiente desde",
                notification.Message);

            Assert.Equal(
                today.AddDays(30 - daysAgo),
                notification.Date);
        }

        [Fact]
        public void GetTrainerTimeline_UsesLatestMeasurement()
        {
            AddRoutine();

            AddMeasurement(60);
            AddMeasurement(5);

            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Fact]
        public void GetTrainerTimeline_FutureMeasurement_IsIgnored()
        {
            AddRoutine();

            AddMeasurement(40);
            AddMeasurement(-5);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Contains(
                "está pendiente desde",
                notification.Message);
        }

        [Fact]
        public void GetTrainerTimeline_OtherUserMeasurement_IsIgnored()
        {
            AddRoutine();

            AddMeasurement(5, 2);

            Notification notification = Assert.Single(
                controller.GetTrainerTimeline(1));

            Assert.Contains(
                "primera medición",
                notification.Message);
        }

        [Fact]
        public void GetTrainerTimeline_InactiveUser_IsExcluded()
        {
            users[0].IsActive = false;

            AddRoutine(daysUntilEnd: 3);
            AddMeasurement(40);

            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void GetTrainerTimeline_AdminUser_IsExcluded(
            string role)
        {
            users[0].Role = role;

            AddRoutine(daysUntilEnd: 3);
            AddMeasurement(40);

            Assert.Empty(
                controller.GetTrainerTimeline(1));
        }

        [Fact]
        public void GetTrainerTimeline_MultipleRoutines_OneMeasurementNotice()
        {
            AddRoutine();
            AddRoutine(name: "Segunda rutina");

            AddMeasurement(40);

            Assert.Single(
                controller.GetTrainerTimeline(1),
                n => n.Type == "Medición");
        }

        [Fact]
        public void GetTrainerTimeline_SortsByDateAscending()
        {
            AddRoutine(daysUntilEnd: 5);
            AddRoutine(daysUntilEnd: 2);
            AddMeasurement(40);

            var result =
                controller.GetTrainerTimeline(1);

            Assert.Equal(3, result.Count);

            Assert.Equal(
                result.Select(n => n.Date)
                    .OrderBy(d => d),
                result.Select(n => n.Date));
        }

        [Fact]
        public void GetTrainerTimeline_WithoutMeasurementsController_Works()
        {
            var notifications = new NotificationsController(
                routinesController,
                visitsController,
                badgesController);

            AddRoutine(daysUntilEnd: 3);

            Notification notification = Assert.Single(
                notifications.GetTrainerTimeline(1));

            Assert.Equal(
                "Vencimiento",
                notification.Type);

            measurementRepository.Verify(
                r => r.GetMeasurements(),
                Times.Never);
        }

        [Fact]
        public void Constructor_NullRoutinesController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new NotificationsController(
                    null!,
                    visitsController,
                    badgesController));
        }

        [Fact]
        public void Constructor_NullVisitsController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new NotificationsController(
                    routinesController,
                    null!,
                    badgesController));
        }

        [Fact]
        public void Constructor_NullBadgesController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new NotificationsController(
                    routinesController,
                    visitsController,
                    null!));
        }
    }
}