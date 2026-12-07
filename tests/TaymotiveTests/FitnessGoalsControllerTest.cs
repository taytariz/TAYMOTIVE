using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class FitnessGoalsControllerTest
    {
        private readonly Mock<IFitnessGoalRepository> repository;
        private readonly FitnessGoalsController controller;

        private static readonly DateTime StartDate =
            new DateTime(2026, 12, 1);

        private static readonly DateTime EndDate =
            new DateTime(2026, 12, 31);

        public FitnessGoalsControllerTest()
        {
            repository =
                new Mock<IFitnessGoalRepository>();

            controller =
                new FitnessGoalsController(repository.Object);
        }

        private static FitnessGoal CreateGoal()
        {
            return new FitnessGoal(
                1,
                1,
                "Disminuir peso",
                80,
                70,
                StartDate,
                EndDate
            );
        }

        [Fact]
        public void GetGoals_ReturnsGoals()
        {
            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal>
                {
                    CreateGoal()
                });

            Assert.Single(controller.GetGoals());
        }

        [Fact]
        public void GetGoals_EmptyRepository_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal>());

            Assert.Empty(controller.GetGoals());
        }

        [Fact]
        public void GetGoalsByUser_ReturnsOrderedGoals()
        {
            FitnessGoal first = CreateGoal();
            FitnessGoal second = CreateGoal();

            second.Id = 2;
            second.EndDate = EndDate.AddDays(-5);

            repository
                .Setup(r => r.GetGoalsByUser(1))
                .Returns(new List<FitnessGoal>
                {
                    first,
                    second
                });

            var result = controller.GetGoalsByUser(1);

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].Id);
            Assert.Equal(1, result[1].Id);
        }

        [Fact]
        public void GetGoalsByUser_NoGoals_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetGoalsByUser(1))
                .Returns(new List<FitnessGoal>());

            Assert.Empty(controller.GetGoalsByUser(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetGoalsByUser_InvalidId_ReturnsEmpty(
            int userId)
        {
            Assert.Empty(
                controller.GetGoalsByUser(userId));

            repository.Verify(
                r => r.GetGoalsByUser(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetGoalById_ExistingGoal_ReturnsGoal()
        {
            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(CreateGoal());

            Assert.NotNull(controller.GetGoalById(1));
        }

        [Fact]
        public void GetGoalById_UnknownGoal_ReturnsNull()
        {
            repository
                .Setup(r => r.GetGoalById(999))
                .Returns((FitnessGoal?)null);

            Assert.Null(controller.GetGoalById(999));
        }

        [Fact]
        public void RegisterGoal_ValidData_ReturnsTrue()
        {
            repository
                .Setup(r => r.AddGoal(It.IsAny<FitnessGoal>()))
                .Returns(true);

            bool result = controller.RegisterGoal(
                1,
                "  Disminuir peso  ",
                80,
                70,
                StartDate,
                EndDate
            );

            Assert.True(result);

            repository.Verify(
                r => r.AddGoal(
                    It.Is<FitnessGoal>(g =>
                        g.UserId == 1 &&
                        g.GoalType == "Disminuir peso" &&
                        g.InitialValue == 80 &&
                        g.TargetValue == 70 &&
                        g.CurrentValue == 80 &&
                        !g.IsCompleted)),
                Times.Once);
        }

        [Fact]
        public void RegisterGoal_EqualValues_IsCompleted()
        {
            repository
                .Setup(r => r.AddGoal(It.IsAny<FitnessGoal>()))
                .Returns(true);

            Assert.True(controller.RegisterGoal(
                1, "Mantener peso", 70, 70,
                StartDate, EndDate));

            repository.Verify(
                r => r.AddGoal(
                    It.Is<FitnessGoal>(g => g.IsCompleted)),
                Times.Once);
        }

        [Theory]
        [InlineData(0, "Peso", 80, 70)]
        [InlineData(-1, "Peso", 80, 70)]
        [InlineData(1, "", 80, 70)]
        [InlineData(1, " ", 80, 70)]
        [InlineData(1, "Peso", -1, 70)]
        [InlineData(1, "Peso", 80, -1)]
        [InlineData(1, "Peso", double.NaN, 70)]
        [InlineData(1, "Peso", 80, double.NaN)]
        [InlineData(1, "Peso", double.PositiveInfinity, 70)]
        [InlineData(1, "Peso", 80, double.PositiveInfinity)]
        public void RegisterGoal_InvalidData_ReturnsFalse(
            int userId,
            string goalType,
            double initialValue,
            double targetValue)
        {
            Assert.False(controller.RegisterGoal(
                userId,
                goalType,
                initialValue,
                targetValue,
                StartDate,
                EndDate));

            repository.Verify(
                r => r.AddGoal(It.IsAny<FitnessGoal>()),
                Times.Never);
        }

        [Fact]
        public void RegisterGoal_LongGoalType_ReturnsFalse()
        {
            Assert.False(controller.RegisterGoal(
                1,
                new string('A', 101),
                80,
                70,
                StartDate,
                EndDate));
        }

        [Fact]
        public void RegisterGoal_InvalidDates_ReturnsFalse()
        {
            Assert.False(controller.RegisterGoal(
                1, "Peso", 80, 70,
                EndDate, StartDate));
        }

        [Fact]
        public void RegisterGoal_RepositoryFailure_ReturnsFalse()
        {
            repository
                .Setup(r => r.AddGoal(It.IsAny<FitnessGoal>()))
                .Returns(false);

            Assert.False(controller.RegisterGoal(
                1, "Peso", 80, 70,
                StartDate, EndDate));
        }

        [Fact]
        public void UpdateGoal_ValidData_ReturnsTrue()
        {
            FitnessGoal goal = CreateGoal();
            goal.UpdateProgress(75);

            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(goal);

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(true);

            bool result = controller.UpdateGoal(
                1, 2, "  Peso actualizado  ",
                80, 75, StartDate, EndDate);

            Assert.True(result);
            Assert.Equal(2, goal.UserId);
            Assert.Equal("Peso actualizado", goal.GoalType);
            Assert.Equal(75.0, goal.TargetValue);
            Assert.Equal(75.0, goal.CurrentValue);
            Assert.True(goal.IsCompleted);
        }

        [Theory]
        [InlineData(0, 1, "Peso", 80, 70)]
        [InlineData(-1, 1, "Peso", 80, 70)]
        [InlineData(1, 0, "Peso", 80, 70)]
        [InlineData(1, 1, "", 80, 70)]
        [InlineData(1, 1, "Peso", -1, 70)]
        [InlineData(1, 1, "Peso", 80, -1)]
        public void UpdateGoal_InvalidData_ReturnsFalse(
            int id,
            int userId,
            string goalType,
            double initialValue,
            double targetValue)
        {
            Assert.False(controller.UpdateGoal(
                id,
                userId,
                goalType,
                initialValue,
                targetValue,
                StartDate,
                EndDate));

            repository.Verify(
                r => r.UpdateGoal(It.IsAny<FitnessGoal>()),
                Times.Never);
        }

        [Fact]
        public void UpdateGoal_UnknownGoal_ReturnsFalse()
        {
            repository
                .Setup(r => r.GetGoalById(999))
                .Returns((FitnessGoal?)null);

            Assert.False(controller.UpdateGoal(
                999, 1, "Peso", 80, 70,
                StartDate, EndDate));
        }

        [Fact]
        public void UpdateGoal_RepositoryFailure_ReturnsFalse()
        {
            FitnessGoal goal = CreateGoal();

            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(goal);

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(false);

            Assert.False(controller.UpdateGoal(
                1, 1, "Peso", 80, 70,
                StartDate, EndDate));
        }

        [Theory]
        [InlineData(80, 0, false)]
        [InlineData(75, 50, false)]
        [InlineData(70, 100, true)]
        [InlineData(65, 100, true)]
        [InlineData(85, 0, false)]
        public void UpdateGoalProgress_CalculatesProgress(
            double currentValue,
            double expectedProgress,
            bool expectedCompleted)
        {
            FitnessGoal goal = CreateGoal();

            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(goal);

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(true);

            Assert.True(
                controller.UpdateGoalProgress(1, currentValue));

            Assert.Equal(
                expectedProgress,
                goal.CalculateProgress(),
                6);

            Assert.Equal(
                expectedCompleted,
                goal.IsCompleted);
        }

        [Theory]
        [InlineData(0, 75)]
        [InlineData(-1, 75)]
        [InlineData(1, -1)]
        [InlineData(1, double.NaN)]
        [InlineData(1, double.PositiveInfinity)]
        public void UpdateGoalProgress_InvalidData_ReturnsFalse(
            int id,
            double currentValue)
        {
            Assert.False(
                controller.UpdateGoalProgress(
                    id, currentValue));

            repository.Verify(
                r => r.UpdateGoal(It.IsAny<FitnessGoal>()),
                Times.Never);
        }

        [Fact]
        public void UpdateGoalProgress_UnknownGoal_ReturnsFalse()
        {
            repository
                .Setup(r => r.GetGoalById(999))
                .Returns((FitnessGoal?)null);

            Assert.False(
                controller.UpdateGoalProgress(999, 75));
        }

        [Fact]
        public void UpdateGoalProgress_RepositoryFailure_ReturnsFalse()
        {
            FitnessGoal goal = CreateGoal();

            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(goal);

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(false);

            Assert.False(
                controller.UpdateGoalProgress(1, 75));
        }

        [Fact]
        public void GetGoalProgress_ReturnsPercentage()
        {
            FitnessGoal goal = CreateGoal();
            goal.UpdateProgress(75);

            repository
                .Setup(r => r.GetGoalById(1))
                .Returns(goal);

            Assert.Equal(
                50.0,
                controller.GetGoalProgress(1),
                6);
        }

        [Fact]
        public void GetGoalProgress_UnknownGoal_ReturnsZero()
        {
            repository
                .Setup(r => r.GetGoalById(999))
                .Returns((FitnessGoal?)null);

            Assert.Equal(
                0.0,
                controller.GetGoalProgress(999));
        }

        [Fact]
        public void DeleteGoal_ExistingGoal_ReturnsTrue()
        {
            repository
                .Setup(r => r.DeleteGoal(1))
                .Returns(true);

            Assert.True(controller.DeleteGoal(1));

            repository.Verify(
                r => r.DeleteGoal(1),
                Times.Once);
        }

        [Fact]
        public void DeleteGoal_UnknownGoal_ReturnsFalse()
        {
            repository
                .Setup(r => r.DeleteGoal(999))
                .Returns(false);

            Assert.False(controller.DeleteGoal(999));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteGoal_InvalidId_ReturnsFalse(int id)
        {
            Assert.False(controller.DeleteGoal(id));

            repository.Verify(
                r => r.DeleteGoal(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void UpdateAllVisitGoals_CountsCorrectVisits()
        {
            FitnessGoal visitGoal = new FitnessGoal(
                1, 1, "Aumentar visitas",
                0, 2, StartDate, EndDate);

            FitnessGoal weightGoal = CreateGoal();
            weightGoal.Id = 2;

            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal>
                {
                    visitGoal,
                    weightGoal
                });

            repository
                .Setup(r => r.UpdateGoal(visitGoal))
                .Returns(true);

            var visitRepository =
                new Mock<IVisitRepository>();

            visitRepository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>
                {
                    new Visit(1, 1, StartDate, "Yoga"),
                    new Visit(2, 1, EndDate.AddHours(20), "Fuerza"),
                    new Visit(3, 2, StartDate, "Yoga"),
                    new Visit(4, 1, StartDate.AddDays(-1), "Yoga"),
                    new Visit(5, 1, EndDate.AddDays(1), "Yoga")
                });

            var visitsController =
                new VisitsController(visitRepository.Object);

            controller.UpdateAllVisitGoals(visitsController);

            Assert.Equal(2.0, visitGoal.CurrentValue);
            Assert.True(visitGoal.IsCompleted);

            repository.Verify(
                r => r.UpdateGoal(visitGoal),
                Times.Once);

            repository.Verify(
                r => r.UpdateGoal(weightGoal),
                Times.Never);
        }

        [Fact]
        public void UpdateAllVisitGoals_NoVisits_SetsZero()
        {
            FitnessGoal goal = new FitnessGoal(
                1, 1, "  AUMENTAR VISITAS  ",
                0, 5, StartDate, EndDate);

            goal.UpdateProgress(3);

            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal> { goal });

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(true);

            var visitRepository =
                new Mock<IVisitRepository>();

            visitRepository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>());

            controller.UpdateAllVisitGoals(
                new VisitsController(visitRepository.Object));

            Assert.Equal(0.0, goal.CurrentValue);
            Assert.False(goal.IsCompleted);
        }

        [Fact]
        public void UpdateAllVisitGoals_NoGoals_DoesNotUpdate()
        {
            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal>());

            var visitRepository =
                new Mock<IVisitRepository>();

            visitRepository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>());

            controller.UpdateAllVisitGoals(
                new VisitsController(visitRepository.Object));

            repository.Verify(
                r => r.UpdateGoal(It.IsAny<FitnessGoal>()),
                Times.Never);
        }

        [Fact]
        public void UpdateAllVisitGoals_RepositoryFailure_Throws()
        {
            FitnessGoal goal = new FitnessGoal(
                1, 1, "Aumentar visitas",
                0, 5, StartDate, EndDate);

            repository
                .Setup(r => r.GetGoals())
                .Returns(new List<FitnessGoal> { goal });

            repository
                .Setup(r => r.UpdateGoal(goal))
                .Returns(false);

            var visitRepository =
                new Mock<IVisitRepository>();

            visitRepository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>());

            Assert.Throws<InvalidOperationException>(() =>
                controller.UpdateAllVisitGoals(
                    new VisitsController(visitRepository.Object)));
        }

        [Fact]
        public void UpdateAllVisitGoals_NullController_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                controller.UpdateAllVisitGoals(null!));
        }

        [Fact]
        public void Constructor_NullRepository_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new FitnessGoalsController(
                    (IFitnessGoalRepository)null!));
        }
    }
}