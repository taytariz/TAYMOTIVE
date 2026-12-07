using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class BadgesController
    {
        private readonly IBadgeRepository repository;

        // Constructor para MySQL.
        public BadgesController()
            : this(new BadgeRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public BadgesController(string filePath)
            : this(new FileBadgeRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public BadgesController(
            IBadgeRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<Badge> GetBadges()
        {
            return repository.GetBadges();
        }

        public List<Badge> GetBadgesByUser(int userId)
        {
            if (userId <= 0)
            {
                return new List<Badge>();
            }

            return repository
                .GetBadgesByUser(userId)
                .OrderByDescending(b => b.AwardedDate)
                .ThenByDescending(b => b.Id)
                .ToList();
        }

        public Badge? GetBadgeById(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return repository.GetBadgeById(id);
        }

        public bool HasBadge(int userId, string badgeName)
        {
            if (userId <= 0 ||
                string.IsNullOrWhiteSpace(badgeName))
            {
                return false;
            }

            return repository.HasBadge(
                userId,
                badgeName.Trim());
        }

        public bool AwardBadge(
            int userId,
            string name,
            string description,
            string badgeType)
        {
            if (!IsValidBadge(
                userId,
                name,
                description,
                badgeType))
            {
                return false;
            }

            if (HasBadge(userId, name))
            {
                return false;
            }

            Badge badge = new Badge(
                0,
                userId,
                name.Trim(),
                description.Trim(),
                badgeType.Trim(),
                DateTime.Now
            );

            return repository.AddBadge(badge);
        }

        public bool DeleteBadge(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return repository.DeleteBadge(id);
        }

        private static bool IsValidBadge(
            int userId,
            string name,
            string description,
            string badgeType)
        {
            return userId > 0 &&
                   !string.IsNullOrWhiteSpace(name) &&
                   !string.IsNullOrWhiteSpace(description) &&
                   !string.IsNullOrWhiteSpace(badgeType) &&
                   name.Trim().Length <= 150 &&
                   badgeType.Trim().Length <= 50;
        }
    }
}