using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using TaymotiveController.Controllers;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveTests
{
    public class BadgesControllerTest
    {
        private readonly Mock<IBadgeRepository> repository;

        private readonly BadgesController controller;

        public BadgesControllerTest()
        {
            repository = new Mock<IBadgeRepository>();

            controller =
                new BadgesController(repository.Object);
        }

        private static Badge CreateBadge()
        {
            return new Badge(
                1,
                1,
                "Constancia",
                "Acumuló cinco visitas.",
                "Positiva",
                DateTime.Today
            );
        }

        [Fact]
        public void GetBadges_ReturnsBadges()
        {
            repository
                .Setup(r => r.GetBadges())
                .Returns(new List<Badge>
                {
                    CreateBadge()
                });

            var result = controller.GetBadges();

            Assert.Single(result);
            Assert.Equal("Constancia", result[0].Name);
        }

        [Fact]
        public void GetBadges_EmptyRepository_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetBadges())
                .Returns(new List<Badge>());

            Assert.Empty(controller.GetBadges());
        }

        [Fact]
        public void GetBadgesByUser_ReturnsOrderedBadges()
        {
            Badge first = CreateBadge();
            Badge second = CreateBadge();
            Badge third = CreateBadge();

            first.AwardedDate =
                DateTime.Today.AddDays(-2);

            second.Id = 2;
            third.Id = 3;

            repository
                .Setup(r => r.GetBadgesByUser(1))
                .Returns(new List<Badge>
                {
                    first,
                    second,
                    third
                });

            var result = controller.GetBadgesByUser(1);

            Assert.Equal(3, result.Count);
            Assert.Equal(3, result[0].Id);
            Assert.Equal(2, result[1].Id);
            Assert.Equal(1, result[2].Id);
        }

        [Fact]
        public void GetBadgesByUser_NoBadges_ReturnsEmpty()
        {
            repository
                .Setup(r => r.GetBadgesByUser(1))
                .Returns(new List<Badge>());

            Assert.Empty(controller.GetBadgesByUser(1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetBadgesByUser_InvalidId_ReturnsEmpty(
            int userId)
        {
            Assert.Empty(
                controller.GetBadgesByUser(userId));

            repository.Verify(
                r => r.GetBadgesByUser(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetBadgeById_ExistingBadge_ReturnsBadge()
        {
            repository
                .Setup(r => r.GetBadgeById(1))
                .Returns(CreateBadge());

            Badge? badge = controller.GetBadgeById(1);

            Assert.NotNull(badge);
            Assert.Equal(1, badge!.Id);
        }

        [Fact]
        public void GetBadgeById_UnknownBadge_ReturnsNull()
        {
            repository
                .Setup(r => r.GetBadgeById(999))
                .Returns((Badge?)null);

            Assert.Null(controller.GetBadgeById(999));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetBadgeById_InvalidId_ReturnsNull(int id)
        {
            Assert.Null(controller.GetBadgeById(id));

            repository.Verify(
                r => r.GetBadgeById(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void HasBadge_ExistingBadge_ReturnsTrue()
        {
            repository
                .Setup(r => r.HasBadge(1, "Constancia"))
                .Returns(true);

            Assert.True(
                controller.HasBadge(1, "Constancia"));
        }

        [Fact]
        public void HasBadge_UnknownBadge_ReturnsFalse()
        {
            repository
                .Setup(r => r.HasBadge(1, "Constancia"))
                .Returns(false);

            Assert.False(
                controller.HasBadge(1, "Constancia"));
        }

        [Fact]
        public void HasBadge_TrimsBadgeName()
        {
            repository
                .Setup(r => r.HasBadge(1, "Constancia"))
                .Returns(true);

            Assert.True(
                controller.HasBadge(
                    1, "  Constancia  "));

            repository.Verify(
                r => r.HasBadge(1, "Constancia"),
                Times.Once);
        }

        [Theory]
        [InlineData(0, "Constancia")]
        [InlineData(-1, "Constancia")]
        [InlineData(1, "")]
        [InlineData(1, " ")]
        [InlineData(1, null)]
        public void HasBadge_InvalidData_ReturnsFalse(
            int userId,
            string? name)
        {
            Assert.False(
                controller.HasBadge(userId, name!));

            repository.Verify(
                r => r.HasBadge(
                    It.IsAny<int>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Theory]
        [InlineData("Positiva")]
        [InlineData("Negativa")]
        public void AwardBadge_ValidData_ReturnsTrue(
            string badgeType)
        {
            repository
                .Setup(r => r.HasBadge(1, "Insignia"))
                .Returns(false);

            repository
                .Setup(r => r.AddBadge(It.IsAny<Badge>()))
                .Returns(true);

            bool result = controller.AwardBadge(
                1,
                "  Insignia  ",
                "  Descripcion de prueba  ",
                "  " + badgeType + "  ");

            Assert.True(result);

            repository.Verify(
                r => r.AddBadge(
                    It.Is<Badge>(b =>
                        b.UserId == 1 &&
                        b.Name == "Insignia" &&
                        b.Description ==
                            "Descripcion de prueba" &&
                        b.BadgeType == badgeType)),
                Times.Once);
        }

        [Fact]
        public void AwardBadge_SetsAwardedDate()
        {
            DateTime before = DateTime.Now;

            Badge? capturedBadge = null;

            repository
                .Setup(r => r.AddBadge(It.IsAny<Badge>()))
                .Callback<Badge>(
                    badge => capturedBadge = badge)
                .Returns(true);

            Assert.True(controller.AwardBadge(
                1,
                "Constancia",
                "Cinco visitas.",
                "Positiva"));

            DateTime after = DateTime.Now;

            Assert.NotNull(capturedBadge);

            Assert.InRange(
                capturedBadge!.AwardedDate,
                before,
                after);
        }

        [Fact]
        public void AwardBadge_DuplicateBadge_ReturnsFalse()
        {
            repository
                .Setup(r => r.HasBadge(1, "Constancia"))
                .Returns(true);

            Assert.False(controller.AwardBadge(
                1,
                "Constancia",
                "Cinco visitas.",
                "Positiva"));

            repository.Verify(
                r => r.AddBadge(It.IsAny<Badge>()),
                Times.Never);
        }

        [Theory]
        [InlineData(0, "Insignia", "Descripcion", "Positiva")]
        [InlineData(-1, "Insignia", "Descripcion", "Positiva")]
        [InlineData(1, "", "Descripcion", "Positiva")]
        [InlineData(1, " ", "Descripcion", "Positiva")]
        [InlineData(1, null, "Descripcion", "Positiva")]
        [InlineData(1, "Insignia", "", "Positiva")]
        [InlineData(1, "Insignia", " ", "Positiva")]
        [InlineData(1, "Insignia", null, "Positiva")]
        [InlineData(1, "Insignia", "Descripcion", "")]
        [InlineData(1, "Insignia", "Descripcion", " ")]
        [InlineData(1, "Insignia", "Descripcion", null)]
        public void AwardBadge_InvalidData_ReturnsFalse(
            int userId,
            string? name,
            string? description,
            string? badgeType)
        {
            Assert.False(controller.AwardBadge(
                userId,
                name!,
                description!,
                badgeType!));

            repository.Verify(
                r => r.AddBadge(It.IsAny<Badge>()),
                Times.Never);
        }

        [Fact]
        public void AwardBadge_LongName_ReturnsFalse()
        {
            Assert.False(controller.AwardBadge(
                1,
                new string('A', 151),
                "Descripcion",
                "Positiva"));
        }

        [Fact]
        public void AwardBadge_LongType_ReturnsFalse()
        {
            Assert.False(controller.AwardBadge(
                1,
                "Insignia",
                "Descripcion",
                new string('A', 51)));
        }

        [Fact]
        public void AwardBadge_MaximumLengths_ReturnsTrue()
        {
            repository
                .Setup(r => r.AddBadge(It.IsAny<Badge>()))
                .Returns(true);

            Assert.True(controller.AwardBadge(
                1,
                new string('A', 150),
                "Descripcion",
                new string('B', 50)));
        }

        [Fact]
        public void AwardBadge_RepositoryFailure_ReturnsFalse()
        {
            repository
                .Setup(r => r.AddBadge(It.IsAny<Badge>()))
                .Returns(false);

            Assert.False(controller.AwardBadge(
                1,
                "Constancia",
                "Cinco visitas.",
                "Positiva"));
        }

        [Fact]
        public void DeleteBadge_ExistingBadge_ReturnsTrue()
        {
            repository
                .Setup(r => r.DeleteBadge(1))
                .Returns(true);

            Assert.True(controller.DeleteBadge(1));

            repository.Verify(
                r => r.DeleteBadge(1),
                Times.Once);
        }

        [Fact]
        public void DeleteBadge_UnknownBadge_ReturnsFalse()
        {
            repository
                .Setup(r => r.DeleteBadge(999))
                .Returns(false);

            Assert.False(controller.DeleteBadge(999));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteBadge_InvalidId_ReturnsFalse(int id)
        {
            Assert.False(controller.DeleteBadge(id));

            repository.Verify(
                r => r.DeleteBadge(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void Constructor_NullRepository_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BadgesController(
                    (IBadgeRepository)null!));
        }
    }
}