using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class VisitsControllerTest
    {
        private readonly Mock<IVisitRepository> repository;
        private readonly VisitsController controller;

        private static readonly DateTime TestDate =
            new DateTime(2026, 12, 1);

        public VisitsControllerTest()
        {
            repository = new Mock<IVisitRepository>();

            controller =
                new VisitsController(repository.Object);

            repository
                .Setup(r => r.GetVisitsByUser(
                    It.IsAny<int>()))
                .Returns(new List<Visit>());
        }

        private static Visit CreateVisit()
        {
            return new Visit(
                1,
                1,
                TestDate,
                "Yoga"
            );
        }

        [Fact]
        public void GetVisits_ReturnsVisits()
        {
            repository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>
                {
                    CreateVisit()
                });

            List<Visit> result =
                controller.GetVisits();

            Assert.Single(result);
            Assert.Equal("Yoga", result[0].ClassName);
        }

        [Fact]
        public void GetVisits_EmptyRepository_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetVisits())
                .Returns(new List<Visit>());

            Assert.Empty(controller.GetVisits());
        }

        [Fact]
        public void GetVisitById_ExistingVisit_ReturnsVisit()
        {
            repository
                .Setup(r => r.GetVisitById(1))
                .Returns(CreateVisit());

            Visit? result =
                controller.GetVisitById(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public void GetVisitById_UnknownVisit_ReturnsNull()
        {
            repository
                .Setup(r => r.GetVisitById(999))
                .Returns((Visit?)null);

            Assert.Null(
                controller.GetVisitById(999));
        }

        [Fact]
        public void GetVisitsByUser_ReturnsOrderedVisits()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    new Visit(
                        1, 1,
                        TestDate.AddDays(-2),
                        "Yoga"),

                    new Visit(
                        2, 1,
                        TestDate,
                        "Spinning")
                });

            List<Visit> result =
                controller.GetVisitsByUser(1);

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].Id);
            Assert.Equal(1, result[1].Id);
        }

        [Fact]
        public void GetVisitsByUser_NoVisits_ReturnsEmpty()
        {
            Assert.Empty(
                controller.GetVisitsByUser(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetVisitsByUser_InvalidId_ReturnsEmpty(
            int userId)
        {
            Assert.Empty(
                controller.GetVisitsByUser(userId));

            repository.Verify(
                r => r.GetVisitsByUser(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void CountVisitsByUser_ReturnsCorrectCount()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    CreateVisit(),

                    new Visit(
                        2, 1,
                        TestDate.AddDays(1),
                        "Spinning")
                });

            Assert.Equal(
                2,
                controller.CountVisitsByUser(1)
            );
        }

        [Fact]
        public void CountVisitsByUser_NoVisits_ReturnsZero()
        {
            Assert.Equal(
                0,
                controller.CountVisitsByUser(1)
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void CountVisitsByUser_InvalidId_ReturnsZero(
            int userId)
        {
            Assert.Equal(
                0,
                controller.CountVisitsByUser(userId)
            );

            repository.Verify(
                r => r.GetVisitsByUser(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void CountVisitsByDateRange_IncludesBothDates()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    new Visit(
                        1, 1,
                        TestDate.AddDays(-1),
                        "Yoga"),

                    new Visit(
                        2, 1,
                        TestDate,
                        "Yoga"),

                    new Visit(
                        3, 1,
                        TestDate.AddDays(1),
                        "Spinning"),

                    new Visit(
                        4, 1,
                        TestDate.AddDays(2).AddHours(23),
                        "Fuerza"),

                    new Visit(
                        5, 1,
                        TestDate.AddDays(3),
                        "Yoga")
                });

            int result =
                controller.CountVisitsByDateRange(
                    1,
                    TestDate,
                    TestDate.AddDays(2)
                );

            Assert.Equal(3, result);
        }

        [Fact]
        public void CountVisitsByDateRange_SameDay_ReturnsVisits()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    new Visit(
                        1, 1,
                        TestDate.AddHours(18),
                        "Yoga")
                });

            Assert.Equal(
                1,
                controller.CountVisitsByDateRange(
                    1, TestDate, TestDate)
            );
        }

        [Fact]
        public void CountVisitsByDateRange_InvalidDates_ReturnsZero()
        {
            Assert.Equal(
                0,
                controller.CountVisitsByDateRange(
                    1,
                    TestDate.AddDays(1),
                    TestDate)
            );

            repository.Verify(
                r => r.GetVisitsByUser(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void CountVisitsByDateRange_InvalidUser_ReturnsZero(
            int userId)
        {
            Assert.Equal(
                0,
                controller.CountVisitsByDateRange(
                    userId,
                    TestDate,
                    TestDate.AddDays(1))
            );
        }

        [Fact]
        public void CountVisitsByDateRange_NoVisits_ReturnsZero()
        {
            Assert.Equal(
                0,
                controller.CountVisitsByDateRange(
                    1,
                    TestDate,
                    TestDate.AddDays(1))
            );
        }

        [Fact]
        public void RegisterVisit_ValidData_ReturnsTrue()
        {
            repository
                .Setup(r => r.AddVisit(
                    It.IsAny<Visit>()))
                .Returns(true);

            bool result = controller.RegisterVisit(
                1,
                TestDate,
                "  Yoga  "
            );

            Assert.True(result);

            repository.Verify(
                r => r.AddVisit(
                    It.Is<Visit>(v =>
                        v.UserId == 1 &&
                        v.VisitDate == TestDate &&
                        v.ClassName == "Yoga")),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0, "Yoga")]
        [InlineData(-1, "Yoga")]
        [InlineData(1, "")]
        [InlineData(1, " ")]
        public void RegisterVisit_InvalidData_ReturnsFalse(
            int userId,
            string className)
        {
            Assert.False(
                controller.RegisterVisit(
                    userId,
                    TestDate,
                    className)
            );

            repository.Verify(
                r => r.AddVisit(
                    It.IsAny<Visit>()),
                Times.Never
            );
        }

        [Fact]
        public void RegisterVisit_LongClassName_ReturnsFalse()
        {
            Assert.False(
                controller.RegisterVisit(
                    1,
                    TestDate,
                    new string('A', 101))
            );
        }

        [Theory]
        [InlineData("Yoga")]
        [InlineData("yoga")]
        [InlineData("YOGA")]
        [InlineData("  Yoga  ")]
        public void RegisterVisit_Duplicate_ReturnsFalse(
            string className)
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    CreateVisit()
                });

            Assert.False(
                controller.RegisterVisit(
                    1,
                    TestDate.AddHours(8),
                    className)
            );

            repository.Verify(
                r => r.AddVisit(
                    It.IsAny<Visit>()),
                Times.Never
            );
        }

        [Fact]
        public void RegisterVisit_DifferentDay_ReturnsTrue()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    CreateVisit()
                });

            repository
                .Setup(r => r.AddVisit(
                    It.IsAny<Visit>()))
                .Returns(true);

            Assert.True(
                controller.RegisterVisit(
                    1,
                    TestDate.AddDays(1),
                    "Yoga")
            );
        }

        [Fact]
        public void RegisterVisit_DifferentClass_ReturnsTrue()
        {
            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    CreateVisit()
                });

            repository
                .Setup(r => r.AddVisit(
                    It.IsAny<Visit>()))
                .Returns(true);

            Assert.True(
                controller.RegisterVisit(
                    1,
                    TestDate,
                    "Spinning")
            );
        }

        [Fact]
        public void RegisterVisit_RepositoryFailure_ReturnsFalse()
        {
            repository
                .Setup(r => r.AddVisit(
                    It.IsAny<Visit>()))
                .Returns(false);

            Assert.False(
                controller.RegisterVisit(
                    1,
                    TestDate,
                    "Yoga")
            );
        }

        [Fact]
        public void UpdateVisit_ValidData_ReturnsTrue()
        {
            Visit visit = CreateVisit();

            repository
                .Setup(r => r.GetVisitById(1))
                .Returns(visit);

            repository
                .Setup(r => r.UpdateVisit(visit))
                .Returns(true);

            bool result = controller.UpdateVisit(
                1,
                2,
                TestDate.AddDays(1),
                "  Spinning  "
            );

            Assert.True(result);
            Assert.Equal(2, visit.UserId);

            Assert.Equal(
                TestDate.AddDays(1),
                visit.VisitDate
            );

            Assert.Equal(
                "Spinning",
                visit.ClassName
            );

            repository.Verify(
                r => r.UpdateVisit(visit),
                Times.Once
            );
        }

        [Fact]
        public void UpdateVisit_SameVisit_IsNotDuplicate()
        {
            Visit visit = CreateVisit();

            repository
                .Setup(r => r.GetVisitById(1))
                .Returns(visit);

            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    visit
                });

            repository
                .Setup(r => r.UpdateVisit(visit))
                .Returns(true);

            Assert.True(
                controller.UpdateVisit(
                    1,
                    1,
                    TestDate,
                    "Yoga")
            );
        }

        [Fact]
        public void UpdateVisit_Duplicate_ReturnsFalse()
        {
            Visit visit = CreateVisit();

            repository
                .Setup(r => r.GetVisitById(1))
                .Returns(visit);

            repository
                .Setup(r => r.GetVisitsByUser(1))
                .Returns(new List<Visit>
                {
                    visit,

                    new Visit(
                        2, 1,
                        TestDate,
                        "Spinning")
                });

            Assert.False(
                controller.UpdateVisit(
                    1,
                    1,
                    TestDate,
                    "spinning")
            );

            repository.Verify(
                r => r.UpdateVisit(
                    It.IsAny<Visit>()),
                Times.Never
            );
        }

        [Theory]
        [InlineData(0, 1, "Yoga")]
        [InlineData(-1, 1, "Yoga")]
        [InlineData(1, 0, "Yoga")]
        [InlineData(1, -1, "Yoga")]
        [InlineData(1, 1, "")]
        [InlineData(1, 1, " ")]
        public void UpdateVisit_InvalidData_ReturnsFalse(
            int id,
            int userId,
            string className)
        {
            Assert.False(
                controller.UpdateVisit(
                    id,
                    userId,
                    TestDate,
                    className)
            );

            repository.Verify(
                r => r.UpdateVisit(
                    It.IsAny<Visit>()),
                Times.Never
            );
        }

        [Fact]
        public void UpdateVisit_UnknownVisit_ReturnsFalse()
        {
            repository
                .Setup(r => r.GetVisitById(999))
                .Returns((Visit?)null);

            Assert.False(
                controller.UpdateVisit(
                    999,
                    1,
                    TestDate,
                    "Yoga")
            );
        }

        [Fact]
        public void UpdateVisit_RepositoryFailure_ReturnsFalse()
        {
            Visit visit = CreateVisit();

            repository
                .Setup(r => r.GetVisitById(1))
                .Returns(visit);

            repository
                .Setup(r => r.UpdateVisit(visit))
                .Returns(false);

            Assert.False(
                controller.UpdateVisit(
                    1,
                    1,
                    TestDate,
                    "Spinning")
            );
        }

        [Fact]
        public void DeleteVisit_ExistingVisit_ReturnsTrue()
        {
            repository
                .Setup(r => r.DeleteVisit(1))
                .Returns(true);

            Assert.True(
                controller.DeleteVisit(1));

            repository.Verify(
                r => r.DeleteVisit(1),
                Times.Once
            );
        }

        [Fact]
        public void DeleteVisit_UnknownVisit_ReturnsFalse()
        {
            repository
                .Setup(r => r.DeleteVisit(999))
                .Returns(false);

            Assert.False(
                controller.DeleteVisit(999));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteVisit_InvalidId_ReturnsFalse(
            int id)
        {
            Assert.False(
                controller.DeleteVisit(id));

            repository.Verify(
                r => r.DeleteVisit(
                    It.IsAny<int>()),
                Times.Never
            );
        }

        [Fact]
        public void Constructor_NullRepository_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new VisitsController(
                    (IVisitRepository)null!
                ));
        }
    }
}