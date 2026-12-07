using System;
using System.Linq;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class BadgeRulesControllerTest
    {
        private readonly Mock<IBadgeRepository> badgeRepository;
        private readonly Mock<IVisitRepository> visitRepository;
        private readonly Mock<IFitnessGoalRepository> goalRepository;
        private readonly Mock<IUserRepository> userRepository;
        private readonly Mock<IMeasurementRepository> measurementRepository;

        private readonly BadgesController badgesController;
        private readonly VisitsController visitsController;
        private readonly FitnessGoalsController goalsController;
        private readonly UsersController usersController;
        private readonly MeasurementsController measurementsController;

        private readonly BadgeRulesController controller;

        private readonly List<Badge> badges;
        private readonly List<User> users;
        private readonly List<Visit> visits;
        private readonly List<FitnessGoal> goals;
        private readonly List<Measurement> measurements;

        public BadgeRulesControllerTest()
        {
            badges = new List<Badge>();
            users = new List<User>();
            visits = new List<Visit>();
            goals = new List<FitnessGoal>();
            measurements = new List<Measurement>();

            badgeRepository = new Mock<IBadgeRepository>();
            visitRepository = new Mock<IVisitRepository>();
            goalRepository = new Mock<IFitnessGoalRepository>();
            userRepository = new Mock<IUserRepository>();

            measurementRepository =
                new Mock<IMeasurementRepository>();

            ConfigureRepositories();

            users.Add(new User
            {
                Id = 1,
                Name = "Usuario de prueba",
                Role = "User",
                IsActive = true
            });

            badgesController =
                new BadgesController(badgeRepository.Object);

            visitsController =
                new VisitsController(visitRepository.Object);

            goalsController =
                new FitnessGoalsController(goalRepository.Object);

            usersController =
                new UsersController(userRepository.Object);

            measurementsController =
                new MeasurementsController(
                    measurementRepository.Object);

            controller = new BadgeRulesController(
                badgesController,
                visitsController,
                goalsController,
                usersController,
                measurementsController);
        }

        private void ConfigureRepositories()
        {
            badgeRepository
                .Setup(r => r.GetBadges())
                .Returns(() => badges.ToList());

            badgeRepository
                .Setup(r => r.GetBadgesByUser(
                    It.IsAny<int>()))
                .Returns((int userId) =>
                    badges
                        .Where(b => b.UserId == userId)
                        .ToList());

            badgeRepository
                .Setup(r => r.HasBadge(
                    It.IsAny<int>(),
                    It.IsAny<string>()))
                .Returns((int userId, string name) =>
                    badges.Any(b =>
                        b.UserId == userId &&
                        string.Equals(
                            b.Name,
                            name,
                            StringComparison.OrdinalIgnoreCase)));

            badgeRepository
                .Setup(r => r.AddBadge(It.IsAny<Badge>()))
                .Returns((Badge badge) =>
                {
                    badge.Id = badges
                        .Select(b => b.Id)
                        .DefaultIfEmpty(0)
                        .Max() + 1;

                    badges.Add(badge);

                    return true;
                });

            badgeRepository
                .Setup(r => r.DeleteBadge(It.IsAny<int>()))
                .Returns((int id) =>
                    badges.RemoveAll(b => b.Id == id) > 0);

            visitRepository
                .Setup(r => r.GetVisits())
                .Returns(() => visits.ToList());

            visitRepository
                .Setup(r => r.GetVisitsByUser(
                    It.IsAny<int>()))
                .Returns((int userId) =>
                    visits
                        .Where(v => v.UserId == userId)
                        .ToList());

            goalRepository
                .Setup(r => r.GetGoalsByUser(
                    It.IsAny<int>()))
                .Returns((int userId) =>
                    goals
                        .Where(g => g.UserId == userId)
                        .ToList());

            userRepository
                .Setup(r => r.GetUsers())
                .Returns(() => users.ToList());

            userRepository
                .Setup(r => r.GetUserById(
                    It.IsAny<int>()))
                .Returns((int userId) =>
                    users.FirstOrDefault(
                        u => u.Id == userId));

            measurementRepository
                .Setup(r => r.GetMeasurementsByUser(
                    It.IsAny<int>()))
                .Returns((int userId) =>
                    measurements
                        .Where(m => m.UserId == userId)
                        .ToList());
        }

        private void AddVisits(int userId, int count)
        {
            for (int i = 0; i < count; i++)
            {
                visits.Add(new Visit(
                    visits.Count + 1,
                    userId,
                    DateTime.Today.AddDays(-i),
                    "Entrenamiento"));
            }
        }

        private void AddExistingBadge(
            int userId,
            string name)
        {
            badges.Add(new Badge(
                badges
                    .Select(b => b.Id)
                    .DefaultIfEmpty(0)
                    .Max() + 1,
                userId,
                name,
                "Insignia existente",
                "Negativa",
                DateTime.Today));
        }

        private bool HasBadge(
            string name,
            int userId = 1)
        {
            return badges.Any(b =>
                b.UserId == userId &&
                string.Equals(
                    b.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase));
        }

        private void AddRegularUsers(int count)
        {
            for (int i = 2; i <= count + 1; i++)
            {
                users.Add(new User
                {
                    Id = i,
                    Name = "Usuario " + i,
                    Role = "User",
                    IsActive = true
                });
            }
        }

        private void AddGoal(
            int userId,
            bool completed,
            int daysUntilEnd)
        {
            goals.Add(new FitnessGoal
            {
                Id = goals.Count + 1,
                UserId = userId,
                GoalType = "Objetivo de prueba",
                InitialValue = 10,
                TargetValue = 20,
                CurrentValue = completed ? 20 : 10,
                StartDate = DateTime.Today.AddDays(-60),
                EndDate = DateTime.Today.AddDays(daysUntilEnd),
                IsCompleted = completed
            });
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void EvaluateUserBadges_InvalidUser_DoesNothing(
            int userId)
        {
            controller.EvaluateUserBadges(userId);

            Assert.Empty(badges);

            userRepository.Verify(
                r => r.GetUserById(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void EvaluateUserBadges_UnknownUser_DoesNothing()
        {
            controller.EvaluateUserBadges(999);

            Assert.Empty(badges);

            visitRepository.Verify(
                r => r.GetVisits(),
                Times.Never);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("PaymentAdmin")]
        public void EvaluateUserBadges_Admin_RemovesAttendanceBadges(
            string role)
        {
            users[0].Role = role;

            AddExistingBadge(1, "Baja asistencia");

            AddExistingBadge(
                1,
                "Progreso desactualizado");

            AddVisits(1, 10);

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Baja asistencia"));

            Assert.False(
                HasBadge("Progreso desactualizado"));

            Assert.False(HasBadge("Primera visita"));
            Assert.False(HasBadge("Constancia"));
        }

        [Fact]
        public void EvaluateUserBadges_InactiveUser_DoesNothing()
        {
            users[0].IsActive = false;

            AddVisits(1, 10);

            controller.EvaluateUserBadges(1);

            Assert.Empty(badges);
        }

        [Fact]
        public void EvaluateUserBadges_NoVisits_NoPositiveBadge()
        {
            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Primera visita"));
            Assert.False(HasBadge("Constancia"));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(4)]
        public void EvaluateUserBadges_FirstVisit_AwardsBadge(
            int count)
        {
            AddVisits(1, count);

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Primera visita"));

            Assert.False(HasBadge("Constancia"));
        }

        [Theory]
        [InlineData(5)]
        [InlineData(10)]
        public void EvaluateUserBadges_FiveVisits_AwardsBothBadges(
            int count)
        {
            AddVisits(1, count);

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Primera visita"));
            Assert.True(HasBadge("Constancia"));

            Assert.All(
                badges.Where(b =>
                    b.Name == "Primera visita" ||
                    b.Name == "Constancia"),
                b => Assert.Equal(
                    "Positiva",
                    b.BadgeType));
        }

        [Fact]
        public void EvaluateUserBadges_OtherUserVisits_AreIgnored()
        {
            AddVisits(2, 10);

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Primera visita"));
            Assert.False(HasBadge("Constancia"));
        }

        [Fact]
        public void EvaluateUserBadges_RepeatedEvaluation_NoDuplicates()
        {
            AddVisits(1, 5);

            controller.EvaluateUserBadges(1);

            int initialCount = badges.Count;

            controller.EvaluateUserBadges(1);

            Assert.Equal(initialCount, badges.Count);

            Assert.Single(badges.Where(
                b => b.Name == "Constancia"));
        }

        [Fact]
        public void EvaluateUserBadges_CompletedGoal_AwardsBadge()
        {
            AddGoal(1, true, 10);

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Meta cumplida"));
            Assert.False(HasBadge("Meta incumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_ExpiredGoal_AwardsNegativeBadge()
        {
            AddGoal(1, false, -1);

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Meta incumplida"));

            Badge badge = Assert.Single(
                badges.Where(
                    b => b.Name == "Meta incumplida"));

            Assert.Equal("Negativa", badge.BadgeType);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(30)]
        public void EvaluateUserBadges_ActiveGoal_NoPenalty(
            int daysUntilEnd)
        {
            AddGoal(1, false, daysUntilEnd);

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta incumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_CompletedExpiredGoal_NoPenalty()
        {
            AddGoal(1, true, -5);

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Meta cumplida"));
            Assert.False(HasBadge("Meta incumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_GoalRecovered_RemovesPenalty()
        {
            AddExistingBadge(1, "Meta incumplida");

            AddGoal(1, true, -5);

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta incumplida"));
            Assert.True(HasBadge("Meta cumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_NoGoals_RemovesPreviousPenalty()
        {
            AddExistingBadge(1, "Meta incumplida");

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta incumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_OtherUserGoal_IsIgnored()
        {
            AddGoal(2, true, 10);

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta cumplida"));
        }

        [Fact]
        public void EvaluateUserBadges_LowAttendance_AwardsBadge()
        {
            AddRegularUsers(11);

            for (int i = 2; i <= 12; i++)
            {
                AddVisits(i, 5);
            }

            controller.EvaluateUserBadges(1);

            Assert.True(HasBadge("Baja asistencia"));
        }

        [Fact]
        public void EvaluateUserBadges_HighAttendance_RemovesBadge()
        {
            AddRegularUsers(11);

            AddVisits(1, 20);

            AddExistingBadge(1, "Baja asistencia");

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Baja asistencia"));
        }

        [Fact]
        public void EvaluateUserBadges_EqualVisits_UsesUserId()
        {
            AddRegularUsers(10);

            controller.EvaluateUserBadges(1);

            controller.EvaluateUserBadges(11);

            Assert.True(HasBadge("Baja asistencia", 1));

            Assert.False(
                HasBadge("Baja asistencia", 11));
        }

        [Fact]
        public void EvaluateUserBadges_AdminsExcludedFromRanking()
        {
            AddRegularUsers(10);

            users[0].Role = "Admin";
            users[1].Role = "PaymentAdmin";

            controller.EvaluateUserBadges(11);

            Assert.True(
                HasBadge("Baja asistencia", 11));
        }

        [Fact]
        public void EvaluateUserBadges_InactiveUsersExcludedFromRanking()
        {
            AddRegularUsers(10);

            users[0].IsActive = false;

            controller.EvaluateUserBadges(11);

            Assert.True(
                HasBadge("Baja asistencia", 11));
        }

        [Fact]
        public void EvaluateUserBadges_NoMeasurements_NoPenalty()
        {
            controller.EvaluateUserBadges(1);

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Fact]
        public void EvaluateUserBadges_NoMeasurements_RemovesPenalty()
        {
            AddExistingBadge(
                1,
                "Progreso desactualizado");

            controller.EvaluateUserBadges(1);

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Theory]
        [InlineData(31)]
        [InlineData(60)]
        public void EvaluateUserBadges_OldMeasurement_AwardsPenalty(
            int days)
        {
            measurements.Add(new Measurement(
                1,
                1,
                DateTime.Today.AddDays(-days),
                70,
                1.70));

            controller.EvaluateUserBadges(1);

            Assert.True(
                HasBadge("Progreso desactualizado"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(15)]
        [InlineData(30)]
        public void EvaluateUserBadges_RecentMeasurement_NoPenalty(
            int days)
        {
            measurements.Add(new Measurement(
                1,
                1,
                DateTime.Today.AddDays(-days),
                70,
                1.70));

            controller.EvaluateUserBadges(1);

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Fact]
        public void EvaluateUserBadges_UpdatedMeasurement_RemovesPenalty()
        {
            AddExistingBadge(
                1,
                "Progreso desactualizado");

            measurements.Add(new Measurement(
                1,
                1,
                DateTime.Today.AddDays(-60),
                70,
                1.70));

            measurements.Add(new Measurement(
                2,
                1,
                DateTime.Today,
                68,
                1.70));

            controller.EvaluateUserBadges(1);

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Fact]
        public void EvaluateUserBadges_OtherUserMeasurement_IsIgnored()
        {
            measurements.Add(new Measurement(
                1,
                2,
                DateTime.Today.AddDays(-60),
                70,
                1.70));

            controller.EvaluateUserBadges(1);

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Fact]
        public void EvaluateUserBadges_WithoutOptionalControllers_Works()
        {
            var rules = new BadgeRulesController(
                badgesController,
                visitsController,
                goalsController);

            AddVisits(1, 5);

            AddGoal(1, true, 10);

            rules.EvaluateUserBadges(1);

            Assert.True(HasBadge("Primera visita"));
            Assert.True(HasBadge("Constancia"));
            Assert.True(HasBadge("Meta cumplida"));

            Assert.False(HasBadge("Baja asistencia"));

            Assert.False(
                HasBadge("Progreso desactualizado"));
        }

        [Fact]
        public void EvaluateUserBadges_RemovalPreservesOtherUsers()
        {
            AddExistingBadge(1, "Meta incumplida");

            AddExistingBadge(2, "Meta incumplida");

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta incumplida", 1));

            Assert.True(HasBadge("Meta incumplida", 2));
        }

        [Fact]
        public void EvaluateUserBadges_RemovalIgnoresCase()
        {
            AddExistingBadge(1, "META INCUMPLIDA");

            controller.EvaluateUserBadges(1);

            Assert.False(HasBadge("Meta incumplida"));
        }

        [Fact]
        public void Constructor_NullBadgesController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BadgeRulesController(
                    null!,
                    visitsController,
                    goalsController));
        }

        [Fact]
        public void Constructor_NullVisitsController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BadgeRulesController(
                    badgesController,
                    null!,
                    goalsController));
        }

        [Fact]
        public void Constructor_NullGoalsController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BadgeRulesController(
                    badgesController,
                    visitsController,
                    null!));
        }
    }
}